Shader "OceanSecrets/UnderwaterSkybox"
{
    Properties
    {
        _TopColor ("Top Colour", Color) = (0.25, 0.70, 0.78, 1)
        _HorizonColor ("Horizon Colour", Color) = (0.10, 0.52, 0.60, 1)
        _BottomColor ("Bottom Colour", Color) = (0.04, 0.23, 0.27, 1)
        _SurfaceTop ("Above Water Top", Color) = (0.28, 0.52, 0.86, 1)
        _SurfaceHorizon ("Above Water Horizon", Color) = (0.78, 0.88, 0.95, 1)
        _AboveWater ("Above Water (0/1)", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            Name "UnderwaterSky"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor;
                half4 _HorizonColor;
                half4 _BottomColor;
                half4 _SurfaceTop;
                half4 _SurfaceHorizon;
                half _AboveWater;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.dir = i.positionOS.xyz;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float y = normalize(i.dir).y;
                half3 c = y > 0
                    ? lerp(_HorizonColor.rgb, _TopColor.rgb, saturate(pow(y, 0.6)))
                    : lerp(_HorizonColor.rgb, _BottomColor.rgb, saturate(-y * 3.0));
                half3 s = y > 0
                    ? lerp(_SurfaceHorizon.rgb, _SurfaceTop.rgb, saturate(pow(y, 0.5)))
                    : lerp(_SurfaceHorizon.rgb, _BottomColor.rgb, saturate(-y * 3.0));
                c = lerp(c, s, _AboveWater);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
