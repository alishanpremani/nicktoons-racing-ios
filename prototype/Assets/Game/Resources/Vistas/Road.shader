Shader "Racing/PaintedRoad"
{
    Properties
    {
        _MainTex("Grain", 2D)="white"{}
        _Color("Base",Color)=(1,1,1,1)
        _Glow("Bounce", Color)=(0,0,0,0)
        _Band("Verge",Color)=(1,1,1,1)
        _Sea("Underwater", Float)=0
        _Clock("Race seconds", Float)=0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert noforwardadd nolightmap nodynlightmap novertexlights vertex:vert
        #include "UnityCG.cginc"
        struct Input { float2 uv_MainTex; float2 road; float3 shimmer; };
        sampler2D _MainTex;
        fixed4 _Color,_Band,_Glow;
        half _Sea;
        float _Clock;
        void vert(inout appdata_full v,out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input,o);
            o.road=v.texcoord.xy;
            float2 p=mul(unity_ObjectToWorld,v.vertex).xz;
            o.shimmer=float3(p.x,p.y,(p.y+p.x)*.7)+_Clock*float3(.31,-.43,.36);
        }
        void surf(Input i,inout SurfaceOutput o)
        {
            float dist=min(i.road.x,1-i.road.x)*28;
            half3 tex=tex2D(_MainTex,i.uv_MainTex).rgb;
            half3 color=_Color.rgb*tex;
            half wear=1-.085*(1-smoothstep(.09,.48,abs(abs(dist-10)-.84)));
            color*=wear*lerp(.76,1,smoothstep(0,2,dist));
            half3 paint=lerp(_Band.rgb,half3(.98,.88,.64),step(.5,frac(i.road.y*.25)));
            half border=1-smoothstep(.36,.48,dist);
            color=lerp(color,paint,border*.78);
            color=lerp(color,_Band.rgb,.76*(1-smoothstep(.04,.12,abs(dist-.73))));
            o.Albedo=color;
            o.Emission=_Glow.rgb*(.62+tex.r);
            if(_Sea>.5){
                half3 waves=sin(i.shimmer);
                half c=saturate(1-abs(waves.x+waves.y+.6*waves.z));
                o.Emission=half3(.024,.084,.087)*c*c*c;
            }
        }
        ENDCG
    }
    Fallback "Diffuse"
}
