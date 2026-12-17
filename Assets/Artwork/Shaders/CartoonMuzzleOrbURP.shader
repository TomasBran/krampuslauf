Shader "Custom/CartoonMuzzleOrbStylizedURP"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.95, 0.90, 0.80, 1)
        _OutlineColor ("Outline Color", Color) = (0.02, 0.02, 0.02, 1)
        _OutlineWidth ("Outline Width", Range(0, 0.5)) = 0.12

        _HotColor ("Hot Red Color", Color) = (1, 0.06, 0.03, 1)
        _CoreWhiteColor ("Core White Color", Color) = (1, 0.95, 0.92, 1)
        _CoreRadius ("Core Radius", Range(0.05, 1.0)) = 0.45
        _CoreSoftness ("Core Softness", Range(0.01, 0.6)) = 0.25
        _CoreWhiteStrength ("Core White On Charge", Range(0, 1.5)) = 0.85

        _Charge ("Charge", Range(0, 1)) = 0
        _EmissionStrength ("Emission Strength", Range(0, 12)) = 4.0
        _ChargeSizeBoost ("Size Boost On Charge", Range(0, 1.5)) = 0.35

        _Alpha ("Alpha / Opacity", Range(0, 1)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            ZWrite Off
            ZTest LEqual
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 viewDirWS  : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _OutlineColor;
                float _OutlineWidth;
                float4 _HotColor;
                float4 _CoreWhiteColor;
                float _CoreRadius;
                float _CoreSoftness;
                float _CoreWhiteStrength;
                float _Charge;
                float _EmissionStrength;
                float _ChargeSizeBoost;
                float _Alpha;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float charge = saturate(_Charge);
                float3 pos = IN.positionOS.xyz * (1.0 + charge * _ChargeSizeBoost);

                VertexPositionInputs posInputs = GetVertexPositionInputs(pos);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS);

                OUT.positionCS = posInputs.positionCS;
                OUT.normalWS = NormalizeNormalPerPixel(normInputs.normalWS);
                OUT.viewDirWS = GetWorldSpaceViewDir(posInputs.positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(IN.viewDirWS);
                float ndotv = saturate(dot(N, V));

                float radialFromCenter = 1.0 - ndotv;

                float coreMask = 1.0 - smoothstep(
                    max(0.0, _CoreRadius - _CoreSoftness),
                    min(1.0, _CoreRadius + _CoreSoftness),
                    radialFromCenter
                );

                float outlineMask = step(1.0 - saturate(_OutlineWidth * 2.5), radialFromCenter);

                float ndotl = saturate(dot(N, normalize(float3(0.4, 0.7, -0.5))));
                float toon = ndotl > 0.45 ? 1.0 : 0.6;

                float3 body = lerp(_BaseColor.rgb * 0.65, _BaseColor.rgb * toon, 0.8);
                body = lerp(body, _OutlineColor.rgb, outlineMask);

                float charge = saturate(_Charge);
                float3 hotBase = _HotColor.rgb * (1.0 + _EmissionStrength * 0.35);

                float whiteAmount = saturate(coreMask * _CoreWhiteStrength * (0.2 + 0.8 * charge));
                float3 chargedColor = lerp(hotBase, _CoreWhiteColor.rgb * (1.0 + _EmissionStrength), whiteAmount);

                chargedColor = lerp(chargedColor, chargedColor * 0.65, outlineMask * (1.0 - charge * 0.5));

                float3 finalCol = lerp(body, chargedColor, charge);

                return half4(finalCol, saturate(_Alpha));
            }
            ENDHLSL
        }
    }
}