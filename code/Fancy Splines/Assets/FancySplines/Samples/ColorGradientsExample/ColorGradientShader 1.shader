Shader "Unlit/ColorGradientShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ColorA ("Color A", Color) = (1, 1, 1, 1)
        _ColorB ("Color B", Color) = (0, 0, 0, 1)
        _GradientMode ("GradientMode", Int) = 1 // 0 = Blend, 1 = Fixed, 2=PingPong
        _RepeatCount ("RepeatCount", int) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float2 uv1 : TEXCOORD1;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float2 uv1 : TEXCOORD1;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _ColorA;
            float4 _ColorB;
            int _RepeatCount;
            int _GradientMode;

            float RemapFloat (float value, float from1, float to1, float from2, float to2)
            {
                return  (value - from1) / (to1 - from1) * (to2 - from2) + from2;
            }
            

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.uv1 = v.uv1;
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float m = (i.uv1.x * _RepeatCount);
                float t = m % 1;
                float4 color;
                switch (_GradientMode)
                {
                case 0:
                    color = lerp(_ColorA, _ColorB, t);
                    break;
                case 1:
                    const int colorIndex = (int)RemapFloat(i.uv1.x, 0, 1, 0, _RepeatCount);
                    color = colorIndex % 2 * _ColorA + (colorIndex+1) % 2 * _ColorB;
                    break;
                case 2:
                    float interp = cos(i.uv1.x * UNITY_PI * 50) * 0.2f + 0.24;
                    color =  lerp(_ColorA, _ColorB, interp);
                    break;
                }
                
                return color;
               
                
            }
            ENDCG
        }
    }
}
