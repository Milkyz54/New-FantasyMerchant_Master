// Slow water over a zone's painted ground. A stream is a ribbon along its own line: the first coordinate says how far a place lies from
// the middle, the second how far down it is, both in pixels, so everything on it drifts down round every bend at a walking pace. A pond
// is a sheet that only lays wandering ripples over what is painted there, so lily pads and carp stay in sight. Neither covers anything
// that is not water in the painted picture below.
Shader "FantasyMerchant/WorldRiver"
{
    Properties
    {
        _MainTex ("Painted ground", 2D) = "black" {}
        _Land ("Left and bottom of the ground in pixels, its width and height", Vector) = (0,0,1,1)
        _Run ("Pixels a second, length, 1 for a pond", Vector) = (11,100,0,0)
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #pragma target 3.0
            #pragma vertex Vertex
            #pragma fragment Fragment

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 world : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _Land;
                float4 _Run;
            CBUFFER_END
            float _WorldWinter;

            Varyings Vertex(Attributes input)
            {
                Varyings o;
                float3 at = TransformObjectToWorld(input.positionOS);
                o.positionCS = TransformWorldToHClip(at);
                o.uv = input.uv;
                o.world = at.xy * 24;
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

            // The colours of the painted water (grounds.py, WATER) from its third one up.
            half3 Water(int k)
            {
                k = clamp(k, 0, 8);
                half3 warm = k < 1 ? Tone(1, 39, 55) : k < 2 ? Tone(1, 51, 70) : k < 3 ? Tone(1, 65, 84) : k < 4 ? Tone(3, 82, 98) : k < 5 ? Tone(7, 106, 118)
                    : k < 6 ? Tone(15, 138, 146) : k < 7 ? Tone(44, 185, 196) : k < 8 ? Tone(111, 230, 234) : Tone(200, 251, 246);
                half3 cold = k < 1 ? Tone(20, 44, 64) : k < 2 ? Tone(26, 56, 80) : k < 3 ? Tone(34, 70, 96) : k < 4 ? Tone(46, 88, 114) : k < 5 ? Tone(64, 112, 138)
                    : k < 6 ? Tone(96, 146, 168) : k < 7 ? Tone(140, 186, 204) : k < 8 ? Tone(190, 222, 234) : Tone(232, 246, 252);
                return lerp(warm, cold, _WorldWinter * .8);
            }

            half3 Ground(float2 px) { return SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, (px + .5 - _Land.xy) / _Land.zw, 0).rgb; }

            // Water is painted in clear blues: neither the dark roots of the grass nor flowers, pads and fish.
            half Wet(half3 c) { return c.b > .025 && ((c.b > c.g * 1.08 && c.r < c.b * .4) || (c.g > .7 && c.r < c.g * .8)) ? 1 : 0; }

            half4 Fragment(Varyings i) : SV_Target
            {
                float2 px = floor(i.world + .001);
                half3 c = Ground(px);
                clip(Wet(c) - .5);
                float t = _Time.y, bay = (fmod(abs(px.x) + 2 * fmod(abs(px.y), 2), 4) + .5) / 4 - .5;

                if (_Run.z > .5)
                {
                    // Rings of light that wander over a pond, never more than a pixel wide.
                    float2 at = px + float2(t * 1.7, -t * _Run.x);
                    float n = Smooth(at * float2(.050, .105)) + .5 * Smooth(px * float2(.115, .24) + float2(-t * .10, t * .13) + 60);
                    float line_ = abs(n - .78), torn = Smooth(px * float2(.09, .16) + float2(t * .16, 9));
                    float2 spark = floor(px / 7);
                    float when = Hash(spark + 11);
                    bool glint = when > .94 && frac(t * .17 + when * 91) < .07 && all(px - spark * 7 >= float2(1, 3)) && all(px - spark * 7 <= float2(3, 3));
                    if (glint) return half4(Water(7), .85);
                    if (line_ < .022 && torn > .46) return half4(Water(6), .42);
                    if (line_ < .06 && torn > .40) return half4(Water(5), .30);
                    return half4(Water(1), n < .46 + bay * .1 ? .26 : 0);
                }

                // The ribbon's own coordinates at the middle of this pixel.
                float2 off = (px + .5 - i.world) / float2(ddx(i.world.x), ddy(i.world.y));
                float2 own = i.uv + ddx(i.uv) * off.x + ddy(i.uv) * off.y;
                float side = floor(own.x + .5), down = floor(own.y + .5), run = down - t * _Run.x;

                // Broad dark and light tongues, drawn out along the way.
                float slow = down - t * _Run.x * .72;
                float level = 2.5 + (Smooth(float2(side * .13 + 20, slow * .038)) - .5) * 2.6 + (Smooth(float2(side * .30 + 70, run * .085)) - .5) * 1.7;

                // Threads of light, each in a lane of its own, a little faster in the middle than at the banks.
                float lane = floor((side + 64) / 2), kind = Hash(float2(lane, 5));
                float ahead = down - t * _Run.x * (1.25 - .018 * abs(side) + .18 * kind) + kind * 151;
                float row = floor(ahead / 34), at_ = ahead - row * 34, luck = Hash(float2(lane + 9, row));
                float long_ = 7 + 15 * Hash(float2(lane + 31, row));
                if (luck > .52 && at_ < long_)
                    level += (fmod(side + 64, 2) < 1 ? 2.5 : 1.2) * (luck > .80 ? 1.6 : 1) * saturate((long_ - at_) / 5) * saturate((at_ + 2) / 5);
                else if (luck < .17 && at_ < long_ + 8) level -= 1;

                // Foam where the water rubs along its banks, carried off in flakes.
                half near = Wet(Ground(px + float2(1, 0))) * Wet(Ground(px - float2(1, 0))) * Wet(Ground(px + float2(0, 1))) * Wet(Ground(px - float2(0, 1)));
                half wide = Wet(Ground(px + float2(3, 0))) * Wet(Ground(px - float2(3, 0))) * Wet(Ground(px + float2(0, 3))) * Wet(Ground(px - float2(0, 3)));
                float flake = Smooth(float2(side * .10, run * .16)) + .35 * Smooth(float2(side * .4 + 8, run * .43));
                if (near < .5) level = flake > .66 ? 7.6 : flake > .44 ? 5.2 : 3.4;
                else if (wide < .5) level = flake > .86 ? 6.4 : level + .9;

                float ends = saturate(min(down, _Run.y - down) / 22);
                return half4(Water((int)floor(level + bay * .8 + .5)), ends > bay + .5 ? 1 : 0);
            }
            ENDHLSL
        }
    }
}
