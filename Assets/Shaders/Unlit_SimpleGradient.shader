Shader "Unlit/SimpleGradient"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (1,1,1,1)
        _BottomColor ("Bottom Color", Color) = (0,0,0,1)
        _GradientSmoothness ("Gradient Smoothness", Range(0.001,1)) = 0.1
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
            
            #include "UnityCG.cginc"

            fixed4 _TopColor;
            fixed4 _BottomColor;
            float _GradientSmoothness;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.vertex.yz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Используйте функцию smoothstep для более плавного перехода градиента
                float gradient = smoothstep(0.0, 1.0, i.uv.y * _GradientSmoothness);
                return lerp(_BottomColor, _TopColor, gradient);
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}