Shader "Kart/PowderMist"
{
    Properties { _Density ("Mist density", Range(0,1)) = .69 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half _Density;
            struct Varyings
            {
                float4 pos : SV_POSITION;
                half3 normal : TEXCOORD0;
                half3 view : TEXCOORD1;
            };

            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.view = UnityWorldSpaceViewDir(mul(unity_ObjectToWorld, v.vertex).xyz);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half falloff = saturate(dot(n, normalize(i.view)));
                half3 color = lerp(half3(.67,.75,.95), half3(1,.96,.96), saturate(n.y + .45));
                return half4(color, _Density * falloff * falloff);
            }
            ENDCG
        }
    }
}
