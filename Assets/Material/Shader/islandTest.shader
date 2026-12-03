Shader "Custom/StandardWithHeightBasedColor"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0, 1, 0, 1)
        _BottomColor ("Bottom Color", Color) = (0.5, 0.25, 0, 1)
        _HeightThreshold ("Height Threshold", Float) = 1.0
        _Glossiness ("Smoothness", Range(0, 1)) = 0.5
        _Metallic ("Metallic", Range(0, 1)) = 0.0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows

        struct Input
        {
            float3 worldPos; // 世界坐标，获取高度
        };

        fixed4 _TopColor;
        fixed4 _BottomColor;
        float _HeightThreshold;

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // 计算高度比例
            float heightRatio = saturate(IN.worldPos.y / _HeightThreshold);
            
            // 使用 step 函数实现硬切换的颜色分层
            float t = step(0.5, heightRatio);
            fixed4 color = lerp(_BottomColor, _TopColor, t);

            // 设定材质颜色
            o.Albedo = color.rgb;
            // o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
        }
        ENDCG
    }
    FallBack "Standard"
}