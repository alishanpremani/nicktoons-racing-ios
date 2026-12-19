Shader "Copper Falls/Cascade"
{
    Properties
    {
        _Color ("Base", Color) = (.06,.48,.64,1)
        _Foam ("Foam", Float) = 0
        _MainTex ("Preview", 2D) = "white" {}
        _Glossiness ("Preview gloss", Float) = .3
        _EmissionColor ("Preview fill", Color) = (0,0,0,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            float _Foam;
            half4 _Color;
            struct Out {
                float4 pos:SV_POSITION;
                float3 p:TEXCOORD0;
                half shade:TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };
            Out vert(appdata_base v) {
                Out o;
                float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
                float t=_Time.y;
                float phase=dot(p.xz,float2(3.7,4.9));
                float wave=sin(t*6+phase)+.45*sin(t*9-phase*1.7);
                p.y+=_Foam*saturate(p.y-.08)*wave*.21;
                p.xz+=v.normal.xz*(1-_Foam)*.04*sin(t*8+phase+p.y*2);
                o.pos=mul(UNITY_MATRIX_VP,float4(p,1));
                o.p=p;
                o.shade=.76+.24*abs(dot(v.normal,float3(.6,.78,.18)));
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            float hash(float2 p) {
                float3 q=frac(p.xyx*float3(.1031,.103,.0973));
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            float cascadeNoise(float2 p) {
                float2 f=frac(p), i=floor(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(i), hash(i+float2(1,0)), f.x),
                            lerp(hash(i+float2(0,1)), hash(i+1), f.x), f.y);
            }
            half4 frag(Out i):SV_Target {
                float t=_Time.y;
                float y=i.p.y;
                float x=dot(i.p.xz,float2(.763,1.147));
                float2 uv=float2(x*3,y*.32+t*1.69);
                uv=lerp(uv,i.p.xz*2.9+float2(t*.84,t*.3),_Foam);
                half flow=cascadeNoise(uv);
                half detail=cascadeNoise(uv*float2(2.4,1.9)+float2(.12,-.74)*t);
                half streak=smoothstep(.56,.83,flow*.61+detail*.39);
                half bubble=smoothstep(.53,.78,detail*.55+flow*.45);
                half3 white=half3(.85,1,1);
                half3 water=lerp(_Color.rgb,half3(.06,.76,.87),flow);
                water=lerp(water,white,streak*.8);
                half3 foam=lerp(half3(.21,.73,.86),white,saturate(.26+flow*.49+bubble));
                half4 c=half4(i.shade*lerp(water,foam,max(_Foam,1-smoothstep(.3,1.8,y+detail*.64))),1);
                UNITY_APPLY_FOG(i.fogCoord,c);
                return c;
            }
            ENDCG
        }
    }
}
