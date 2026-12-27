Shader "Racing/PaintedScenery"
{
    Properties { _Clock("Race seconds", Float) = 0 _Kind("Motion", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            struct incoming {float4 p:POSITION; float3 n:NORMAL; fixed4 pigment:COLOR;};
            struct varyingData {float4 pos:SV_POSITION; fixed3 paint:COLOR; UNITY_FOG_COORDS(0)};
            float _Clock, _Kind;
            varyingData vert(incoming v)
            {
                varyingData o;
                float3 p=v.p.xyz;
                float w=v.pigment.a, t=_Clock;
                float phase=unity_ObjectToWorld._m03*.33+unity_ObjectToWorld._m23;
                // Only tips of flags, branches and flexible fins carry paint weights.
                if(_Kind==1) p.y+=w*1.65*sin(2.55*t+phase+.43*p.z);
                else if(_Kind==2) {
                    p.y+=7*(frac(w+.13*t)-w);
                    p.x+=.17*sin(1.5*t+phase+p.y);
                }
                else if(_Kind==3) {
                    p.y+=5*(frac(w-.34*t)-w);
                    p.x+=sin(t*1.5+p.z+phase);
                }
                else if(_Kind==4) {
                    p.y+=1.8*(frac(w+1.66*t)-w);
                    p.x+=.16*sin(t*5+p.z);
                }
                else if(_Kind==5) {
                    p.y+=.37*sin(t+p.x+phase);
                    p.x+=.36*cos(t*1.38+p.z);
                }
                else p.z+=w*.38*sin(4*t+p.x*1.6+phase);
                float3 n=UnityObjectToWorldNormal(v.n);
                float l=abs(dot(n, normalize(float3(.32,.77,-.52))));
                o.paint=v.pigment.rgb*(.73+.3*l)+half3(.01,.015,.04)*(1-l);
                if(_Kind==5) o.paint*=1.12+.22*sin(t*3+phase+p.z);
                o.pos=UnityObjectToClipPos(float4(p,1));
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            fixed4 frag(varyingData i):SV_Target
            {
                fixed4 c=fixed4(i.paint,1);
                UNITY_APPLY_FOG(i.fogCoord,c);
                return c;
            }
            ENDCG
        }
    }
}
