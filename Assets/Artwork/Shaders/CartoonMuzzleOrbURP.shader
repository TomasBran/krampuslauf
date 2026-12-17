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
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "SimpleTest"
            Tags { "LightMode" = "UniversalForward" }

            ZWrite On
            ZTest LEqual
            Cull Back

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
                half4 _BaseColor;
                half4 _OutlineColor;
                half _OutlineWidth;
                half4 _HotColor;
                half4 _CoreWhiteColor;
                half _CoreRadius;
                half _CoreSoftness;
                half _CoreWhiteStrength;
                half _Charge;
                half _EmissionStrength;
                half _ChargeSizeBoost;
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

                // 0 en el centro de la esfera, 1 hacia el borde
                float radialFromCenter = 1.0 - ndotv;

                // Máscara del núcleo central: 1 en el centro, 0 hacia el borde
                float coreMask = 1.0 - smoothstep(
                    max(0.0, _CoreRadius - _CoreSoftness),
                    min(1.0, _CoreRadius + _CoreSoftness),
                    radialFromCenter
                );

                // Borde tipo outline
                float outlineMask = step(1.0 - saturate(_OutlineWidth * 2.5), radialFromCenter);

                // Toon de 2 tonos simple
                float ndotl = saturate(dot(N, normalize(float3(0.4, 0.7, -0.5))));
                float toon = ndotl > 0.45 ? 1.0 : 0.6;

                half3 body = lerp(_BaseColor.rgb * 0.65, _BaseColor.rgb * toon, 0.8);
                body = lerp(body, _OutlineColor.rgb, outlineMask);

                // Cambio de tono al rojo según _Charge y centro aclarado hacia blanco
                float charge = saturate(_Charge);
                half3 hotBase = _HotColor.rgb * (1.0 + _EmissionStrength * 0.35);

                // El centro tira hacia _CoreWhiteColor cuando hay carga (y un toque sutil en reposo)
                float whiteAmount = saturate(coreMask * _CoreWhiteStrength * (0.2 + 0.8 * charge));
                half3 chargedColor = lerp(hotBase, _CoreWhiteColor.rgb * (1.0 + _EmissionStrength), whiteAmount);

                // Si es el borde de outline, lo mantenemos un poco más oscuro salvo que esté a tope
                chargedColor = lerp(chargedColor, chargedColor * 0.65, outlineMask * (1.0 - charge * 0.5));

                half3 finalCol = lerp(body, chargedColor, charge);

                return half4(finalCol, 1.0);
            }
            ENDHLSL
        }
    }
}