Shader "Custom/CollectibleGlow"
{
    Properties
    {
        [MainColor] _BaseColor ("Main Color", Color) = (0.1, 0.85, 1.0, 1.0)
        [HDR] _GlowColor ("Glow Color (HDR)", Color) = (0.2, 1.8, 2.5, 1.0)
        _RimPower ("Edge Glow Sharpness", Range(0.5, 8.0)) = 2.2
        _PulseSpeed ("Pulse Speed", Range(0.0, 10.0)) = 3.0
        _PulseMin ("Min Pulse Intensity", Range(0.1, 1.5)) = 0.7
        _PulseMax ("Max Pulse Intensity", Range(1.0, 4.0)) = 1.6
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque" 
            "RenderPipeline" = "UniversalPipeline" 
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS  : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _GlowColor;
                float _RimPower;
                float _PulseSpeed;
                float _PulseMin;
                float _PulseMax;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS);

                OUT.positionCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.normalWS = normInputs.normalWS;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 normalWS = normalize(IN.normalWS);
                float3 viewDirWS = normalize(GetWorldSpaceViewDir(IN.positionWS));

                float ndotv = saturate(dot(normalWS, viewDirWS));
                float rim = pow(1.0 - ndotv, _RimPower);

                float wave = sin(_Time.y * _PulseSpeed) * 0.5 + 0.5;
                float pulse = lerp(_PulseMin, _PulseMax, wave);

                float3 finalColor = (_BaseColor.rgb * 0.4 + _GlowColor.rgb * rim) * pulse;
                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
}