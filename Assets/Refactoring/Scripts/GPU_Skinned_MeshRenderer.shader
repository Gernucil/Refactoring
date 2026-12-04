Shader "Custom/GPUSkinnedLit"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            StructuredBuffer<float4> _DeformedVertices;

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;

            struct appdata
            {
                uint vertexID : SV_VertexID;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;

                // Читаем деформированную позицию из GPU-буфера
                float4 deformedPos = _DeformedVertices[v.vertexID];

                // Применяем world transform
                o.pos = UnityObjectToClipPos(deformedPos);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;

                // Простое diffuse освещение
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float diff = saturate(dot(i.worldNormal, lightDir));
                col.rgb *= diff + unity_AmbientSky.rgb;

                return col;
            }
            ENDCG
        }
    }
}