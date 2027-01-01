// The running water of Plumhollow: laid over the painted river as light, shade and foam, so the river keeps its own colours. The first coordinate
// says how far a place lies from the middle of the stream, the second how far down it is, both in pixels (see PlumStream.cs).
Shader "FantasyMerchant/PlumStream"
{
    Properties
    {
        _MainTex ("Painted ground", 2D) = "black" {}
        _Land ("Left and bottom of the ground in pixels, its width and height", Vector) = (0,0,1,1)
        _Run ("Pixels a second, length, half its breadth, 1 when it closes to a ring", Vector) = (17,100,50,0)
        _Ring ("Middle and half size of the river in pixels", Vector) = (0,0,1,1)
        _Murk ("What the city sends down the river, and how much", Vector) = (0,0,0,0)
        _Band ("Its corner and half its breadth; 0 to draw everywhere", Vector) = (0,0,0,0)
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
                float4 _Ring;
                float4 _Band;
                float4 _Murk;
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

            // The blues of the painted river and the evening it mirrors; stone, moss and planks are redder or greener.
            half Wet(float2 px)
            {
                half3 c = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, (px + .5 - _Land.xy) / _Land.zw, 0).rgb;
                return c.b > c.g * .82 && c.g > c.r * 1.22 && c.b > .02 ? 1 : 0;
            }

            half4 Fragment(Varyings i) : SV_Target
            {
                float2 px = floor(i.world + .001);
                clip(Wet(px) - .5);
                if (_Band.y > .5)
                {
                    float2 q = abs(px - _Ring.xy) - _Ring.zw + _Band.x;
                    clip(abs(length(max(q, 0)) + min(max(q.x, q.y), 0) - _Band.x) - _Band.y);
                }
                float t = _Time.y, bay = (fmod(abs(px.x) + 2 * fmod(abs(px.y), 2), 4) + .5) / 4 - .5;

                // The ribbon's own coordinates at the middle of this pixel.
                float2 off = (px + .5 - i.world) / float2(ddx(i.world.x), ddy(i.world.y));
                float2 own = i.uv + ddx(i.uv) * off.x + ddy(i.uv) * off.y;
                float side = floor(own.x + .5), down = floor(own.y + .5), broad = max(8, _Run.z - 20), away = saturate(abs(side) / broad);
                float pace = _Run.x * (1.12 - .42 * away * away), run = down - t * _Run.x;

                // Broad tongues of light and shade that wind a little on their way.
                float wind = 5 * sin(down * .021 - t * .30) + 3 * sin(down * .047 + t * .21);
                float n = Smooth(float2((side + wind) * .085 + 20, (down - t * _Run.x * .82) * .024)) * .62 + Smooth(float2((side + wind) * .20 + 70, run * .060)) * .38;
                half shade = n < .40 + bay * .05 ? .30 : n < .47 + bay * .05 ? .16 : 0, gleam = n > .66 + bay * .05 ? .34 : n > .59 + bay * .05 ? .17 : 0;

                // Threads of light, each in a lane of its own, quicker in the middle than at the banks.
                float lane = floor((side + wind * .6 + 256) / 3), kind = Hash(float2(lane, 5));
                float ahead = down - t * _Run.x * (1.30 - .45 * away + .22 * kind) + kind * 151;
                float row = floor(ahead / 58), at_ = ahead - row * 58, luck = Hash(float2(lane + 9, row)), long_ = 12 + 30 * Hash(float2(lane + 31, row));
                half thread = 0;
                if (luck > .55 && at_ < long_ && fmod(floor(side + wind * .6 + 256), 3) < (luck > .86 ? 2 : 1)) thread = saturate((long_ - at_) / 8) * saturate((at_ + 2) / 6) > .35 + bay * .5 ? (luck > .80 ? .86 : .52) : 0;

                // Foam where the water rubs along its banks, carried off in flakes.
                half near = Wet(px + float2(1, 0)) * Wet(px - float2(1, 0)) * Wet(px + float2(0, 1)) * Wet(px - float2(0, 1));
                half wide = Wet(px + float2(3, 0)) * Wet(px - float2(3, 0)) * Wet(px + float2(0, 3)) * Wet(px - float2(0, 3));
                float flake = Smooth(float2(side * .10 + 4, run * .11)) + .35 * Smooth(float2(side * .4 + 8, run * .31));

                half3 light = lerp(Tone(144, 208, 196), Tone(196, 220, 236), _WorldWinter), white = Tone(226, 246, 236), dark = Tone(12, 42, 72), pale = lerp(Tone(88, 176, 180), Tone(140, 178, 204), _WorldWinter);
                half4 c = shade > 0 ? half4(dark, shade) : half4(pale, gleam);
                if (thread > 0) c = half4(luck > .92 ? white : light, thread);
                if (near < .5) c = flake > .62 ? half4(white, .88) : flake > .42 ? half4(light, .60) : c;
                else if (wide < .5 && flake > .80) c = half4(light, .62);

                float ends = _Run.w > .5 ? 1 : saturate(min(down, _Run.y - down) / 26);
                clip(ends - bay - .5);
                half thick = 1 - (1 - c.a) * (1 - _Murk.a);
                c.rgb = lerp((c.rgb * c.a + _Murk.rgb * _Murk.a * (1 - c.a)) / max(thick, .001), _Murk.rgb, _Murk.a * .5);
                c.a = thick;
                return c;
            }
            ENDHLSL
        }
    }
}
