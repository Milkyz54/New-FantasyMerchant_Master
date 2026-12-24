// The night the studio logo appears out of: mist over a dark lake, rays from the moon, a few far stars.
Shader "FantasyMerchant/StudioNight"
{
    Properties { [PerRendererData] _MainTex ("Unused", 2D) = "white" {} _T ("Seconds", Float) = 0 _Eye ("Middle of the ring on screen, picture points to a screen height, moonlight", Vector) = (0.5, 0.6, 1000, 0) }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma target 3.0
            #include "UnityCG.cginc"

            float _T; float4 _Eye;
            struct Point { float4 at : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Seen { float4 at : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            Seen Vertex(Point v) { Seen o; o.at = UnityObjectToClipPos(v.at); o.color = v.color; o.uv = v.uv; return o; }

            float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float Noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), f.x), f.y); }
            float Mist(float2 p) { float v = 0, a = .5; for (int i = 0; i < 4; i++) { v += Noise(p) * a; p = p * 2.03 + 17.1; a *= .5; } return v; }

            float4 Fragment(Seen i) : SV_Target
            {
                float wide = _ScreenParams.x / _ScreenParams.y;
                float2 p = (i.uv - _Eye.xy) * float2(wide, 1);                         // from the middle of the ring, 1 = height of the screen
                float far = length(p), zoom = _Eye.z / 1000;
                float3 c = lerp(float3(.0008, .0026, .0042), float3(.0002, .0005, .0011), saturate(far * .95));

                float drift = Mist(p * 2.4 / lerp(1, zoom, .4) + float2(_T * .05, -_T * .02) + Mist(p * 3 + _T * .04));
                float mist = saturate(drift * 1.7 - .55); mist *= mist;
                c += mist * lerp(float3(.0030, .0170, .0150), float3(.0010, .0045, .0065), saturate(far * 1.1)) * saturate(_T * .8);

                float2 way = p / max(far, .001);
                float rays = Noise(way * 5.2 + float2(_T * .05, 30)) * Noise(way * 11.5 + float2(60 - _T * .07, _T * .04));
                c += rays * rays * _Eye.w * smoothstep(.95, .1, far) * float3(.060, .052, .030);
                c += _Eye.w * exp(-far * far * 7) * float3(.0050, .0075, .0060);

                float2 cell = p * 46 / lerp(1, zoom, .15), at = floor(cell); float seed = Hash(at + 3.7);
                float2 off = frac(cell) - .5 - (float2(Hash(at + 1.3), Hash(at + 8.1)) - .5) * .7;
                c += step(.955, seed) * exp(-dot(off, off) * 260) * (.55 + .45 * sin(_T * (1 + seed * 3) + seed * 90)) * float3(.30, .33, .28) * saturate(_T);

                c *= 1 - .55 * smoothstep(.55, 1.05, length((i.uv - .5) * float2(1.15, 1)) * 1.35);
                c += (Hash(i.at.xy + frac(_T) * 61) - .5) * .0007;                      // no bands in the dark
                float a = i.color.a; return float4(max(c, 0) * a, a);
            }
            ENDHLSL
        }
    }
}
