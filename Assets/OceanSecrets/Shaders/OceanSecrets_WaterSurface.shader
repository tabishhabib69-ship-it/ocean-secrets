Shader "OceanSecrets/WaterSurface"
{
    // Lightweight two-sided ocean surface for URP. No grab pass, no reflections probes,
    // no depth texture: just animated analytic ripples, fresnel, a sun glint, and a
    // "Snell window" look when seen from below.
    Properties
    {
        _ShallowColor ("Surface Colour (from above)", Color) = (0.10, 0.55, 0.65, 1)
        _DeepColor ("Grazing Colour (from above)", Color) = (0.03, 0.22, 0.34, 1)
        _BelowWindowColor ("Window Colour (from below)", Color) = (0.55, 0.88, 0.95, 1)
        _BelowMirrorColor ("Mirror Colour (from below)", Color) = (0.03, 0.20, 0.28, 1)
        _AlphaAbove ("Alpha From Above", Range(0,1)) = 0.55
        _AlphaBelow ("Alpha From Below", Range(0,1)) = 0.92
        _RippleScale ("Ripple Scale", Float) = 0.35
        _RippleSpeed ("Ripple Speed", Float) = 0.6
        _RippleStrength ("Ripple Strength", Range(0,1)) = 0.35
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "WaterSurface"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ShallowColor;
                half4 _DeepColor;
                half4 _BelowWindowColor;
                half4 _BelowMirrorColor;
                half _AlphaAbove;
                half _AlphaBelow;
                float _RippleScale;
                float _RippleSpeed;
                half _RippleStrength;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half fogFactor : TEXCOORD1;
            };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.fogFactor = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            // height-field gradient of 4 crossing sine waves
            float2 RippleGradient(float2 p, float t)
            {
                float2 g = 0;
                float2 d1 = float2(0.8, 0.6);   float k1 = 1.0;
                float2 d2 = float2(-0.5, 0.86); float k2 = 1.7;
                float2 d3 = float2(0.2, -0.98); float k3 = 2.6;
                float2 d4 = float2(-0.9, -0.43);float k4 = 3.9;
                g += d1 * k1 * cos(dot(d1, p) * k1 + t * 1.0) * 0.50;
                g += d2 * k2 * cos(dot(d2, p) * k2 - t * 1.3) * 0.30;
                g += d3 * k3 * cos(dot(d3, p) * k3 + t * 1.7) * 0.15;
                g += d4 * k4 * cos(dot(d4, p) * k4 - t * 2.1) * 0.08;
                return g;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float t = _Time.y * _RippleSpeed;
                float2 grad = RippleGradient(i.positionWS.xz * _RippleScale, t) * _RippleStrength * 0.25;
                float3 n = normalize(float3(-grad.x, 1.0, -grad.y));

                float3 toCam = _WorldSpaceCameraPos - i.positionWS;
                float3 V = normalize(toCam);
                bool below = _WorldSpaceCameraPos.y < i.positionWS.y;

                Light mainLight = GetMainLight();
                half3 col;
                half alpha;

                if (!below)
                {
                    half fres = pow(1.0 - saturate(dot(n, V)), 3.0);
                    col = lerp(_ShallowColor.rgb, _DeepColor.rgb, fres);
                    float3 R = reflect(-mainLight.direction, n);
                    half glint = pow(saturate(dot(R, V)), 220.0) * 2.0;
                    col += glint * mainLight.color;
                    alpha = saturate(lerp(_AlphaAbove, 0.97, fres) + glint);
                }
                else
                {
                    // looking up from below: n flips; direction from camera to surface point
                    float3 rayDir = -V;                    // points up towards surface
                    float3 nb = -n;                        // surface normal as seen from below
                    float cosT = saturate(dot(rayDir, -nb));
                    // Snell window: inside ~48.6 degrees we see the sky, outside it mirrors the sea
                    half window = smoothstep(0.55, 0.72, cosT);
                    half shimmer = saturate(0.5 + 0.5 * dot(grad, float2(1, 1)) * 6.0);
                    col = lerp(_BelowMirrorColor.rgb, _BelowWindowColor.rgb * (0.85 + 0.3 * shimmer), window);
                    alpha = _AlphaBelow;
                }

                col = MixFog(col, i.fogFactor);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
