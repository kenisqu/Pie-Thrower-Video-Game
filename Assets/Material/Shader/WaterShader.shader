Shader "Custom/WaterShader"
{
    Properties
    {
        _Color ("Color", Color) = (0.3,0.5,0.8,0.8)
        _MainTex ("Water Texture", 2D) = "white" {}
        _WaveSpeed ("Wave Speed", Float) = 0.5
        _WaveAmp ("Wave Amplitude", Float) = 0.2
        _WaveFreq ("Wave Frequency", Float) = 1
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent"}
        LOD 100

        CGPROGRAM
        #pragma surface surf Lambert alpha

        sampler2D _MainTex;
        fixed4 _Color;
        float _WaveSpeed;
        float _WaveAmp;
        float _WaveFreq;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
        };

        void surf (Input IN, inout SurfaceOutput o)
        {
            float2 waveOffset = float2(
                sin((IN.worldPos.x + IN.worldPos.z) * _WaveFreq + _Time.y * _WaveSpeed) * _WaveAmp,
                cos((IN.worldPos.x - IN.worldPos.z) * _WaveFreq + _Time.y * _WaveSpeed) * _WaveAmp
            );
            
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex + waveOffset) * _Color;
            o.Albedo = c.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}