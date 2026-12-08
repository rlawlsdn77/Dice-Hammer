// 공격 범위 부채꼴 (기획서 3-4 "공격 범위 미리보기")
// Quad 하나에 부채꼴을 그린다. UV 가운데 = 플레이어, UV +V 방향 = 정면, UV 가장자리(r = 1) = 사거리.
// Quad 크기를 사거리 × 2로 맞추면 r = 1이 정확히 사거리가 된다 (AimPreview가 맞춰 줌).
Shader "DiceHammer/AimFan"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0.85, 0.2, 1)
        _Angle ("Angle (deg)", Range(1, 360)) = 90
        _FillAlpha ("Fill Alpha", Range(0, 1)) = 0.25
        _EdgeAlpha ("Edge Alpha", Range(0, 1)) = 0.9
        _EdgeWidth ("Edge Width (반지름 비율)", Range(0.001, 0.2)) = 0.035
        _Softness ("Edge Softness (반지름 비율)", Range(0.001, 0.05)) = 0.01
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
            Name "AimFan"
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
                float _Angle;
                half _FillAlpha;
                half _EdgeAlpha;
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
                float2 p = input.uv * 2.0 - 1.0;          // -1 ~ 1, +y = 정면
                float r = length(p);                      // 0 = 플레이어, 1 = 사거리
                float a = abs(atan2(p.x, p.y));           // 정면에서 벌어진 각도 (라디안)
                float halfAngle = radians(_Angle) * 0.5;

                // 가장자리까지 거리 (반지름 비율). 양수 = 부채꼴 안
                float outerDist = 1.0 - r;
                float sideAngle = halfAngle - a;
                float sideDist = sideAngle < HALF_PI ? r * sin(sideAngle) : r;
                if (_Angle >= 359.0)
                {
                    sideDist = 1.0;
                }
                float d = min(outerDist, sideDist);

                float inside = smoothstep(0.0, _Softness, d);
                float edge = 1.0 - smoothstep(_EdgeWidth, _EdgeWidth + _Softness, d);

                // 안쪽은 바깥으로 갈수록 조금 진하게
                half fill = _FillAlpha * lerp(0.4, 1.0, r);
                half alpha = inside * lerp(fill, _EdgeAlpha, edge) * _Color.a;
                return half4(_Color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
