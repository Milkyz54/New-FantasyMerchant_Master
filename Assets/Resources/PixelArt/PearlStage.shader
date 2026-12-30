// For the told scenes of Pearlmere, which are drawn as windows are. _Added 1 adds a soft light to what lies under it. _Reach below 9 lets a picture
// appear from one place outwards, dot by dot: the lamps of a city going on.
Shader "FantasyMerchant/PearlStage"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Area ("The picture in its sheet: from, size in dots", Vector) = (0,0,1,1)
        _From ("Where it begins, in dots from the lower left", Vector) = (0,0,0,0)
        _Reach ("How far it has come, in dots", Float) = 99999
        [Enum(UnityEngine.Rendering.BlendMode)] _Below ("Below", Float) = 10
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" "CanUseSpriteAtlas" = "True" }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha [_Below]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize, _Area, _From;
            fixed4 _Color;
            float _Reach;

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) * i.color;
                float2 spot = floor(i.uv * _MainTex_TexelSize.zw - _Area.xy);
                float2 way = (spot - _From.xy) * float2(1, 1.7);
                float near = (_Reach - length(way)) / 46;                    // 0 where the light has just come to, 1 where it has been for a while
                float grain = frac(sin(dot(spot, float2(12.9898, 78.233))) * 43758.5453);
                c.a *= step(grain, near);
                return c;
            }
            ENDCG
        }
    }
}
