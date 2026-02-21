Shader "Custom/2D_SobelOutline"
{
    Properties
    {
        _MainTex ("Main Tex", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _Thickness ("Outline Thickness (UV)", Float) = 1.0
        _Threshold ("Edge Threshold", Float) = 0.2
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;

            float4 _OutlineColor;
            float _Thickness;
            float _Threshold;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv  = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // 计算像素级偏移（这里用纹理尺寸反推更精确，你也可以直接用 _Thickness 当作 UV 偏移）
                float2 texelSize = float2(
                    ddx(uv.x), // 这里是个近似写法，如果你想更精确，可以传 _MainTex_TexelSize
                    ddy(uv.y)
                );

                float2 offset = texelSize * _Thickness;

                // 3x3 邻域偏移
                float2 offsets[9] = {
                    float2(-1,  1), float2(0,  1), float2(1,  1),
                    float2(-1,  0), float2(0,  0), float2(1,  0),
                    float2(-1, -1), float2(0, -1), float2(1, -1)
                };

                // Sobel 核
                float sobelX[9] = { -1, 0, 1, -2, 0, 2, -1, 0, 1 };
                float sobelY[9] = { -1,-2,-1,  0, 0, 0,  1, 2, 1 };

                float gx = 0;
                float gy = 0;

                // 对 Alpha 做卷积
                [unroll]
                for (int idx = 0; idx < 9; idx++)
                {
                    float2 sampleUV = uv + offsets[idx] * offset;
                    float a = tex2D(_MainTex, sampleUV).a;
                    gx += a * sobelX[idx];
                    gy += a * sobelY[idx];
                }

                float edge = sqrt(gx * gx + gy * gy);

                // 当前像素原始颜色
                float4 baseCol = tex2D(_MainTex, uv) * _Color;

                // 是否描边
                float isOutline = step(_Threshold, edge);

                // 只在原图透明区域画描边（避免覆盖内部细节）
                float baseAlpha = baseCol.a;
                float outlineMask = isOutline * (1.0 - step(0.01, baseAlpha)); // baseAlpha < 0.01 才允许描边

                float3 finalRGB = lerp(baseCol.rgb, _OutlineColor.rgb, outlineMask);
                float  finalA   = max(baseAlpha, outlineMask * _OutlineColor.a);

                return float4(finalRGB, finalA);
            }
            ENDCG
        }
    }
}
