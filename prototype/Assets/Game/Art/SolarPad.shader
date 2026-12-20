Shader "Kart/Solar Pad"
{
    Properties { _Color ("Heat", Color) = (1,.55,.02,1) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half4 _Color;
            struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            v2f vert(appdata_base a)
            {
                v2f o; o.pos=UnityObjectToClipPos(a.vertex); o.uv=a.texcoord.xy; return o;
            }
            half4 frag(v2f i):SV_Target
            {
                float x=abs(i.uv.x-.5)*2;
                float y=i.uv.y+.26*x;
                float row=clamp(floor((y-.24)/.228),0.,2.);
                float pulse=.5+.5*cos(_Time.y*9-row*1.9);
                float d=max(abs(y-.354-row*.228)-.073, (x-.82)*.5);
                float aa=clamp(fwidth(d),.002,.03);
                float halo=exp2(-max(0.,d)*48);
                half3 ink=lerp(half3(.28,.05,.015),_Color.rgb,smoothstep(-.017,-.006,-d));
                ink=lerp(ink,half3(1,1,.69),smoothstep(.022,.056,-d)*(.65+.35*pulse));
                float edge=smoothstep(.008-aa,.008+aa,d);
                ink=lerp(ink,_Color.rgb,edge);
                return half4(ink*(1+.38*pulse),lerp(1.,halo*(.7+.3*pulse),edge));
            }
            ENDCG
        }
    }
}
