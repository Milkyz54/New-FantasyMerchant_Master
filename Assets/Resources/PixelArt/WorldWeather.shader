// Draws a picture as it is, and lets the weather lie on it: snow on roofs and crowns, snow, rain water and heat on the ground.
Shader "FantasyMerchant/WorldWeather"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        _Stands ("Lies flat (0), stands up (1) or stands without catching snow (2)", Float) = 0
        _Sway ("Bends in the wind; above 1 so many times as far", Float) = 0
        _Meadow ("Gusts go over the grass that is painted into it", Float) = 0
        _Shimmer ("Air shimmers over it in the heat", Float) = 0
        _Texel ("Size of one pixel", Vector) = (0,0,0,0)
        _Away ("How far the ground itself has moved past, as at sea", Vector) = (0,0,0,0)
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
                float air : TEXCOORD2;
                half4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Stands;
                float _Shimmer;
                float _Sway;
                float _Meadow;
                float4 _Texel;
                float4 _Away;
            CBUFFER_END
            float _WorldSnow;
            float _WorldWet;
            float _WorldHeat;
            float _WorldWinter;
            float _WorldWind;

            // How far the wind bends something rooted here, at this time: a slow breath, a quicker shiver, and gusts that travel over the land.
            float Bend(float2 root)
            {
                float t = _Time.y, own = root.x * .37 + root.y * .23;
                float gust = sin(root.x * .11 + root.y * .05 - t * .75) * sin(root.x * .043 - t * .31);
                gust = saturate(gust * 1.6);
                float breath = sin(t * 1.25 + own) * .55 + sin(t * 2.9 + own * 2.3) * .20;
                return (breath * (.55 + gust * .9) + gust * 1.1) * (.55 + 1.5 * _WorldWind);
            }

            Varyings Vertex(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                float3 at = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                o.air = 0;
                if (_Sway > .5)
                {
                    // Only the top corners move, so the foot stays where it is and the crown leans.
                    float3 root = TransformObjectToWorld(float3(0, 0, 0));
                    o.air = Bend(root.xy + _Away.xy);
                    float3 up = TransformObjectToWorld(at) - root;
                    float tall = max(0, up.y);
                    float3 away = TransformObjectToWorld(float3(1, 0, 0)) - root;
                    float far = o.air * .052 * max(1, _Sway) * sqrt(tall);
                    // However hard it blows, what bends further than usual does not lie down flat.
                    if (_Sway > 1.01) far = tall * .6 * tanh(far / max(1e-3, tall * .6));
                    at.x += far / max(1e-3, abs(away.x));
                }
                o.positionCS = TransformObjectToHClip(at);
                o.world = TransformObjectToWorld(at).xy + _Away.xy;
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
                if (_Sway > .5)
                {
                    // Leaves stir by one pixel in small patches; every picture has an empty edge at least that wide.
                    float stir = sin(px.x * .55 + px.y * .31 + _Time.y * 2.1) * sin(px.y * .47 - px.x * .13 - _Time.y * 1.4) * (1 + abs(i.air));
                    half4 near = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv + float2(stir > .62 ? _Texel.x : stir < -.62 ? -_Texel.x : 0, 0), 0);
                    if (near.a > .5 && c.a > .5 && c.g > c.r * .8) c = near;
                }
                if (_Meadow > .5 && c.g > c.r * 1.06 && c.g > c.b * 1.18)
                {
                    // Long broken bands of wind: where one passes, the blades lie over by a pixel or two and show their pale side.
                    float2 at = px / 24;
                    float broken = Smooth(at * .17 - _Time.y * float2(.16, .03)), own = Hash(floor(px / float2(4, 3)));
                    float laid = saturate(sin(at.x * .62 + at.y * .24 + broken * 5 - _Time.y * 2.1) * 1.5 - .45) * saturate(broken * 1.9 - .35) * (.35 + .65 * _WorldWind) * (1 - _WorldSnow);
                    half4 over = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv - float2(floor(laid * 1.8 + own + .22 * sin(_Time.y * 1.6 + own * 20)) * _Texel.x, 0), 0);
                    if (over.g > over.r * 1.06 && over.g > over.b * 1.18) c.rgb = over.rgb;
                    if (Hash(floor(px / float2(1, 3)) + 7) < laid * 1.5) c.rgb = c.rgb * half3(1.30, 1.24, 1.12) + half3(.035, .035, .01);
                }
                half light = dot(c.rgb, half3(.3, .59, .11));

                if (_Stands > .5)
                {
                    if (_WorldSnow > .01 && c.a > .5 && _Stands < 1.5)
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
