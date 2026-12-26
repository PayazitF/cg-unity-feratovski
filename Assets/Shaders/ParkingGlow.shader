Shader "SafeCity/ParkingGlow"
{
    Properties
    {
        [HDR] _GlowColor ("Glow Color", Color) = (0.1, 1.0, 0.4, 1)
        _FresnelPower ("Fresnel Power", Range(0.5, 8)) = 3
        _BaseAlpha ("Base Alpha", Range(0, 1)) = 0.15
        _ArrowCount ("Arrow Count", Float) = 4
        _ArrowSpeed ("Arrow Speed", Float) = 0.6
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            // Additive blending: the colour is added on top of the road, which looks like a glow.
            Blend SrcAlpha One
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _GlowColor;
                half _FresnelPower;
                half _BaseAlpha;
                float _ArrowCount;
                float _ArrowSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 viewDirWS  : TEXCOORD1;
                float2 uv         : TEXCOORD2;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = pos.positionCS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceViewDir(pos.positionWS);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // Fresnel: the more the surface is seen at a grazing angle, the brighter it is.
                half3 N = normalize(IN.normalWS);
                half3 V = normalize(IN.viewDirWS);
                half fresnel = pow(1.0 - saturate(dot(N, V)), _FresnelPower);

                // Bright frame: strongest where the UV is close to the edge of the surface.
                float2 uv = IN.uv;
                float edgeDistance = min(min(uv.x, 1.0 - uv.x), min(uv.y, 1.0 - uv.y));
                half edge = 1.0 - saturate(edgeDistance * 12.0);

                // Scrolling arrows: the UV is shifted by time, so the pattern slides along the surface.
                float phase = uv.y * _ArrowCount - _Time.y * _ArrowSpeed;
                float chevron = step(frac(phase + abs(uv.x - 0.5)), 0.3);
                chevron *= step(abs(uv.x - 0.5), 0.3);

                half intensity = fresnel + edge + chevron * 0.8;
                half alpha = saturate(_BaseAlpha + intensity * 0.5);
                return half4(_GlowColor.rgb * (0.3 + intensity), alpha);
            }
            ENDHLSL
        }
    }
}