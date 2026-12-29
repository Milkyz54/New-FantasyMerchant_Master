// Everything that stands in Pearlmere: the waves far above draw a moving net of light over it, and when the page has taken the colour blue only
// orange, grey and cream are left. The colours come back in a ring that grows from one place (_PearlBlue: place, how wide, how much is missing).
Shader "FantasyMerchant/PearlCity"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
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
                float2 world : TEXCOORD1;
                half4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
            CBUFFER_END
            float4 _PearlBlue;      // where the colours come back from, how far they are back, how much is missing
            float4 _PearlLight;     // the colour of the net of light and how strong it is
            float _PearlTime;       // the city's own time: it goes on while somebody talks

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

            float Net(float2 p, float t)
            {
                float2 q = p + float2(sin(p.y * .55 + t * .7), cos(p.x * .47 - t * .6)) * 1.1;
                float a = sin(q.x * 1.15 + sin(q.y * .83 + t)) + sin(q.y * 1.35 + sin(q.x * .71 - t * .9));
                return saturate(1 - abs(a) * 5.5);
            }

            half4 Fragment(Varyings i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.color;
                float2 spot = floor(i.world * 24) / 24;                      // on the picture's own dots
                float t = floor(_PearlTime * 9) / 9;
                float light = Net(spot, t) * _PearlLight.a;
                light = floor(light * 4 + .5) / 4 * .5;
                c.rgb += c.rgb * _PearlLight.rgb * light;
                float far = distance(spot, _PearlBlue.xy);
                float gone = _PearlBlue.w * smoothstep(_PearlBlue.z - 1.6, _PearlBlue.z + 1.6, far);
                float top = max(c.r, max(c.g, c.b)), low = min(c.r, min(c.g, c.b)), wide = max(top - low, 1e-4);
                float hue = top == c.r ? (c.g - c.b) / wide : top == c.g ? 2 + (c.b - c.r) / wide : 4 + (c.r - c.g) / wide;     // 0 red, 1 yellow, 2 green, 4 blue
                float warm = 1 - smoothstep(.42, .95, abs(hue - .42));      // what is orange stays
                float grey = dot(c.rgb, float3(.30, .56, .14));
                float3 pale = grey * float3(1.05, 1.0, .92);
                c.rgb = lerp(c.rgb, lerp(pale, c.rgb, warm), gone);
                float rim = _PearlBlue.w * (1 - smoothstep(0, 1.1, abs(far - _PearlBlue.z)));                                   // the edge of the ring shines
                c.rgb += c.a * rim * float3(.10, .22, .34) * step(.5, _PearlBlue.z);
                return c;
            }
            ENDHLSL
        }
    }
}
