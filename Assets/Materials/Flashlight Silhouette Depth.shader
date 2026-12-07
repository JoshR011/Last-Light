Shader "Hidden/LastLight/Flashlight Silhouette Depth"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Resolve Silhouette Depth"
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment ResolveSilhouetteDepth
            #pragma multi_compile_local _FLASHLIGHT_DEPTH_MSAA_2 _FLASHLIGHT_DEPTH_MSAA_4 _FLASHLIGHT_DEPTH_MSAA_8
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            // Match the camera's sample count so every covered part of an edge contributes depth.
            #if defined(_FLASHLIGHT_DEPTH_MSAA_4)
                #define FLASHLIGHT_DEPTH_SAMPLES 4
            #elif defined(_FLASHLIGHT_DEPTH_MSAA_8)
                #define FLASHLIGHT_DEPTH_SAMPLES 8
            #else
                #define FLASHLIGHT_DEPTH_SAMPLES 2
            #endif

            // Stereo views store each eye in a texture-array slice; ordinary cameras use a single texture.
            #if defined(UNITY_STEREO_INSTANCING_ENABLED) || defined(UNITY_STEREO_MULTIVIEW_ENABLED)
                Texture2DMSArray<float, FLASHLIGHT_DEPTH_SAMPLES> _FlashlightNativeDepth;
                #define LOAD_FLASHLIGHT_DEPTH(pixel, sampleIndex) LOAD_TEXTURE2D_ARRAY_MSAA(_FlashlightNativeDepth, pixel, unity_StereoEyeIndex, sampleIndex)
            #else
                Texture2DMS<float, FLASHLIGHT_DEPTH_SAMPLES> _FlashlightNativeDepth;
                #define LOAD_FLASHLIGHT_DEPTH(pixel, sampleIndex) LOAD_TEXTURE2D_MSAA(_FlashlightNativeDepth, pixel, sampleIndex)
            #endif
            float4 _FlashlightDepthSize;

            float ResolveSilhouetteDepth(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                int2 pixel = int2(input.texcoord * _FlashlightDepthSize.xy);
                // Initialize to sky depth; reversed-Z platforms put nearer surfaces at larger values.
                #if UNITY_REVERSED_Z
                    float nearestDepth = 0.0;
                #else
                    float nearestDepth = 1.0;
                #endif
                UNITY_UNROLL
                for (int sampleIndex = 0; sampleIndex < FLASHLIGHT_DEPTH_SAMPLES; sampleIndex++)
                {
                    // Keep the nearest covered sample instead of allowing an uncovered sky sample to win.
                    float depth = LOAD_FLASHLIGHT_DEPTH(pixel, sampleIndex);
                    #if UNITY_REVERSED_Z
                        nearestDepth = max(nearestDepth, depth);
                    #else
                        nearestDepth = min(nearestDepth, depth);
                    #endif
                }
                return nearestDepth;
            }
            ENDHLSL
        }
    }
}
