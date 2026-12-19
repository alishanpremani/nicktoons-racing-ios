Shader "Valley/Reef Pigments"
{
    Properties
    {
        _Color ("Wash", Color) = (1,1,1,1)
        _MainTex ("Preview", 2D) = "white" {}
        _Glossiness ("Roughness", Float) = .2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            struct Result {
                float4 vertex:SV_POSITION;
                half3 pigment:COLOR;
                UNITY_FOG_COORDS(0)
            };
            Result vert(appdata_full input)
            {
                Result o;
                float3 p=mul(unity_ObjectToWorld,input.vertex).xyz;
                float t=_Time.y;
                float phase=input.texcoord.y+t;
                float reach=input.texcoord.x;
                p.x+=sin(phase)*abs(reach)*.19;
                p.y+=step(reach,-.001)*sin(phase*.74)*.44;
                float wave=sin(p.x*2.39+p.y+t)+sin(p.z*3-p.y-t*.61);
                half3 pigment=input.color.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    pigment=GammaToLinearSpace(pigment);
                #endif
                o.pigment=pigment*(.88+.18*saturate(input.normal.y))+
                    half3(.075,.19,.22)*smoothstep(1.25,1.96,wave);
                o.vertex=mul(UNITY_MATRIX_VP,float4(p,1));
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }
            half4 frag(Result i):SV_Target
            {
                half4 c=half4(i.pigment,1);
                UNITY_APPLY_FOG(i.fogCoord,c);
                return c;
            }
            ENDCG
        }
    }
}
