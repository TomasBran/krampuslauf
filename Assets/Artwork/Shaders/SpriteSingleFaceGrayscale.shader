Shader "Custom/SpriteSingleFaceGrayscale"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [Toggle(_GRAYSCALE_ON)] _Grayscale ("Grayscale Filter", Float) = 0
        [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("External Alpha", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        // Solo renderiza la cara frontal (oculta la trasera)
        Cull Back
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
        CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment fragSpriteGrayscale
            #pragma target 2.0
            #pragma multi_compile_instancing
            #pragma multi_compile _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #pragma shader_feature_local _GRAYSCALE_ON

            #include "UnitySprites.cginc"

            fixed4 fragSpriteGrayscale(v2f IN) : SV_Target
            {
                fixed4 c = SampleSpriteTexture(IN.texcoord) * IN.color;

                #if defined(_GRAYSCALE_ON)
                    // Luminancia perceptual (Rec. 709) manteniendo el canal alpha intacto
                    fixed lum = dot(c.rgb, fixed3(0.2126, 0.7152, 0.0722));
                    c.rgb = lum.xxx;
                #endif

                c.rgb *= c.a;
                return c;
            }
        ENDCG
        }
    }
}