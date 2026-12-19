Shader "Coast/Lagoon"
{
    Properties { _Color ("Ocean",Color)=(.03,.25,.58,1) }
    SubShader
    {
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            struct V {float4 pos:SV_POSITION;float2 p:TEXCOORD0;UNITY_FOG_COORDS(1)};
            V vert(appdata_base v)
            {
                V o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.p=mul(unity_ObjectToWorld,v.vertex).xz;
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            half4 frag(V i):SV_Target
            {
                float2 p=i.p;
                float t=_Time.y;
                float d=length(_WorldSpaceCameraPos.xz-p);
                float s=sin(p.x*.79+t*.94+sin(p.y*1.29))+sin(p.y*2.1-t*.81+cos(.38*p.x));
                half3 c=lerp(half3(.03,.78,.7),half3(.018,.19,.42),smoothstep(8,86,d));
                c+=.045*s+smoothstep(1.75,2,s)*.52*(1-smoothstep(24,68,d));
                half4 result=half4(c,1);
                UNITY_APPLY_FOG(i.fogCoord,result);
                return result;
            }
            ENDCG
        }
    }
}
