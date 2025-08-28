Shader "Custom/SpriteOutline8Dir"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color          ("Tint", Color) = (1,1,1,1)

        _OutlineColor   ("Outline Color", Color) = (0,0,0,1)
        _OutlineSize    ("Outline Pixels", Range(0,8)) = 1
        _AlphaThreshold ("Alpha Threshold", Range(0,1)) = 0.5
    }

    SubShader
    {
        Tags{
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "CanUseSpriteAtlas"="True"
        }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnityCG.cginc"

            struct appdata_t {
                float4 vertex : POSITION;
                float2 texcoord : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize; // (1/width, 1/height, width, height)
            #if defined(ETC1_EXTERNAL_ALPHA)
            sampler2D _AlphaTex;
            #endif

            fixed4 _Color;
            fixed4 _OutlineColor;
            float  _OutlineSize;
            float  _AlphaThreshold;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.pos   = UnityObjectToClipPos(v.vertex);
                o.uv    = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 SampleSprite(float2 uv)
            {
                fixed4 c = tex2D(_MainTex, uv);
                #if defined(ETC1_EXTERNAL_ALPHA)
                c.a = tex2D(_AlphaTex, uv).r;
                #endif
                return c;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 texcol = SampleSprite(i.uv) * i.color;

                // 내부 픽셀은 원본 그대로
                if (texcol.a > _AlphaThreshold)
                    return texcol;

                // 픽셀 단위 두께 -> UV 두께로 변환
                float2 px = _OutlineSize * _MainTex_TexelSize.xy;

                // 8방향 이웃 알파 검사
                float a = 0.0;
                a = max(a, SampleSprite(i.uv + float2( px.x, 0    )).a);
                a = max(a, SampleSprite(i.uv + float2(-px.x, 0    )).a);
                a = max(a, SampleSprite(i.uv + float2( 0   ,  px.y)).a);
                a = max(a, SampleSprite(i.uv + float2( 0   , -px.y)).a);

                a = max(a, SampleSprite(i.uv + float2( px.x,  px.y)).a);
                a = max(a, SampleSprite(i.uv + float2( px.x, -px.y)).a);
                a = max(a, SampleSprite(i.uv + float2(-px.x,  px.y)).a);
                a = max(a, SampleSprite(i.uv + float2(-px.x, -px.y)).a);

                // 주변에 불투명 픽셀이 있으면 외곽선
                if (a > _AlphaThreshold)
                {
                    fixed4 ocol = _OutlineColor;
                    // 필요하면 외곽선 투명도 조절: ocol.a *= saturate(a);
                    return ocol;
                }

                // 완전 투명
                return 0;
            }
            ENDCG
        }
    }
    Fallback "Sprites/Default"
}
