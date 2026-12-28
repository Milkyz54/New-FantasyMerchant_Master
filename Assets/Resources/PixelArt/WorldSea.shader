// The sea over its painted bed: colours that deepen from the beach, swell that rolls in and breaks, foam that runs up the sand
// and slides back, glitter, and in winter a shelf of ice along the shore with floes adrift beyond it.
// The picture holds the distance from the beach (Doc/Dev/PixelArt/grounds.py): 40 is the waterline, one step a pixel.
Shader "FantasyMerchant/WorldSea"
{
    Properties
    {
        _MainTex ("Distance from the beach", 2D) = "black" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        _Size ("Pixels across and down", Vector) = (2400,1056,0,0)
        _Open ("Open sea: roughness, sunset, northern lights, where the road of light lies in pixels", Vector) = (0,0,0,0)
        _Red ("Red water: middle and half size in pixels", Vector) = (0,0,0,0)
        _Gone ("An island that is not there today: middle and half size in pixels", Vector) = (0,0,0,0)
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
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _Size;
                float4 _Open;
                float4 _Red;
                float4 _Gone;
            CBUFFER_END
            float _WorldWinter;
            float _WorldWind;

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

            // Cracked plates: x is the distance to the nearest crack, y a number of its own for each plate.
            float2 Plates(float2 p)
            {
                float2 c = floor(p), f = frac(p);
                float one = 9, two = 9, own = 0;
                for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 g = float2(x, y), h = c + g;
                        float2 r = g + float2(Hash(h + 7), Hash(h + 31)) * .8 + .1 - f;
                        float d = dot(r, r);
                        if (d < one) { two = one; one = d; own = Hash(h + 53); }
                        else if (d < two) two = d;
                    }
                return float2(sqrt(two) - sqrt(one), own);
            }

            half3 Tone(half r, half g, half b) { return pow(half3(r, g, b) / 255, 2.2); }

            half3 Water(int k)
            {
                k = clamp(k, 0, 9);
                half3 warm = k < 1 ? Tone(16, 58, 104) : k < 2 ? Tone(19, 73, 124) : k < 3 ? Tone(22, 92, 146) : k < 4 ? Tone(26, 116, 166) : k < 5 ? Tone(35, 146, 184)
                    : k < 6 ? Tone(60, 178, 196) : k < 7 ? Tone(104, 206, 204) : k < 8 ? Tone(160, 228, 214) : k < 9 ? Tone(212, 246, 232) : half3(1, 1, 1);
                half3 cold = k < 1 ? Tone(26, 50, 78) : k < 2 ? Tone(34, 64, 94) : k < 3 ? Tone(45, 82, 112) : k < 4 ? Tone(61, 104, 132) : k < 5 ? Tone(86, 132, 154)
                    : k < 6 ? Tone(120, 162, 178) : k < 7 ? Tone(158, 192, 202) : k < 8 ? Tone(196, 218, 226) : k < 9 ? Tone(226, 240, 246) : half3(1, 1, 1);
                return lerp(warm, cold, _WorldWinter);
            }

            // The evening that is seen over the rail (Doc/Dev/PixelArt/longblue_isles.py), bluer, because the light of the hour lies over it.
            half3 Dusk(int k)
            {
                k = clamp(k, 0, 9);
                return k < 1 ? Tone(44, 48, 130) : k < 2 ? Tone(54, 62, 152) : k < 3 ? Tone(68, 82, 176) : k < 4 ? Tone(94, 104, 190) : k < 5 ? Tone(130, 128, 198)
                    : k < 6 ? Tone(178, 148, 190) : k < 7 ? Tone(222, 168, 172) : k < 8 ? Tone(246, 194, 160) : k < 9 ? Tone(255, 226, 180) : Tone(255, 246, 222);
            }

            half4 Fragment(Varyings i) : SV_Target
            {
                float2 px = floor(i.uv * _Size.xy);
                float d = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, (px + .5) / _Size.xy, 0).r * 255 - 40;
                if (_Gone.z > 0) d = lerp(215, d, saturate((length((px - _Gone.xy) / _Gone.zw) - .8) / .2));
                clip(d + 26);
                float t = _Time.y, winter = _WorldWinter;
                float bay = (fmod(px.x + 2 * fmod(px.y, 2), 4) + .5) / 4 - .5;
                float along = Smooth(px * .013) * 6.283;

                // The edge of the water runs up the sand and slides back; ice holds it still.
                float reach = lerp(-9 + 9 * sin(t * .62 + along * 1.7) + 3.5 * sin(t * 1.13 + along * 3.1), -3, winter);
                reach += (Smooth(px * .16) - .5) * 5;
                float e = d - reach;
                if (e < 0)
                {
                    // Sand still wet from the last wave.
                    float damp = saturate(1 + e / 11) * (1 - winter);
                    return half4(Tone(74, 66, 84), damp > .5 + bay * .8 ? .34 * i.color.a : 0) * half4(i.color.rgb, 1);
                }

                float wide = Smooth(px * .008 + float2(t * .010, 0)), near = Smooth(px * .045 + float2(t * .05, t * .03));
                float deep = saturate(e / 185);
                float level = lerp(6.9, 1.3, pow(deep, .52)) + (wide - .5) * 1.8 + (near - .5) * .9;

                // Swell: long crests that come in towards the beach, dark before them and pale behind.
                float open = smoothstep(80, 175, d);
                float turn = lerp(d, 175 - (px.y * .8 - px.x * .12), open) / 58;
                float cycle = turn + t * .17 + (Smooth(px * .011 + 9) - .5) * 1.5;
                float f = frac(cycle), row = floor(cycle);
                float crowd = Smooth(float2((px.x - px.y) * .021 + row * 5.7, row * 3.1 + t * .06));
                float strength = saturate(e / 26) * lerp(1, .8, open) * lerp(1, .55, winter);
                level += strength * (f > .84 ? -1.0 * (f - .84) / .16 : f < .34 ? 1.15 * (1 - f / .34) : 0) * smoothstep(.25, .6, crowd);
                float lace = Smooth(px * .23 + row * 11), torn = Smooth(px * .075 + row * 4.3 + t * .12);
                float broken = lerp(.50, .70, open) + .22 * winter - .10 * _WorldWind - .17 * _Open.x * open;
                level += _Open.x * open * ((near - .5) * 1.4 - .5);
                if (e > 16 && f < .015 + .075 * lace * torn && crowd > broken && torn > .40) level = 9.2 - f * 16;
                else if (e > 16 && f < .20 && crowd > broken && lace > .58 + f) level = max(level, 7.4);

                // Small curved ripples between the crests.
                float2 cell = float2(31, 13), at = px + float2(t * 2.2, 0);
                float line_ = floor(at.y / cell.y);
                at.x += line_ * 17;
                float2 id = float2(floor(at.x / cell.x), line_), q = at - id * cell;
                float own = Hash(id + 3), life = frac(t * .21 + own * 7);
                float half_ = 3 + 8 * sin(life * 3.14159) * (.5 + .5 * own), mid = 14 + 5 * (own - .5), x = q.x - floor(mid);
                float arc = floor(6 - 2.4 * (x / 11) * (x / 11) + .5);
                if (own > .38 && e > 30 && abs(x) < half_)
                {
                    if (q.y == arc) level += 1.9;
                    else if (q.y == arc - 1) level -= .9;
                }

                // Foam on the beach: a white lip, holes in the lace behind it and a last thin line where the wave before is going out.
                float foam = 1 - winter;
                float hole = Smooth(px * .30 + float2(0, t * .4)) * .6 + Smooth(px * .13 - t * .12) * .4;
                if (e < 3.2) level = lerp(level, 9.4, foam);
                else if (e < 15 && hole > .30 + e * .024) level = lerp(level, 8.6 - e * .08, foam);
                float past = 23 + 7 * sin(t * .62 + along * 1.7 - 1.3);
                if (abs(e - past - (near - .5) * 9) < 1.3 && hole > .43) level = lerp(level, 8.4, foam);

                // Glitter.
                float2 spark = floor(px / 6);
                float when = Hash(spark + 11);
                if (when > .955 && frac(t * .33 + when * 91) < .10 && all(px - spark * 6 == float2(2, 3))) level = 9;

                half3 c = Water((int)floor(level + bay * .75 + .5));
                float a = saturate((e + 5) / 11) * .16 + .84;
                if (_Open.y > 0)
                {
                    // The low sun: blue left in the hollows, rose on the crests, and a road of light, thin gold lines that come and go,
                    // close together in its middle and few beside it. It goes with whoever looks, as such a road does.
                    c = lerp(c, Dusk((int)floor(level + bay * .75 + .5)), .84 * _Open.y);
                    float beside = px.x - _Open.w + (Smooth(float2(px.y * .017, t * .10)) - .5) * 150;
                    float road = exp(-beside * beside / 30000);
                    float row_ = floor(px.y / 5), slid = px.x + Hash(float2(row_, 3)) * 97 + 4 * sin(t * .45 + row_ * 1.7);
                    float2 dash = float2(floor(slid / 19), row_);
                    float self = Hash(dash + 71), glow = frac(t * (.16 + .16 * self) + self * 13);
                    float far_ = abs(slid - dash.x * 19 - 9.5), half__ = (2 + 7.4 * self) * sin(glow * 3.14159);
                    if (Hash(dash + 5) < .05 + .80 * road && far_ < half__ && px.y - row_ * 5 < (road > .45 ? 2 : 1))
                        c = lerp(c, road > .35 && far_ < half__ * .55 ? Tone(255, 246, 210) : Tone(255, 208, 122), .92 * _Open.y);
                }
                if (_Open.z > 0)
                {
                    // Northern lights lie on the water in slow green folds.
                    float fold = sin(px.x * .011 + 2.4 * Smooth(px * .006 + t * .05) + t * .22) * .5 + .5;
                    float veil = pow(fold, 6) * (.45 + .55 * Smooth(px * float2(.05, .012) + t * .1));
                    c += lerp(Tone(40, 190, 150), Tone(126, 92, 206), Smooth(px * .004 + 3)) * floor(veil * 7 + bay) / 7 * .90 * _Open.z;
                }
                if (_Red.z > 0)
                {
                    float red = saturate(1.25 - length((px - _Red.xy) / _Red.zw) + (wide - .5) * .7);
                    c = lerp(c, Tone(96, 30, 62) + c * .35, .62 * floor(red * 7 + bay + .5) / 7);
                }

                if (winter > .02)
                {
                    float shelf = winter * (56 + 62 * (Smooth(px * .016 + 4) - .5) + 16 * (Smooth(px * .09) - .5)) * (_Open.w > 0 ? .42 : 1);
                    float2 cut = Plates(px / float2(30, 21));
                    float rise = sin(t * 1.1 + px.x * .02) * 1.2;
                    if (d < shelf)
                    {
                        float ice = 8.1 + (Smooth(px * .07) - .5) * 1.9 + (cut.y - .5) * .7;
                        if (d > shelf * .38 && cut.x < .055) ice -= 2.6;
                        else if (d > shelf * .38 && cut.x < .10) ice += .6;
                        if (shelf - d < 2.5) ice = 9;
                        c = Water((int)floor(ice + bay * .6 + .5));
                        if (ice < 7.4) c = lerp(c, Tone(132, 184, 212), .6);
                        a = 1;
                    }
                    else if (d < shelf + 5 + rise) { c = d < shelf + 3 ? Tone(120, 172, 204) : Tone(58, 104, 142); a = 1; }
                    else
                    {
                        float2 drift = floor(px + float2(t * 1.6, sin(t * .5) * 2));
                        float2 raft = Plates(drift / float2(44, 30));
                        float chance = lerp(.30, .93, saturate((d - shelf) / 150));
                        if (raft.y > chance && raft.x > .16)
                        {
                            float2 below = Plates((drift + float2(0, -4)) / float2(44, 30));
                            bool rim = below.x < .16 || below.y != raft.y;
                            c = rim ? Tone(112, 164, 196) : raft.x < .22 ? half3(.94, .98, 1) : Water(8);
                        }
                    }
                }
                return half4(c, a) * i.color;
            }
            ENDHLSL
        }
    }
}
