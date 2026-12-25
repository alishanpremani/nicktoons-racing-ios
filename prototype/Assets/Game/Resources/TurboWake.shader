Shader "Kart/TurboWake"
{
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Cull Off ZWrite Off
            // Premultiplied colour retains orange edges over sunlit sand.
            Blend One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Drive, _Drift;
            struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; float2 part : TEXCOORD1; };
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half3 fx : TEXCOORD1; };

            Varyings vert(Input a)
            {
                float weight = _Drive.x, steer = _Drive.y, clock = _Drive.z, burst = _Drive.w;
                float part = a.part.x, side = a.part.y;
                float u = a.uv.x, edge = a.uv.y;
                float phase = clock * 33 + side * 2.3;
                float3 p = a.vertex.xyz;
                float intensity = weight;
                if (part > 10.5)
                {
                    // Stagger short ballistic streaks off each rear contact patch.
                    float seed = part - 11;
                    float level = _Drift.x;
                    float phaseOffset = frac(seed * .618 + side * .37);
                    float age = frac(clock * (4.6 + phaseOffset) + phaseOffset);
                    float d = age + u * .19;
                    p = float3(side * .72, -.31, -.93);
                    p.x += (side * (.24 + .42 * phaseOffset) - steer * .56) * d;
                    p.y += d * (1.13 - d) * (.6 + phaseOffset) + edge * .036 * (1 - u * .83);
                    p.z -= d * (.8 + level * .4);
                    intensity = seed < level * 3 ? 1.0 - age * age : 0;
                }
                else if (part < 1.5)
                {
                    float swell = saturate(u * 6);
                    float width = (.106 + .24 * swell) * (1.0 - u * .88);
                    width *= (1 + .12 * sin(phase - u*19) + .36 * burst) * sqrt(weight);
                    float d = u * (2.17 + .15 * sin(phase) + .50 * burst) * weight;
                    p.z -= d;
                    p.x += side * .112 * d + u*u * (.46 * steer + .08 * sin(phase - u*10));
                    p.y += d * .093 + u * .055 * sin(phase - u*15);
                    if (part < .5) p.x += edge * width;
                    else p.y += edge * width * .76;
                }
                else if (part < 2.5)
                {
                    float radius = (.30 + burst * .27) * sqrt(weight);
                    p.xy += float2(edge, u*2-1) * radius;
                    p.z -= .04;
                }
                else
                {
                    float age = frac(clock * (2.2 + .15 * part) + part * .618 + side * .24);
                    float d = (age * 2.85 + .18 + u * (.24 + .32 * burst)) * weight;
                    float spread = frac(part * .73);
                    p.x += side * d * (.08 + spread * .32) + steer * age*age * .5;
                    p.x += edge * (.022 + burst * .022) * weight;
                    p.y += (.04 + .27 * frac(part * .32)) * d;
                    p.z -= d;
                    intensity *= 4 * age * (1 - age);
                }
                Varyings o;
                o.pos = UnityObjectToClipPos(float4(p,1));
                o.uv = a.uv;
                o.fx = half3(part, intensity, burst);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half u = i.uv.x, r = abs(i.uv.y);
                half strength = i.fx.y, pulse = i.fx.z;
                half tier = i.fx.x > 10.5 ? _Drift.x : _Drift.y;
                half3 tint = tier < 1.5 ? half3(.04,.76,1) : tier < 2.5 ?
                    half3(1,.56,.025) : half3(1,.09,.63);
                if (i.fx.x > 10.5)
                {
                    half alpha = strength * (1 - r*r);
                    return half4(lerp(tint,half3(1,1,1),saturate(1-r-u)) * alpha * 1.6, alpha);
                }
                if (i.fx.x < 1.5)
                {
                    half heat = saturate(1.18 - r - u*.48);
                    half3 color = lerp(half3(1,.08,.015),half3(1,.70,.035),smoothstep(.24,.59,heat));
                    color = lerp(color,half3(1,1,.86),smoothstep(.62,.89,heat));
                    color = lerp(color,half3(.35,.91,1),saturate(1-u*5)*heat);
                    if (tier > 0) color = lerp(tint, half3(1,1,1),smoothstep(.48,.93,heat));
                    half opacity = strength * smoothstep(0,.45,heat) * (1-smoothstep(.66,1,u));
                    return half4(color * opacity * (1.14 + .32*pulse), opacity);
                }
                half2 q = half2(r,u*2-1);
                half core = saturate(1-dot(q,q));
                half alpha = core * core * strength;
                if (i.fx.x < 2.5)
                    return half4(half3(1,.48,.08)*alpha*(.65+pulse),alpha*.35);
                return half4(half3(1.3,.88,.16)*alpha,alpha*.83);
            }
            ENDCG
        }
    }
}
