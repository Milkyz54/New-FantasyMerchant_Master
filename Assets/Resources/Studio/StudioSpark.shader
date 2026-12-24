// Gold dust, soft lights and the two fairies. What is laid over covers; what glows is only added.
Shader "FantasyMerchant/StudioSpark"
{
    Properties { [PerRendererData] _MainTex ("Pieces", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            struct Point { float4 at : POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; };
            struct Seen { float4 at : SV_POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; };
            Seen Vertex(Point v) { Seen o; o.at = UnityObjectToClipPos(v.at); o.color = v.color; o.uv = v.uv; return o; }

            // Lights are reckoned, not painted: a picture has too few steps in the dark and would show its edge.
            float Glow(float2 q) { float r = length(q), f = saturate(1 - r); return f * f * f * (1 / (1 + 26 * r * r)) + .10 * f * f * f * f; }
            float Ray(float along, float off) { float f = saturate(1 - abs(along)); return exp(-abs(off) * 40 / (.03 + f)) * f * f * f; }
            float Flare(float2 q) { float2 d = float2(q.x + q.y, q.x - q.y) * 1.5; float r = length(q); return Ray(q.x, q.y) + Ray(q.y, q.x) + .4 * (Ray(d.x, d.y) + Ray(d.y, d.x)) + .9 * exp(-r * r * 190) + .25 * exp(-r * r * 30) * saturate(1 - r); }

            float4 Fragment(Seen i) : SV_Target
            {
                if (i.uv.w < -.5)
                {
                    float2 q = i.uv.xy; float n = frac(sin(dot(i.at.xy, float2(12.9898, 78.233))) * 43758.5453) - .5;
                    return float4(max(0, i.color.rgb * i.color.a * i.uv.z * (i.uv.w < -1.5 ? Flare(q) : Glow(q)) + n * .0006), 0);
                }
                float4 c = tex2D(_MainTex, i.uv.xy); float a = c.a * i.color.a;       // z: how bright, w: 1 covers, 0 only adds light, -1 soft light, -2 star
                return float4(c.rgb * i.color.rgb * a * i.uv.z, a * i.uv.w);
            }
            ENDHLSL
        }
    }
}
