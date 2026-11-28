Shader "Hidden/Game/PostFX" {
    Properties {
        _MainTex ("Base", 2D) = "black" {}
        _BloomTex ("Bloom", 2D) = "black" {}
        _Threshold ("Threshold", Float) = 1
        _BloomIntensity ("Bloom Intensity", Float) = 0.75
        _Exposure ("Exposure", Float) = 1.15
    }
    SubShader {
        Cull Off ZWrite Off ZTest Always

        // Pass 0: threshold + downsample
        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment fragThresh
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Threshold;
            fixed4 fragThresh (v2f_img i) : SV_Target {
                fixed4 c = tex2D(_MainTex, i.uv);
                float l = dot(c.rgb, float3(0.299, 0.587, 0.114));
                float w = smoothstep(_Threshold, _Threshold + 0.6, l);
                return c * w;
            }
            ENDCG
        }

        // Pass 1: 9-tap blur
        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment fragBlur
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 fragBlur (v2f_img i) : SV_Target {
                float2 uv = i.uv;
                float2 ts = _MainTex_TexelSize.xy * 1.5;
                fixed4 sum = tex2D(_MainTex, uv) * 0.25;
                sum += tex2D(_MainTex, uv + float2(ts.x, 0)) * 0.125;
                sum += tex2D(_MainTex, uv - float2(ts.x, 0)) * 0.125;
                sum += tex2D(_MainTex, uv + float2(0, ts.y)) * 0.125;
                sum += tex2D(_MainTex, uv - float2(0, ts.y)) * 0.125;
                sum += tex2D(_MainTex, uv + ts) * 0.0625;
                sum += tex2D(_MainTex, uv - ts) * 0.0625;
                sum += tex2D(_MainTex, uv + float2(ts.x, -ts.y)) * 0.0625;
                sum += tex2D(_MainTex, uv + float2(-ts.x, ts.y)) * 0.0625;
                return sum;
            }
            ENDCG
        }

        // Pass 2: composite - exposure, ACES tonemap, bloom add, saturation, vignette
        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment fragComposite
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            sampler2D _BloomTex;
            float _BloomIntensity;
            float _Exposure;
            fixed4 fragComposite (v2f_img i) : SV_Target {
                fixed3 c = tex2D(_MainTex, i.uv).rgb * _Exposure;
                c += tex2D(_BloomTex, i.uv).rgb * _BloomIntensity;
                c = (c * (2.51 * c + 0.03)) / (c * (2.43 * c + 0.59) + 0.14);
                float l = dot(c, float3(0.299, 0.587, 0.114));
                c = lerp(float3(l, l, l), c, 1.12);
                float2 d = i.uv - 0.5;
                c *= 1.0 - dot(d, d) * 0.55;
                return fixed4(c, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
