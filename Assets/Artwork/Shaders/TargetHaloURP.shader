Shader "Custom/TargetHaloURP"
{
    Properties
    {
        [HDR] _HaloColor ("Halo Color", Color) = (1.0, 0.78, 0.22, 1.0)
        [HDR] _CoreColor ("Inner Glow Color", Color) = (1.0, 0.96, 0.80, 1.0)

        _Intensity ("Glow Intensity", Range(0, 6)) = 1.8
        _Alpha ("Alpha / Visibility", Range(0, 1)) = 1.0

        _RingRadius ("Halo Radius", Range(0.05, 0.5)) = 0.34
        _RingThickness ("Halo Thickness", Range(0.01, 0.4)) = 0.14
        _Softness ("Edge Softness", Range(0.01, 0.5)) = 0.12

        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 2.5
        _PulseAmount ("Pulse Amount", Range(0, 0.5)) = 0.12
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
                float4 _HaloColor;
                float4 _CoreColor;
                float _Intensity;
                float _Alpha;
                float _RingRadius;
                float _RingThickness;
                float _Softness;
                float _PulseSpeed;
                float _PulseAmount;
            CBUFFER_END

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
                // Centramos UV en (0, 0) para formar un halo radial limpio
                float2 centered = (IN.uv - 0.5) * 2.0;
                float dist = length(centered);

                // Ligero pulso suave cuando está activo
                float pulse = 1.0 + sin(_Time.y * _PulseSpeed) * _PulseAmount;
                float radius = _RingRadius * 2.0 * pulse;
                float halfWidth = max(0.005, _RingThickness);

                // Banda anular alrededor de 'radius'
                float band = abs(dist - radius);
                float ringMask = 1.0 - smoothstep(halfWidth, halfWidth + _Softness, band);

                // Resplandor suave hacia el centro para que acompañe al sprite detrás
                float innerGlow = (1.0 - smoothstep(0.0, radius + halfWidth, dist)) * 0.45;
                float shapeMask = saturate(max(ringMask, innerGlow));

                // Evita cortes duros en los bordes del quad/sprite
                float quadEdgeFade = 1.0 - smoothstep(0.82, 1.0, dist);
                shapeMask *= quadEdgeFade;

                float coreMix = saturate(ringMask * 0.65 + innerGlow * 0.5);
                float3 col = lerp(_HaloColor.rgb, _CoreColor.rgb, coreMix);
                col *= _Intensity * IN.color.rgb;

                float alpha = shapeMask * saturate(_Alpha) * IN.color.a;
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}