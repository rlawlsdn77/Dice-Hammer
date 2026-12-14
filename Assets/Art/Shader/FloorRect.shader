// 바닥에 눕힌 Quad 하나에 직사각형(옅은 안 + 진한 테두리)을 그린다.
// 룰렛 굴리개 돌진 예고 선(Mat_RollerTelegraph · Mat_RollerTelegraphFill)이 쓴다.
// 테두리 굵기는 Quad 비율이라 가로 · 세로를 따로 준다 (길쭉한 Quad에서도 굵기가 같아 보이게).
Shader "DiceHammer/FloorRect"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0.2, 0.15, 1)
        _FillAlpha ("Fill Alpha", Range(0, 1)) = 0.15
        _EdgeAlpha ("Edge Alpha", Range(0, 1)) = 0.9
        _EdgeWidthX ("Edge Width X (가로 비율)", Range(0, 0.5)) = 0.05
        _EdgeWidthY ("Edge Width Y (세로 비율)", Range(0, 0.5)) = 0.008
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "FloorRect"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _FillAlpha;
                half _EdgeAlpha;
                float _EdgeWidthX;
                float _EdgeWidthY;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // 가장자리까지 거리 (0 = 가장자리)
                float dx = min(input.uv.x, 1.0 - input.uv.x);
                float dy = min(input.uv.y, 1.0 - input.uv.y);
                bool isEdge = dx < _EdgeWidthX || dy < _EdgeWidthY;
                half alpha = isEdge ? _EdgeAlpha : _FillAlpha;
                return half4(_Color.rgb, _Color.a * alpha);
            }
            ENDHLSL
        }
    }
}
