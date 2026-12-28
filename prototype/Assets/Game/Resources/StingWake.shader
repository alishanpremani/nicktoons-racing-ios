Shader "Racing/StingWake"
{
    Properties { _Gold("Powered",Float)=0 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off
            Blend One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Data { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            Data vert(appdata_base v)
            {
                Data o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.uv=v.texcoord.xy;
                return o;
            }
            half _Gold;
            half4 frag(Data i):SV_Target
            {
                half3 edge=lerp(half3(1,.03,.49),half3(1,.46,.01),_Gold);
                half3 core=lerp(half3(.38,1,1),half3(1,1,.75),_Gold);
                float y=i.uv.y*2-1;
                if(i.uv.x<0)
                    return half4(lerp(core,edge,smoothstep(.2,.85,abs(y))),1);
                float age=i.uv.x;
                float t=age*3.5-_Time.y*2.2;
                float path=.62*abs(frac(t)-.5)-.15+.39*abs(frac(2.5*t)-.5);
                float d=min(abs(y-path),abs(y+path+.21));
                float field=saturate(1-abs(y));
                float flash=1-smoothstep(.03,.165,d);
                float opacity=saturate(.52*field+flash)*(1-smoothstep(.16,1,age))*saturate(4*field);
                return half4(lerp(edge,core,flash)*opacity,opacity);
            }
            ENDCG
        }
    }
}
