Shader "Roguelike/HitFlash"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _FlashColor ("Flash", Color) = (1, 1, 1, 1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1, 1, 1, 1)
        [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
        _Color ("Tint", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "CanUseSpriteAtlas" = "True" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment Flash
            #pragma target 2.0
            #pragma multi_compile_instancing
            #include "UnitySprites.cginc"

            fixed4 _FlashColor;

            fixed4 Flash(v2f IN) : SV_Target
            {
                fixed alpha = SampleSpriteTexture(IN.texcoord).a * IN.color.a;
                return fixed4(_FlashColor.rgb * alpha, alpha);
            }
            ENDCG
        }
    }
}
