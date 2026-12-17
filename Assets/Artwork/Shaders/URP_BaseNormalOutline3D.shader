Shader "Custom/URP_BaseNormalAOOutline3D"
{
    Properties
    {
        [Header(Surface)]
        _BaseMap ("Base Color (Albedo)", 2D) = "white" {}
        _BaseColor ("Base Tint", Color) = (1, 1, 1, 1)

        [Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Normal Strength", Range(0, 2)) = 1.0

        _OcclusionMap ("Ambient Occlusion (G)", 2D) = "white" {}
        _OcclusionStrength ("AO Strength", Range(0, 1)) = 1.0

        [Header(Grayscale)]
        _Grayscale ("Grayscale Amount", Range(0, 1)) = 1.0

        [Header(Outline 3D)]
        _OutlineColor ("Outline Color", Color) = (0, 0, 0, 1)
        _OutlineThickness ("Outline Thickness", Range(0, 0.1)) = 0.02
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        // =========================================================
        // PASS 1: OUTLINE 3D (Inverted Hull / Extrusión por normal)
        // =========================================================
        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            Cull Front
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex OutlineVert
            #pragma fragment OutlineFrag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                float4 _BumpMap_ST;
                half   _BumpScale;
                float4 _OcclusionMap_ST;
                half   _OcclusionStrength;
                half   _Grayscale;
                half4  _OutlineColor;
                float  _OutlineThickness;
            CBUFFER_END

            half3 ToGrayscale(half3 col)
            {
                half lum = dot(col, half3(0.2126h, 0.7152h, 0.0722h));
                return lum.xxx;
            }

            Varyings OutlineVert(Attributes input)
            {
                Varyings output;

                float3 normalOS = normalize(input.normalOS);
                float3 extrudedPosOS = input.positionOS.xyz + normalOS * _OutlineThickness;

                output.positionCS = TransformObjectToHClip(extrudedPosOS);
                return output;
            }

            half4 OutlineFrag(Varyings input) : SV_Target
            {
                half3 outlineGray = ToGrayscale(_OutlineColor.rgb);
                half3 col = lerp(_OutlineColor.rgb, outlineGray, _Grayscale);
                return half4(col, _OutlineColor.a);
            }
            ENDHLSL
        }

        // =========================================================
        // PASS 2: BASE COLOR + NORMAL MAP + AO (Iluminación 3D)
        // =========================================================
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex LitVert
            #pragma fragment LitFrag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS  : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float3 positionWS  : TEXCOORD1;
                float3 normalWS    : TEXCOORD2;
                float4 tangentWS   : TEXCOORD3;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_BumpMap);
            SAMPLER(sampler_BumpMap);

            TEXTURE2D(_OcclusionMap);
            SAMPLER(sampler_OcclusionMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                float4 _BumpMap_ST;
                half   _BumpScale;
                float4 _OcclusionMap_ST;
                half   _OcclusionStrength;
                half   _Grayscale;
                half4  _OutlineColor;
                float  _OutlineThickness;
            CBUFFER_END

            half3 ToGrayscale(half3 col)
            {
                half lum = dot(col, half3(0.2126h, 0.7152h, 0.0722h));
                return lum.xxx;
            }

            Varyings LitVert(Attributes input)
            {
                Varyings output;

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS, input.tangentOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.uv         = TRANSFORM_TEX(input.uv, _BaseMap);
                output.normalWS   = normInputs.normalWS;
                output.tangentWS  = float4(normInputs.tangentWS, input.tangentOS.w);

                return output;
            }

            half4 LitFrag(Varyings input) : SV_Target
            {
                // 1. Base Color + Escala de grises en el albedo/tinte
                half4 albedoSample = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 baseCombined = albedoSample.rgb * _BaseColor.rgb;
                half3 albedo = lerp(baseCombined, ToGrayscale(baseCombined), _Grayscale);

                // 2. Normal Map en espacio tangente -> espacio mundo
                half4 bumpSample = SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv);
                half3 normalTS = UnpackNormalScale(bumpSample, _BumpScale);

                float sgn = input.tangentWS.w;
                float3 bitangentWS = sgn * cross(input.normalWS, input.tangentWS.xyz);
                half3x3 TBN = half3x3(input.tangentWS.xyz, bitangentWS, input.normalWS);
                half3 normalWS = normalize(mul(normalTS, TBN));

                // 3. Ambient Occlusion (lee canal verde, estándar en mapas de AO/ORM)
                half aoSample = SAMPLE_TEXTURE2D(_OcclusionMap, sampler_OcclusionMap, input.uv).g;
                half ao = lerp(1.0h, aoSample, _OcclusionStrength);

                // 4. Luz direccional principal + luz ambiental de URP con AO
                Light mainLight = GetMainLight();
                half3 lightDirWS = normalize(mainLight.direction);
                half NdotL = saturate(dot(normalWS, lightDirWS));

                half3 ambient = SampleSH(normalWS) * albedo * ao;
                half3 diffuse = albedo * mainLight.color * NdotL * lerp(1.0h, ao, 0.35h);

                half3 finalColor = ambient + diffuse;

                // Asegura que el resultado final iluminado tampoco conserve saturación si _Grayscale = 1
                finalColor = lerp(finalColor, ToGrayscale(finalColor), _Grayscale);

                return half4(finalColor, _BaseColor.a);
            }
            ENDHLSL
        }
    }
}