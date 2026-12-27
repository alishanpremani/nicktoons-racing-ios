// Compress the eye islands of a combined mesh in driver space. The head
// can be exported with any axis and unit convention, even without skinning.
Shader "Kart/Face Lids"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _EyePlane ("Eye plane", Vector) = (0,1,0,0)
        _Up ("Local rise per metre", Vector) = (0,1,0,0)
        _Open ("Openness", Float) = 1
        _Glossiness ("Smoothness", Range(0,1)) = .5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard vertex:pose addshadow noforwardadd
        #pragma target 3.0
        struct Input { float3 viewDir; };
        fixed4 _Color;
        half _Glossiness;
        float4 _EyePlane, _Up;
        float _Open;
        void pose(inout appdata_full v)
        {
            float h = dot(_EyePlane, v.vertex);
            // Restrict to eyes and lashes. Teeth and trim can share their materials.
            if (h > -.22 && h < .28)
            {
                v.vertex.xyz += _Up.xyz * (h * (_Open - 1));
                float3 axis = normalize(_EyePlane.xyz);
                v.normal = normalize(v.normal + axis * (dot(axis, v.normal) * (1/_Open - 1)));
            }
        }
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            o.Albedo = _Color.rgb;
            o.Smoothness = _Glossiness;
            o.Alpha = 1;
        }
        ENDCG
    }
    Fallback "Diffuse"
}
