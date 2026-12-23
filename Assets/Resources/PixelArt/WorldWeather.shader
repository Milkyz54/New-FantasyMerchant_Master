// Draws a picture as it is, and lets the weather lie on it: snow on roofs and crowns, snow, rain water and heat on the ground.
Shader "FantasyMerchant/WorldWeather"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        _Stands ("Stands up (1) or lies flat (0)", Float) = 0
        _Shimmer ("Air shimmers over it in the heat", Float) = 0
        _Texel ("Size of one pixel", Vector) = (0,0,0,0)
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
                float2 world : TEXCOORD1;
                half4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Stands;
                float _Shimmer;
                float4 _Texel;
            CBUFFER_END
            float _WorldSnow;
            float _WorldWet;
            float _WorldHeat;
            float _WorldWinter;

            Varyings Vertex(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                float3 at = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                o.positionCS = TransformObjectToHClip(at);
                o.world = TransformObjectToWorld(at).xy;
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

            // Water is the only thing on the ground that is bluer than it is red or green.
            half Dry(half3 c) { return (c.r >= c.b - .03 || c.g * .92 > c.b) ? 1 : 0; }
            half DryAt(float2 uv) { return Dry(SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv, 0).rgb); }

            half4 Fragment(Varyings i) : SV_Target
            {
                float2 px = floor(i.world * 24 + .001);
                float2 uv = i.uv;
                if (_Shimmer * _WorldHeat > .01)
                    uv.x += round(sin(px.y * .22 + _Time.y * 2.6) * sin(px.y * .061 - _Time.y * .9) * 1.4 * _WorldHeat) * _Texel.x;
                half4 c = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv, 0);
                half light = dot(c.rgb, half3(.3, .59, .11));

                if (_Stands > .5)
                {
                    if (_WorldSnow > .01 && c.a > .5)
                    {
                        int deep = 9;
                        for (int k = 7; k >= 1; k--)
                            if (SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv + float2(0, k * _Texel.y), 0).a < .5) deep = k;
                        int cap = (int)round((1.6 + 5.4 * Smooth(float2(px.x * .16, floor(px.y / 24) * 3.7))) * _WorldSnow);
                        // Only broad things carry a deep layer; rails and posts get a dusting.
                        if (cap > 2 && SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv - float2(0, 9 * _Texel.y), 0).a < .5) cap = 2;
                        if (deep <= cap) c.rgb = deep == cap ? half3(.66, .77, .90) : half3(.95, .98, 1);
                        // Crowns catch flakes on their lit leaves.
                        else if (Hash(px) < _WorldSnow * (c.g > c.r + .03 && c.g > c.b ? saturate(light * 1.5 - .12) : light > .45 ? .12 : 0)) c.rgb = half3(.84, .91, .97);
                    }
                }
                else
                {
                    half land = Dry(c.rgb);
                    // Walls and risers painted into the ground are marked by an alpha just short of full. Snow only dusts them.
                    half upright = c.a > .5 && c.a < .99 ? 1 : 0;
                    if (upright > .5) c.a = 1;
                    // Fish and lily pads painted on the water belong to the water.
                    if (land > .5 && _Shimmer > .5 && _WorldSnow + _WorldWet > .01
                        && DryAt(uv + float2(14, 0) * _Texel.xy) + DryAt(uv - float2(14, 0) * _Texel.xy) + DryAt(uv + float2(0, 12) * _Texel.xy) + DryAt(uv - float2(0, 12) * _Texel.xy) < 1.5) land = 0;
                    float drift = Smooth(px * .031) * .62 + Smooth(px * .11 + 40) * .28 + Hash(px) * .10;
                    if (_WorldWet > .01 && land > .5)
                    {
                        c.rgb *= lerp(half3(1, 1, 1), half3(.70, .77, .88), _WorldWet);
                        float pool = step(1.02 - .25 * _WorldWet, drift + .06) * (1 - upright);
                        float edge = (step(.985 - .25 * _WorldWet, drift + .06) - pool) * (1 - upright);
                        float glint = step(.93, Smooth(float2(px.x * .09 + _Time.y * .5, px.y * .5)));
                        c.rgb = lerp(c.rgb, half3(.16, .27, .36) + light * .35 + glint * .22, pool * .60);
                        c.rgb *= 1 - edge * .22;
                    }
                    // Grass and sand that show through the snow are pale with frost.
                    if (_WorldWinter > .01 && land > .5) c.rgb = lerp(c.rgb, light * half3(.86, .98, 1.10) + half3(.02, .035, .055), .58 * _WorldWinter);
                    if (_WorldSnow > .01 && land > .5)
                    {
                        float lies = step(.86 - .53 * _WorldSnow, drift + light * .10);
                        if (upright > .5) lies = step(1 - .30 * _WorldSnow * saturate(light * 1.7 - .25), Hash(px));
                        half3 white = lerp(half3(.60, .71, .87), half3(.96, .985, 1), saturate(light * 1.15 + drift * .55 - .06));
                        c.rgb = lerp(c.rgb, white, lies * .90);
                    }
                    if (_WorldHeat > .01 && land > .5) c.rgb = lerp(c.rgb, c.rgb * half3(1.12, 1.02, .82) + half3(.03, .02, 0), _WorldHeat);
                }
                return c * i.color;
            }
            ENDHLSL
        }
    }
}
