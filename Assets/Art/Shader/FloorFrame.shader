// 바닥에 눕힌 Quad 하나에 사각 테두리만 그린다 (안쪽은 비움).
// 십자 금색 칸 테두리(Mat_GoldFrame)가 쓴다. Quad 크기 = 칸 크기, 테두리는 칸 안쪽으로 _EdgeWidth만큼.
// 십자 숫자처럼 캐릭터 몸에 가려지지 않게 깊이 테스트를 끈다(ZTest Always). 숫자(Overlay 큐)는 이보다 나중에 그려져 위에 보인다.
Shader "DiceHammer/FloorFrame"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0.8, 0.1, 1)
        _EdgeWidth ("Edge Width (칸 비율)", Range(0.01, 0.5)) = 0.12
        _Softness ("Edge Softness (칸 비율)", Range(0.001, 0.05)) = 0.02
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
            Name "FloorFrame"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _EdgeWidth;
                float _Softness;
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
                // 가장 가까운 칸 가장자리까지 거리 (칸 비율, 0 = 가장자리, 0.5 = 가운데)
                float2 uv = input.uv;
                float d = min(min(uv.x, 1.0 - uv.x), min(uv.y, 1.0 - uv.y));

                // 가장자리에서 _EdgeWidth 안쪽까지만 칠한다
                float edge = 1.0 - smoothstep(_EdgeWidth, _EdgeWidth + _Softness, d);
                return half4(_Color.rgb, edge * _Color.a);
            }
            ENDHLSL
        }
    }
}
