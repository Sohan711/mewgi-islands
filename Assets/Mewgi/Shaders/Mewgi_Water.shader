// Stylized mobile water. No scripts needed: _Time scrolls a small tiling pattern.
// Flat faces get drifting ripples. Steep faces (waterfalls) get fast falling streaks.
// The base color comes from the shared palette texture, so sea, river and oasis keep their own blues.
Shader "Mewgi/Water"
{
    Properties
    {
        [MainTexture] _BaseMap ("Palette", 2D) = "white" {}
        [NoScaleOffset] _PatternMap ("Pattern (R lines, G noise)", 2D) = "black" {}
        [MainColor] _BaseColor ("Water Tint", Color) = (1,1,1,1)
        _FoamColor ("Ripple Color", Color) = (0.85,1,1,1)
        _RippleScale ("Ripple Scale", Range(0.02,0.5)) = 0.14
        _RippleStrength ("Ripple Strength", Range(0,1)) = 0.45
        _SeaStrength ("Open Sea Ripple Strength", Range(0,1)) = 0.16
        _SeaHeight ("Open Sea Height (Y)", Float) = -1
        _FlowDir ("Flow Direction (X,Z)", Vector) = (0.6,0.8,0,0)
        _FlowSpeed ("Flow Speed", Range(0,1)) = 0.12
        _FallScale ("Waterfall Streak Scale", Range(0.05,1)) = 0.35
        _FallSpeed ("Waterfall Speed", Range(0,3)) = 0.9
        _FallStrength ("Waterfall Strength", Range(0,1)) = 0.8
        _Glint ("Sun Glint", Range(0,2)) = 0.5
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _FoamColor;
            float4 _FlowDir;
            float _RippleScale;
            half _RippleStrength;
            half _SeaStrength;
            float _SeaHeight;
            float _FlowSpeed;
            float _FallScale;
            float _FallSpeed;
            half _FallStrength;
            half _Glint;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);    SAMPLER(sampler_BaseMap);
            TEXTURE2D(_PatternMap); SAMPLER(sampler_PatternMap);

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half3 normalWS : TEXCOORD2;
                half fog : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert (Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                half3 base = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
                half3 n = normalize(i.normalWS);
                float t = _Time.y;

                // Flat water: two copies of the pattern drift in different directions
                float2 dir = normalize(_FlowDir.xy + 0.0001);
                half sea = step(i.positionWS.y, _SeaHeight);
                float2 p = i.positionWS.xz * _RippleScale * lerp(1, 0.6, sea);
                half2 a = SAMPLE_TEXTURE2D(_PatternMap, sampler_PatternMap, p - dir * t * _FlowSpeed).rg;
                half2 b = SAMPLE_TEXTURE2D(_PatternMap, sampler_PatternMap, p * 1.37 + float2(dir.y, -dir.x) * t * _FlowSpeed * 0.6 + 0.31).rg;
                // The noise hides parts of the lines, so ripples look broken instead of like a net
                half ripple = smoothstep(0.15, 0.6, a.r * saturate(b.g * 2.4 - 0.85)) * lerp(_RippleStrength, _SeaStrength, sea);

                // Falling water: the same pattern, stretched into streaks and moved downwards
                float2 f = float2((i.positionWS.x + i.positionWS.z) * _FallScale * 2.5, i.positionWS.y * _FallScale * 0.5 + t * _FallSpeed * 0.5);
                half streak = smoothstep(0.42, 0.7, SAMPLE_TEXTURE2D(_PatternMap, sampler_PatternMap, f).g) * _FallStrength;

                half steep = 1 - smoothstep(0.35, 0.65, abs(n.y));
                half foam = lerp(ripple, streak, steep);

                Light light = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                half ndl = saturate(dot(n, light.direction)) * 0.7 + 0.3;
                half3 lighting = light.color * ndl * lerp(0.35, 1, light.shadowAttenuation) + SampleSH(n);

                half3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                half3 wobble = normalize(n + half3(a.g - 0.5, 0, b.g - 0.5) * 0.35);
                half glint = pow(saturate(dot(wobble, normalize(light.direction + view))), 90) * _Glint * light.shadowAttenuation * (1 - steep);

                half3 c = lerp(base, _FoamColor.rgb, foam) * lighting + glint * light.color;
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert (float4 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag () : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert (float4 p : POSITION, float3 n : NORMAL) { V o; o.cs = TransformObjectToHClip(p.xyz); o.n = TransformObjectToWorldNormal(n); return o; }
            half4 frag (V i) : SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
    FallBack Off
}
