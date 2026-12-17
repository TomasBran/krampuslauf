Shader "Custom/RedMistTrailURP"
{
    Properties
    {
        [HDR] _MistColor ("Mist Color (Red)", Color) = (1.0, 0.08, 0.05, 1.0)
        [HDR] _CoreGlowColor ("Core Wisps Color", Color) = (1.0, 0.28, 0.14, 1.0)

        _Opacity ("Master Opacity", Range(0, 1)) = 0.65
        _NoiseScale ("Noise Scale", Range(0.5, 25)) = 6.0
        _FlowSpeed ("Mist Flow Speed", Range(-10, 10)) = 2.5
        _EdgeSoftness ("Edge & Length Softness", Range(0.1, 4)) = 1.6
        _TailFade ("Tail Fade Strength", Range(0.1, 5)) = 2.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                half4 color       : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                half4 color       : COLOR;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _MistColor;
                float4 _CoreGlowColor;
                float _Opacity;
                float _NoiseScale;
                float _FlowSpeed;
                float _EdgeSoftness;
                float _TailFade;
            CBUFFER_END

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float valueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = hash21(i + float2(0.0, 0.0));
                float b = hash21(i + float2(1.0, 0.0));
                float c = hash21(i + float2(0.0, 1.0));
                float d = hash21(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float fbmMist(float2 p)
            {
                float value = 0.0;
                float amplitude = 0.5;
                float frequency = 1.0;

                for (int i = 0; i < 4; i++)
                {
                    value += amplitude * valueNoise(p * frequency);
                    frequency *= 2.03;
                    amplitude *= 0.5;
                }
                return value;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = posInputs.positionCS;
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // uv.x: 0 cerca de la cabeza del trail, 1 hacia la cola
                // uv.y: 0..1 a lo ancho del trail
                float acrossCenter = 1.0 - saturate(abs(IN.uv.y - 0.5) * 2.0);
                float sideMask = pow(acrossCenter, _EdgeSoftness);

                // Desvanecimiento progresivo hacia la cola y suave al inicio
                float startFade = smoothstep(0.0, 0.08, IN.uv.x);
                float endFade = pow(saturate(1.0 - IN.uv.x), _TailFade);
                float lengthMask = startFade * endFade;

                // Coordenadas animadas para que la niebla fluya a lo largo de la estela
                float2 flowUv = float2(
                    IN.uv.x * _NoiseScale - _Time.y * _FlowSpeed,
                    IN.uv.y * _NoiseScale * 0.65 + _Time.y * (_FlowSpeed * 0.25)
                );

                float n1 = fbmMist(flowUv);
                float n2 = fbmMist(flowUv * 1.85 + float2(3.7, -1.9) + _Time.y * 0.6);
                float mistDensity = saturate(lerp(n1, n2, 0.45) * 1.25);

                // Mezcla entre niebla roja base y vetas más brillantes en el centro
                float wispMask = smoothstep(0.35, 0.85, mistDensity) * acrossCenter;
                float3 rgb = lerp(_MistColor.rgb, _CoreGlowColor.rgb, wispMask);

                // Multiplicamos por IN.color para respetar el Color / Gradient del TrailRenderer
                float alpha = mistDensity * sideMask * lengthMask * _Opacity * IN.color.a;
                rgb *= IN.color.rgb;

                return half4(rgb, saturate(alpha));
            }
            ENDHLSL
        }
    }
}