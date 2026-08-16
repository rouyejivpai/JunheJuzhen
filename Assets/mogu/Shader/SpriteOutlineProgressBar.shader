Shader "Custom/SpriteOutlineProgressBar"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _FillColor ("Fill Color", Color) = (0, 1, 0, 1)
        _BackgroundColor ("Background Color", Color) = (0.2, 0.2, 0.2, 1)
        _Progress ("Progress", Range(0, 1)) = 0.5
        _OutlineWidth ("Outline Width", Range(0, 0.1)) = 0.02
        _MinY ("Min Opaque Y (UV)", Range(0, 1)) = 0.0
        _MaxY ("Max Opaque Y (UV)", Range(0, 1)) = 1.0
        
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float, _Progress)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _FillColor)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _BackgroundColor)
                UNITY_DEFINE_INSTANCED_PROP(float, _OutlineWidth)
                UNITY_DEFINE_INSTANCED_PROP(float, _MinY)
                UNITY_DEFINE_INSTANCED_PROP(float, _MaxY)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata_custom
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f_custom
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f_custom vert (appdata_custom IN)
            {
                v2f_custom OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color * _RendererColor;
                #ifdef PIXELSNAP_ON
                OUT.vertex = UnityPixelSnap (OUT.vertex);
                #endif
                return OUT;
            }

            fixed4 frag (v2f_custom IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);
                
                fixed4 c = SampleSpriteTexture(IN.texcoord);
                
                float outWidth = UNITY_ACCESS_INSTANCED_PROP(Props, _OutlineWidth);
                float progress = UNITY_ACCESS_INSTANCED_PROP(Props, _Progress);
                float minY = UNITY_ACCESS_INSTANCED_PROP(Props, _MinY);
                float maxY = UNITY_ACCESS_INSTANCED_PROP(Props, _MaxY);
                fixed4 fillCol = UNITY_ACCESS_INSTANCED_PROP(Props, _FillColor);
                fixed4 bgCol = UNITY_ACCESS_INSTANCED_PROP(Props, _BackgroundColor);
                
                // Calculate Outline (8-direction smooth outline)
                float a1 = SampleSpriteTexture(IN.texcoord + float2(0, outWidth)).a;
                float a2 = SampleSpriteTexture(IN.texcoord + float2(0, -outWidth)).a;
                float a3 = SampleSpriteTexture(IN.texcoord + float2(outWidth, 0)).a;
                float a4 = SampleSpriteTexture(IN.texcoord + float2(-outWidth, 0)).a;
                
                float dia = outWidth * 0.7071;
                float a5 = SampleSpriteTexture(IN.texcoord + float2(dia, dia)).a;
                float a6 = SampleSpriteTexture(IN.texcoord + float2(-dia, dia)).a;
                float a7 = SampleSpriteTexture(IN.texcoord + float2(dia, -dia)).a;
                float a8 = SampleSpriteTexture(IN.texcoord + float2(-dia, -dia)).a;

                float max1 = max(max(a1, a2), max(a3, a4));
                float max2 = max(max(a5, a6), max(a7, a8));
                float maxAlpha = max(max1, max2);
                
                float outlineAlpha = maxAlpha - c.a;
                outlineAlpha = clamp(outlineAlpha, 0.0, 1.0);
                
                // Progress Bar Logic on Outline
                float mappedProgressY = lerp(minY, maxY, progress);
                fixed4 outlineColor = IN.texcoord.y <= mappedProgressY ? fillCol : bgCol;
                
                // Combine Outline and Original
                fixed4 finalColor = lerp(c, outlineColor, outlineAlpha);
                finalColor.a = max(c.a, outlineColor.a * outlineAlpha);
                finalColor *= IN.color; // tint

                return finalColor;
            }
            ENDCG
        }
    }
}
