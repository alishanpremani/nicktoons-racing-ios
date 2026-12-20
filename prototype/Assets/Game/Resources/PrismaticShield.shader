Shader "Kart/Prismatic Shield"
{
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _State, _Impact;
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float3 local : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 view : TEXCOORD2;
            };
            Varyings vert(appdata_base a)
            {
                Varyings o;
                o.pos=UnityObjectToClipPos(a.vertex);
                o.local=a.vertex.xyz;
                o.normal=UnityObjectToWorldNormal(a.normal);
                o.view=WorldSpaceViewDir(a.vertex);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float3 n=normalize(i.local);
                float age=_State.x;
                float rim=1-saturate(dot(normalize(i.normal),normalize(i.view)));
                float edge=smoothstep(.32,.89,rim);
                float3 pattern=n;
                float sn,cs;
                sincos(age*.65,sn,cs);
                pattern.xz=mul(float2x2(cs,-sn,sn,cs),n.xz);
                // A moving honeycomb fades toward the centre of the view.
                float2 uv=float2(atan2(pattern.x,pattern.z)*3.81972,pattern.y*3.85);
                float2 cell=float2(1,1.73205);
                float2 a=(frac(uv/cell)-.5)*cell;
                float2 b=(frac(uv/cell+.5)-.5)*cell;
                float2 p=abs(dot(a,a)<dot(b,b)?a:b);
                float d=max(p.x,dot(p,float2(.5,.866025)));
                float grid=smoothstep(.456,.49,d)*(1-smoothstep(.74,.98,abs(n.y)));
                float sweep=exp2(-23*abs(n.y+0.16*pattern.x-.8*sin(age*2.75)));
                float pulse=_State.w*(.5+.5*sin(age*25));
                float wave=exp2(-11*abs(length(n-_Impact.xyz)-2.1*_State.z))*(1-_State.z);
                half3 tint=lerp(half3(.055,.44,1),half3(.06,1,.93),saturate(.5+.5*pattern.x+sweep));
                tint=lerp(tint,half3(1,.64,.09),pulse);
                tint=lerp(tint,half3(.91,1,1),saturate(edge*.77+wave+grid*.32+sweep*.3));
                float alpha=.045+edge*.83+rim*.18+grid*(.045+rim*.4)+sweep*(.14+rim*.4)+pulse*.14;
                return half4(tint+wave*.6,saturate(alpha+wave)*_State.y);
            }
            ENDCG
        }
    }
}
