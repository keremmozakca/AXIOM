// Cloth in the wind, for the flags of the Courtyard. The mesh is a flat grid that hangs at its left edge (uv.x = 0, the pole).
// The vertex shader moves every point along Z with two waves that run away from the pole and grow towards the free end, and lets
// the free end sag a little. The normals come from the slope of the same waves, so light and shadow follow the folds.
// Lit by URP (sun, all lamps, ambient light), visible from both sides.
Shader "AXIOM/Flag"
{
    Properties
    {
        [MainTexture] _BaseMap("Picture", 2D) = "white" {}
        [MainColor] _BaseColor("Tint", Color) = (1, 1, 1, 1)
        _Smoothness("Smoothness", Range(0, 1)) = 0.2
        _Height("Wave height (m)", Range(0, 0.6)) = 0.2
        _Waves("Waves per metre", Range(0, 2)) = 0.42
        _Speed("Waves per second", Range(0, 3)) = 0.62
        _Sag("Sag of the free end (m)", Range(0, 0.6)) = 0.16
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _Smoothness;
            float _Height, _Waves, _Speed, _Sag;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 positionWS : TEXCOORD1;
            float3 normalWS : TEXCOORD2;
            half fog : TEXCOORD3;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        Varyings Wave(Attributes input)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);

            float3 p = input.positionOS.xyz;
            float free = input.uv.x; // 0 at the pole, 1 at the free end
            // Neighbouring flags start at another point of the wave.
            float start = dot(TransformObjectToWorld(float3(0, 0, 0)).xz, float2(1.7, 0.6));
            float k1 = TWO_PI * _Waves, k2 = k1 * 2.3;
            float a = k1 * p.x - TWO_PI * _Speed * _Time.y + p.y * 0.9 + start;
            float b = k2 * p.x - TWO_PI * _Speed * 1.7 * _Time.y - p.y * 1.6 + start;
            float height = _Height * smoothstep(0.0, 0.7, free);

            float offset = height * (sin(a) + 0.35 * sin(b));
            float slopeX = height * (k1 * cos(a) + 0.35 * k2 * cos(b));
            float slopeY = height * (0.9 * cos(a) - 0.35 * 1.6 * cos(b));
            p.z += offset;
            p.y -= _Sag * free * free;
            float3 normal = normalize(float3(slopeX, slopeY, -1.0)); // the front looks along -Z

            output.positionWS = TransformObjectToWorld(p);
            output.normalWS = TransformObjectToWorldNormal(normal);
            output.positionCS = TransformWorldToHClip(output.positionWS);
            output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
            output.fog = ComputeFogFactor(output.positionCS.z);
            return output;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Wave
            #pragma fragment Lit
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            half4 Lit(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 view = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float3 normal = normalize(input.normalWS);
                normal = dot(normal, view) < 0 ? -normal : normal; // the side we look at

                InputData data = (InputData)0;
                data.positionWS = input.positionWS;
                data.positionCS = input.positionCS;
                data.normalWS = normal;
                data.viewDirectionWS = view;
                data.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                data.fogCoord = input.fog;
                data.bakedGI = SampleSH(normal);
                data.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                data.shadowMask = half4(1, 1, 1, 1);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
                surface.smoothness = _Smoothness;
                surface.occlusion = 1;
                surface.alpha = 1;

                half4 colour = UniversalFragmentPBR(data, surface);
                colour.rgb = MixFog(colour.rgb, input.fog);
                return half4(colour.rgb, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Shadow
            #pragma fragment Nothing
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            Varyings Shadow(Attributes input)
            {
                Varyings output = Wave(input);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 direction = normalize(_LightPosition - output.positionWS);
                #else
                    float3 direction = _LightDirection;
                #endif
                output.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(output.positionWS, output.normalWS, direction)));
                return output;
            }

            half4 Nothing(Varyings input) : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Wave
            #pragma fragment Depth
            #pragma multi_compile_instancing
            half Depth(Varyings input) : SV_Target { return input.positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Wave
            #pragma fragment DepthNormals
            #pragma multi_compile_instancing
            half4 DepthNormals(Varyings input) : SV_Target { return half4(NormalizeNormalPerPixel(input.normalWS), 0); }
            ENDHLSL
        }
    }
}
