Shader "Custom/Island"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0,1,0,1)   // 绿色
        _BottomColor ("Bottom Color", Color) = (0.55,0.27,0.07,1) // 棕色
        _TopRatio ("Top Ratio", Range(0, 1)) = 0.1 // 顶部颜色的比例
        _MinHeight ("Minimum Height", Float) = 0 // 最低高度
        _MaxHeight ("Maximum Height", Float) = 1 // 最高高度
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        fixed4 _TopColor;
        fixed4 _BottomColor;
        float _TopRatio;
        float _MinHeight;
        float _MaxHeight;

        struct Input
        {
            float3 worldPos;  // 世界坐标
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // 计算当前物体在给定高度范围中的位置比例
            float heightFactor = (IN.worldPos.y - _MinHeight) / (_MaxHeight - _MinHeight);
            // 根据Top Ratio判断当前坐标是否位于顶部比例区域内
            if (heightFactor >= (1.0 - _TopRatio)) {
                o.Albedo = _TopColor.rgb;
            } else {
                o.Albedo = _BottomColor.rgb;
            }
        }
        ENDCG
    }
    FallBack "Diffuse"
}