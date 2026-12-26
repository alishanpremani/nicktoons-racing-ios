Shader "Kart/Golden Wake"
{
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
            struct Output { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Output vert(appdata_base v)
            {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }
            half4 frag(Output i) : SV_Target
            {
                float age = i.uv.x;
                float phase = age * 16 - _Time.y * 34;
                float y = 2 * i.uv.y - 1;
                float edge = abs(y + age * (.21 * sin(phase) + .13 * sin(phase * 2.3)));
                float burn = age * (.72 + .22 * sin(y * 10 + phase)) + edge * .66;
                float alpha = (1 - smoothstep(.63, 1, burn)) * (1 - smoothstep(.70, 1, age))
                    * (1 - smoothstep(.76, 1, abs(y)));
                half3 heat = lerp(half3(1.5, 1.23, .45), half3(1.24, .46, .01), smoothstep(.09, .51, burn));
                heat = lerp(heat, half3(.92, .08, 0), smoothstep(.54, .97, burn));
                return half4(heat * alpha, alpha);
            }
            ENDCG
        }
    }
}
