// The logo of the studio. Every point knows when it is born (Born.png, made by Doc/Dev/StudioLogo/logo.py): the gold comes hot out of the light and cools,
// the moon waxes, the castle lights up from its gate, the river runs. When all has arrived, the picture is the owner's, with light moving over it.
Shader "FantasyMerchant/StudioLogo"
{
    Properties
    {
        [PerRendererData] _MainTex ("Logo", 2D) = "black" {}
        _Born ("Born", 2D) = "black" {}
        _Slope ("Slope", 2D) = "gray" {}
        _Halo ("Halo", 2D) = "black" {}
        _T ("Seconds", Float) = 0
        _Moon ("Moon: from new (0) to full (1), castle in the dark (0..1)", Vector) = (0, 0, 0, 0)
        _Shine ("Where the band of light is, how strong, light x, light y", Vector) = (-2000, 0, 0, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma target 3.5
            #include "UnityCG.cginc"

            Texture2D _MainTex, _Born, _Slope, _Halo; SamplerState sampler_MainTex, sampler_Slope, sampler_Born;
            float _T; float4 _Moon, _Shine;
            static const float2 Size = float2(998, 992);

            struct Point { float4 at : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Seen { float4 at : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            Seen Vertex(Point v) { Seen o; o.at = UnityObjectToClipPos(v.at); o.color = v.color; o.uv = v.uv; return o; }

            float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float Noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), f.x), f.y); }

            float Seconds(float4 b) { return (b.r * 65280 + b.g * 255) / 2000; }
            float4 BornAt(float2 texel) { return _Born.Load(int3(clamp(texel, 0, Size - 1), 0)); }

            // Smooth between points, but only between points of the same thing.
            float When(float2 uv, float kind)
            {
                float2 p = uv * Size - .5, i = floor(p), f = p - i; float sum = 0, all = 1e-5;
                for (int k = 0; k < 4; k++) { float2 o = float2(k & 1, k >> 1), w = lerp(1 - f, f, o); float4 b = BornAt(i + o); float g = w.x * w.y * step(abs(b.b - kind), .02); sum += Seconds(b) * g; all += g; }
                return kind < .02 ? 99 : sum / all;
            }

            float4 HaloAt(float2 uv)
            {
                float2 p = uv * Size * .5 - .5, i = floor(p), f = p - i; float4 sum = 0;
                for (int k = 0; k < 4; k++) { float2 o = float2(k & 1, k >> 1), w = lerp(1 - f, f, o); float4 h = _Halo.Load(int3(clamp(i + o, 0, Size * .5 - 1), 0)); sum += w.x * w.y * float4(Seconds(h), 0, h.b, h.a); }
                return sum;
            }

            // x: how much of the land here has its light, y: how much of it is water that has just come.
            float2 Lit(float2 uv)
            {
                float2 p = uv * Size - .5, i = floor(p), f = p - i, sum = 0;
                for (int k = 0; k < 4; k++)
                {
                    float2 o = float2(k & 1, k >> 1), w = lerp(1 - f, f, o); float4 b = BornAt(i + o); int kind = (int)(b.b * 255 / 16 + .5); float age = _T - Seconds(b);
                    sum += w.x * w.y * (kind < 6 || kind > 8 ? float2(1, 0) : float2(smoothstep(0, kind == 8 ? .22 : .5, age), kind == 8 ? exp(-max(age, 0) * 4.2) * smoothstep(-.02, .08, age) : 0));
                }
                return sum;
            }

            // Sharp when the picture is drawn larger than it is, and from the smaller copies when it is drawn smaller.
            float4 Picture(float2 uv, float2 dx, float2 dy)
            {
                float2 step2 = float2(length(dx * Size), length(dy * Size));
                if (max(step2.x, step2.y) > 1.05) return _MainTex.SampleGrad(sampler_MainTex, uv, dx, dy);
                float2 p = uv * Size, c = floor(p - .5) + .5, f = p - c;
                float2 w0 = f * (-.5 + f * (1 - .5 * f)), w1 = 1 + f * f * (-2.5 + 1.5 * f), w2 = f * (.5 + f * (2 - 1.5 * f)), w3 = f * f * (-.5 + .5 * f), w12 = w1 + w2;
                float2 a = (c - 1) / Size, b = (c + w2 / w12) / Size, d = (c + 2) / Size;
                float4 s = _MainTex.SampleLevel(sampler_MainTex, float2(b.x, a.y), 0) * w12.x * w0.y + _MainTex.SampleLevel(sampler_MainTex, float2(a.x, b.y), 0) * w0.x * w12.y
                    + _MainTex.SampleLevel(sampler_MainTex, b, 0) * w12.x * w12.y + _MainTex.SampleLevel(sampler_MainTex, float2(d.x, b.y), 0) * w3.x * w12.y + _MainTex.SampleLevel(sampler_MainTex, float2(b.x, d.y), 0) * w12.x * w3.y;
                return max(s / (w12.x * w0.y + w0.x * w12.y + w12.x * w12.y + w3.x * w12.y + w12.x * w3.y), 0);
            }

            float4 Fragment(Seen i) : SV_Target
            {
                float2 uv = i.uv, dx = ddx(uv), dy = ddy(uv), p = float2(uv.x, 1 - uv.y) * Size;
                float4 born = BornAt(floor(uv * Size)); int kind = (int)(born.b * 255 / 16 + .5); float metal = _Born.SampleLevel(sampler_Born, uv, 0).a;
                float3 lean = _Slope.SampleLevel(sampler_Slope, uv, 0).rgb; float2 n = lean.rg * 2 - 1;
                float4 c = Picture(uv, dx, dy); float age = _T - When(uv, born.b), light = dot(c.rgb, float3(.3, .59, .11));

                // The river: two copies of the water drift along its way and take turns.
                if (kind == 8)
                {
                    float2 way = float2(n.x, -n.y) / Size; float a = frac(_T * .55), b = frac(_T * .55 + .5);
                    float2 from = uv - way * a * 13, back = uv - way * b * 13;
                    float3 one = abs(BornAt(floor(from * Size)).b - born.b) < .02 ? _MainTex.SampleLevel(sampler_MainTex, from, 0).rgb : c.rgb, two = abs(BornAt(floor(back * Size)).b - born.b) < .02 ? _MainTex.SampleLevel(sampler_MainTex, back, 0).rgb : c.rgb;
                    float3 water = lerp(one, two, abs(a * 2 - 1)); water += water * water * 1.6 * (.5 + .5 * sin(_T * 5 + p.x * .11 + p.y * .23)); c.rgb = lerp(c.rgb, water, saturate(age * 2) * .85);
                }

                float cover = c.a, here = 0; float3 add = 0;
                if (kind == 5)
                {
                    float d = distance(p, float2(497, 273.5)); here = smoothstep(0, .7, age);
                    c.rgb *= lerp(1, lerp(.12, 1, _Moon.x), smoothstep(150, 40, d));                     // the shine round the moon grows with it
                    c.rgb *= 1 + smoothstep(.22, .6, light) * .63 * sin(_T * 2.6 + Hash(floor(p / 26)) * 40);   // the painted stars twinkle
                }
                else if (kind == 4)
                {
                    float2 q = (p - float2(497, 273.5)) / 52; float edge = sqrt(saturate(1 - q.y * q.y)), day = smoothstep(-.10, .16, q.x - edge * (1 - 2 * _Moon.x) * 1.12);
                    here = smoothstep(0, .5, age); c.rgb *= lerp(.045, 1.06, day);
                }
                else if (kind >= 6 && kind <= 8)
                {
                    float2 land = Lit(uv); float lit = land.x, fresh = exp(-max(age, 0) * 4.2) * smoothstep(-.02, .08, age); here = _Moon.y;
                    float flicker = .82 + .18 * sin(_T * 7 + Hash(floor(p / 9)) * 30) * sin(_T * 3.1 + p.x);
                    c.rgb *= lerp(lerp(float3(.030, .045, .055), 1, kind == 7 ? smoothstep(492, 450, p.y) * .8 : 0), 1, lit);
                    add += (kind == 6 ? float3(1, .58, .20) * lean.b * (fresh * 2.4 + lit * .34 * flicker) : float3(.9, .55, .2) * fresh * light * (kind == 7 ? 1.4 : 0)) * here; add += float3(.55, .95, 1) * land.y * (.20 + light * 2.0) * here;
                }
                else if (kind == 14)
                {
                    float burst = exp(-max(age, 0) * 1.9); here = smoothstep(0, .12, age); float facet = .5 + .5 * sin(_T * 1.7 + light * 14 + (p.x - 490) * .10 + p.y * .05);
                    c.rgb *= 1 + burst * 2.5 + .35 * facet; add += (float3(.10, .85, .42) * lean.b * (.10 + .22 * facet * facet) + float3(.35, 1, .65) * burst * .55) * here;
                }
                else if (kind != 0)
                {
                    bool silver = kind >= 10 && kind <= 13; float heat = exp(-max(age, 0) * (kind == 3 ? 1.9 : silver ? 3.2 : 2.5)), rim = exp(-max(age, 0) * 15);
                    here = smoothstep(0, silver ? .30 : .09, age); float boil = Noise(p * .09 + float2(0, -_T * 1.7)) * .7 + Noise(p * .23 + _T) * .5;
                    float3 molten = silver ? c.rgb * 2.2 + float3(.55, .80, .62) * (.10 + light) : lerp(float3(1, .26, .03), float3(1, .70, .26), saturate(boil * .75 + heat * .35)) * (.30 + light * 2.4 + boil * .35);
                    c.rgb = lerp(c.rgb, molten, saturate(heat * 1.15) * metal); add += rim * metal * here * (silver ? float3(.7, 1, .85) : float3(1, .82, .5)) * .9;
                }

                // Before the gold is poured, the night stands where the letter will be.
                if (kind == 3) { float sky = smoothstep(0, .7, _T - 2.25 - distance(p, float2(497, 273.5)) / 330); c.rgb = lerp(float3(.0012, .0050, .0062), c.rgb, here); add *= here; here = max(here, sky); }

                // Light over the metal: it follows every curl of the carving, and leaves glitter behind.
                float3 face = normalize(float3(n * 1.5, .62)), toLight = normalize(float3(_Shine.zw - p, 260)); float shine = pow(saturate(dot(face, normalize(toLight + float3(0, 0, 1)))), 26);
                float along = p.x * .82 + p.y * .57 - _Shine.x, band = exp(-along * along / 1500) + .55 * exp(-(along + 74) * (along + 74) / 260);
                float settled = smoothstep(.2, 1, age) * metal * cover;
                add += settled * float3(1, .80, .48) * (shine * (.16 + 1.5 * light) * (.35 + _Shine.y) + band * _Shine.y * (.10 + 1.7 * light + shine * .9));
                float2 cell = floor(p / 5), off = frac(p / 5) - .5; float seed = Hash(cell), wink = pow(saturate(sin(_T * (1.6 + seed * 2.4) + seed * 77)), 34);
                add += settled * step(.90, Hash(cell + 5.1)) * wink * exp(-dot(off, off) * 22) * (.5 + 2.6 * band * _Shine.y) * float3(1, .93, .75);

                // What is still hot lights up its surroundings; what lies above the night throws a shadow on it.
                float4 halo = HaloAt(uv); float since = _T - halo.x, hot = exp(-max(since, 0) * 2.3) * smoothstep(-.10, .12, since);
                add += max(0, halo.b - .014) * float3(1, .47, .15) * .42 * hot * (kind >= 10 && kind <= 13 ? float3(.32, .9, 2.2) * .7 : 1);
                float shade = kind >= 4 && kind <= 8 ? 0 : halo.a * smoothstep(0, .6, since);

                float a = saturate(cover * here), all = saturate(a + (1 - a) * shade * .8);
                return float4(c.rgb * a + add, all) * i.color.a;
            }
            ENDHLSL
        }
    }
}
