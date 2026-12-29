// Swirling portal surface on a quad. Spiral arms rotate with _Time, no scripts needed.
Shader "Mewgi/Portal Swirl"
{
    Properties
    {
        [HDR] _Deep ("Outer Color", Color) = (0.02,0.45,0.75,1)
        [HDR] _Bright ("Arm Color", Color) = (0.25,1.6,1.5,1)
        [HDR] _Core ("Core Color", Color) = (1.8,2.4,2.4,1)
        _Arms ("Arms", Range(1,8)) = 4
        _Twist ("Twist", Range(0,12)) = 5
        _Speed ("Speed", Range(-5,5)) = 1.3
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Deep; half4 _Bright; half4 _Core; float _Arms; float _Twist; float _Speed;
            CBUFFER_END
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; half fog : TEXCOORD1; };
            V vert (float4 p : POSITION, float2 uv : TEXCOORD0)
            { V o; o.cs = TransformObjectToHClip(p.xyz); o.uv = uv * 2 - 1; o.fog = ComputeFogFactor(o.cs.z); return o; }
            half4 frag (V i) : SV_Target
            {
                float r = length(i.uv);
                clip(1 - r);
                float a = atan2(i.uv.y, i.uv.x);
                half arms = sin(a * round(_Arms) + r * _Twist * 2 - _Time.y * _Speed) * 0.5 + 0.5;
                half fine = sin(a * round(_Arms) * 2 - r * _Twist * 3 - _Time.y * _Speed * 1.7) * 0.5 + 0.5;
                half3 c = lerp(_Deep.rgb, _Bright.rgb, smoothstep(0.35, 0.95, arms * 0.75 + fine * 0.3) * smoothstep(1.05, 0.45, r));
                c = lerp(c, _Core.rgb, smoothstep(0.42, 0.05, r + 0.05 * sin(_Time.y * 2)));
                c += _Bright.rgb * smoothstep(0.86, 1, r) * 0.6;
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
    }
}
