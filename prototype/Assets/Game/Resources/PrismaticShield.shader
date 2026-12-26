Shader "Kart/Winged Shield"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "DisableBatching"="True" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _State, _Impact;
            float _Mirror;
            struct Varyings
            {
                float4 pos : SV_POSITION;
                half3 pigment : COLOR;
                half3 normal : TEXCOORD0;
                float3 offset : TEXCOORD1;
            };
            Varyings vert(appdata_full a)
            {
                Varyings o;
                o.pos=UnityObjectToClipPos(a.vertex);
                o.offset=mul((float3x3)unity_ObjectToWorld,a.vertex.xyz);
                o.normal=UnityObjectToWorldNormal(a.normal);
                o.pigment=a.color.rgb;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float3 ray=normalize(i.offset);
                float strike=(1-_State.z)*saturate(.62+dot(ray,_Impact.xyz));
                float warning=_State.w*(.5+.5*sin(_State.x*27));
                float gleam=pow(saturate(cos(i.offset.y*5-_State.x*8)),14);
                half3 light=i.pigment*(.78+.32*abs(dot(normalize(i.normal),float3(.4,.85,.34))));
                light+=half3(.23,.83,1)*saturate(i.pigment.b-.5)*(.45+gleam);
                // Gold mirror facets distinguish a returning shield at racing distance.
                float facet=pow(saturate(cos(dot(ray,float3(6,4,6))-_State.x*5)),8);
                light=lerp(light,light.bgr*half3(1.25,.94,.62)+half3(.54,.37,.1)*facet, _Mirror);
                light+=half3(1,.65,.14)*warning*.85;
                return half4(light+gleam*.27+strike*1.45,1);
            }
            ENDCG
        }
    }
}
