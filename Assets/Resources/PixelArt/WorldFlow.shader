// Falling water. The picture (Doc/Dev/PixelArt/wilds.py, hills.py) holds the still parts: rocks as they are, and for the water how
// bright each place is, written in the alpha (246 dark to 250 white). The water itself falls here: a drop starts slowly at the lip and
// gathers speed, so the streaks stretch on the way down, part at the rocks and break into foam at the foot.
Shader "FantasyMerchant/WorldFlow"
{
    Properties
    {
        _MainTex ("Atlas", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        _Place ("Left, bottom, width, height in the atlas", Vector) = (0,0,170,196)
        _Fall ("Speed at the lip, pull, foam at the foot, pace", Vector) = (42,120,20,0)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma target 3.0
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _Place;
                float4 _Fall;
            CBUFFER_END
            float _WorldWinter;

            Varyings Vertex(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                float3 at = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                o.positionCS = TransformObjectToHClip(at);
                o.uv = input.uv;
                o.color = input.color * _Color * unity_SpriteColor;
                return o;
            }

            float Hash(float2 p)
            {
                p = frac(p * float2(.1031, .1030));
                p += dot(p, p.yx + 33.33);
                return frac((p.x + p.y) * p.x * 7.13);
            }

            float Smooth(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
            }

            half3 Tone(half r, half g, half b) { return pow(half3(r, g, b) / 255, 2.2); }

            half3 Water(int k)
            {
                k = clamp(k, 0, 7);
                half3 warm = k < 1 ? Tone(8, 62, 84) : k < 2 ? Tone(12, 86, 110) : k < 3 ? Tone(20, 116, 138) : k < 4 ? Tone(40, 150, 172)
                    : k < 5 ? Tone(88, 190, 204) : k < 6 ? Tone(146, 222, 228) : k < 7 ? Tone(206, 242, 244) : Tone(252, 255, 255);
                half3 cold = k < 1 ? Tone(30, 66, 92) : k < 2 ? Tone(44, 88, 116) : k < 3 ? Tone(66, 118, 146) : k < 4 ? Tone(98, 152, 178)
                    : k < 5 ? Tone(140, 188, 208) : k < 6 ? Tone(182, 216, 230) : k < 7 ? Tone(220, 238, 246) : Tone(252, 255, 255);
                return lerp(warm, cold, _WorldWinter * .8);
            }

            half4 Fragment(Varyings i) : SV_Target
            {
                half4 still = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, i.uv, 0);
                float mark = still.a * 255;
                clip(mark - 200);
                if (mark > 252.5) return still * i.color;

                float2 px = floor(i.uv * _MainTex_TexelSize.zw) - _Place.xy;
                float x = px.x, down = _Place.w - 1 - px.y, up = px.y;
                float bright = round(mark) - 246, t = floor(_Time.y * 24) / 24 * (_Fall.w > 0 ? _Fall.w : 1);

                // When the drop that is here now left the lip: the same number all the way down for the same drop.
                float left = (sqrt(_Fall.x * _Fall.x + 2 * _Fall.y * down) - _Fall.x) / _Fall.y - t;
                float pair = floor(x / 2), own = Hash(float2(pair, 3)), thin = Hash(float2(x, 9));
                float sheet = Smooth(float2(x * .085, left * 2.1)) + .5 * Smooth(float2(x * .21 + 40, left * 4.3));
                float strand = Hash(float2(pair + 17, floor(left * (4.5 + 3 * own) + own * 23)));
                float thread = Hash(float2(x + 91, floor(left * (6 + 3 * thin) + thin * 31)));
                float level = .7 + bright * .95 + (sheet - .75) * 3.0 + (strand > .70 ? 1.1 : strand < .24 ? -1.1 : 0) + (thread > .935 ? 2.4 : 0);
                // Spray hangs in the lower part and drifts up.
                if (_Fall.z > 15) level += saturate(1 - (up - 24) / 62) * Smooth(float2(x * .055, up * .05 - t * .75)) * 3.2;
                if (down < 12) level += (12 - down) * .22;

                // Ragged at both sides, where the rock behind shows through.
                float side = min(x - 10, _Place.z - 11 - x);
                float a = side < 3 && strand > .30 + side * .22 && up > 26 ? 0 : 1;

                // The foot boils up and falls back.
                float boil = _Fall.z * (.62 + .42 * Smooth(float2(x * .07, t * 1.7)) + .22 * Smooth(float2(x * .24 + 8, t * 3.1)));
                if (up < boil)
                {
                    float froth = Smooth(float2(x * .28, up * .34 - t * 5.5)) * .65 + Smooth(float2(x * .13 + 5, up * .17 - t * 2.6)) * .5;
                    level = 4.6 + froth * 3.2 - (boil - up < 2 ? .7 : 0);
                    if (side < 7 * Smooth(float2(up * .16 + 9, t * 1.6 + step(_Place.z * .5, x) * 5))) a = 0;
                    // Below, the foam breaks up on the pool.
                    if (up < _Fall.z * .34 && Smooth(float2(x * .19 + 3, up * .3 + t * 1.4)) > .25 + up / (_Fall.z * .5)) a = 0;
                }
                float bay = (fmod(x + 2 * fmod(up, 2), 4) + .5) / 4 - .5;
                return half4(Water((int)floor(level + bay * .55 + .5)), a) * i.color;
            }
            ENDHLSL
        }
    }
}
