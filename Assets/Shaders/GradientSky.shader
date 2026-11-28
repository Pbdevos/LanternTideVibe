Shader "Skybox/GradientSun" {
    Properties {
        _TopColor ("Top Color", Color) = (0.23, 0.42, 0.82, 1)
        _HorizonColor ("Horizon Color", Color) = (1.0, 0.72, 0.48, 1)
        _GroundColor ("Ground Color", Color) = (0.32, 0.27, 0.36, 1)
        _SunColor ("Sun Color", Color) = (1.0, 0.9, 0.72, 1)
        _SunDir ("Sun Direction", Vector) = (0.32, 0.77, -0.56, 0)
        _SunSize ("Sun Size", Float) = 0.02
    }
    SubShader {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float3 worldDir : TEXCOORD0;
            };

            float4 _TopColor;
            float4 _HorizonColor;
            float4 _GroundColor;
            float4 _SunColor;
            float4 _SunDir;
            float _SunSize;

            v2f vert (appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldDir = v.vertex.xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                float3 d = normalize(i.worldDir);
                float h = saturate(d.y);
                float3 col = lerp(_HorizonColor.rgb, _TopColor.rgb, pow(h, 0.55));
                col = lerp(_GroundColor.rgb, col, saturate(d.y * 6.0 + 0.5));
                float3 sunDir = normalize(_SunDir.xyz);
                float s = saturate(dot(d, sunDir));
                col += _SunColor.rgb * (pow(s, 1.0 / max(_SunSize, 0.001)) * 2.5 + pow(s, 16.0) * 0.22);
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
