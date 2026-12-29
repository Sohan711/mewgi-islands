// Simple gradient sky. The horizon color matches the fog, so the sea fades into the sky.
Shader "Mewgi/Gradient Sky"
{
    Properties
    {
        _Top ("Top", Color) = (0.20,0.58,0.95,1)
        _Horizon ("Horizon", Color) = (0.75,0.92,1,1)
        _Power ("Gradient Height", Range(0.2,3)) = 0.7
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Top; half4 _Horizon; half _Power;
            CBUFFER_END
            struct V { float4 cs : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert (float4 p : POSITION) { V o; o.cs = TransformObjectToHClip(p.xyz); o.dir = p.xyz; return o; }
            half4 frag (V i) : SV_Target
            {
                half h = saturate(normalize(i.dir).y * 1.4);
                return half4(lerp(_Horizon.rgb, _Top.rgb, pow(h, _Power)), 1);
            }
            ENDHLSL
        }
    }
}
