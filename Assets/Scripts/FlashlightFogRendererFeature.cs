/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-03
 * Date Last Updated: 2026-12-16
 * Summary: Applies beam-aware distance fog to scenery and keeps the outdoor sky visible.
 */

using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FlashlightFogRendererFeature : ScriptableRendererFeature
{
    private static readonly float FogCutoffOpticalDepth = Mathf.Log(512f);

    [Header("Fog Material")]
    public Material fogMaterial;

    [Header("Depth Resolve")]
    [SerializeField] private Shader silhouetteDepthShader;

    private FogPass fogPass;
    private NativeFogPass nativeFogPass;
    private SkyBackgroundPass skyBackgroundPass;

    public override void Create()
    {
        // Unity can rebuild renderer features after Inspector changes, so release any previous textures first.
        fogPass?.Dispose();
        skyBackgroundPass?.Dispose();
        // Keep an unobstructed sky image so fully fogged objects can blend into the same background.
        skyBackgroundPass = new SkyBackgroundPass();
        // Replace native opaque fog with the beam-aware pass before transparent objects are drawn.
        nativeFogPass = new NativeFogPass { renderPassEvent = RenderPassEvent.BeforeRenderingOpaques };
        fogPass = new FogPass(silhouetteDepthShader) { renderPassEvent = RenderPassEvent.BeforeRenderingTransparents };
        // The fog shader needs scene color and depth to reconstruct the distance of each visible surface.
        fogPass.ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Color);
    }

    private FlashlightController GetFlashlight(Camera camera)
    {
        // Editor previews and cameras without a flashlight should keep Unity's normal fog rendering.
        if (fogMaterial == null || !fogMaterial.shader.isSupported || camera.cameraType != CameraType.Game) return null;
        PlayerBodyAnimation player = camera.GetComponentInParent<PlayerBodyAnimation>();
        if (player != null && player.MountedFlashlight != null && player.MountedFlashlight.ViewCamera == camera)
        {
            return player.MountedFlashlight;
        }
        return camera.GetComponentInChildren<FlashlightController>();
    }

    public override void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData)
    {
        // Save this camera's fog settings before either render pass changes how they are applied.
        Camera camera = cameraData.camera;
        FlashlightController flashlight = GetFlashlight(camera);
        if (flashlight != null) flashlight.BeginFogOverride();

        if (Application.isPlaying && camera.cullingMask != 0 &&
            (camera.cameraType == CameraType.Game || camera.cameraType == CameraType.SceneView))
        {
            float fogCutoff = GetZombieFogCutoff(camera, flashlight, cameraData.maxShadowDistance);
            ZombieDistanceRendering.UpdateForCamera(camera.transform.position, fogCutoff);
        }
    }

    private static float GetZombieFogCutoff(Camera camera, FlashlightController flashlight, float shadowDistance)
    {
        if (flashlight == null || !flashlight.FogOverrideActive || !flashlight.SceneFogEnabled || camera.orthographic)
        {
            return float.PositiveInfinity;
        }

        // Match the fog shader outside the beam and allow exponential fog to fall below 1/512 visibility.
        float fogDistance = flashlight.SceneFogEnd;
        if (flashlight.SceneFogMode != FogMode.Linear)
        {
            float density = flashlight.SceneFogDensity;
            if (density <= 0f) return float.PositiveInfinity;
            float opticalDepth = flashlight.SceneFogMode == FogMode.ExponentialSquared
                ? Mathf.Sqrt(FogCutoffOpticalDepth)
                : FogCutoffOpticalDepth;
            fogDistance = opticalDepth / density;
        }

        float cutoff = Mathf.Max(0f, fogDistance) / Mathf.Max(1f, flashlight.unlitFogMultiplier) + camera.nearClipPlane;
        Light beam = flashlight.beamLight;
        if (beam != null)
        {
            float beamReach = beam.range + Vector3.Distance(beam.transform.position, camera.transform.position);
            cutoff = Mathf.Max(cutoff, beamReach);
        }
        return Mathf.Max(cutoff, shadowDistance);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        FlashlightController flashlight = GetFlashlight(renderingData.cameraData.camera);
        if (flashlight == null || !flashlight.FogOverrideActive) return;
        fogPass.flashlight = flashlight;
        fogPass.material = fogMaterial;
        bool usesSkybox = renderingData.cameraData.camera.clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox != null;
        fogPass.skyBackground = usesSkybox ? skyBackgroundPass : null;
        if (usesSkybox) renderer.EnqueuePass(skyBackgroundPass);
        // Run both passes for the same camera so native fog is never removed without its replacement.
        renderer.EnqueuePass(nativeFogPass);
        renderer.EnqueuePass(fogPass);
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        // URP makes camera targets available here, after it has allocated them for the current frame.
        fogPass.source = renderer.cameraColorTargetHandle;
        fogPass.depthSource = renderer.cameraDepthTargetHandle;
    }

    protected override void Dispose(bool disposing)
    {
        // Render textures survive between frames and must be released when the renderer is discarded.
        fogPass?.Dispose();
        skyBackgroundPass?.Dispose();
    }

    private class SkyBackgroundPass : DrawSkyboxPass
    {
        public RTHandle color;

        public SkyBackgroundPass() : base(RenderPassEvent.BeforeRenderingOpaques) { }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            // Render only the sky into its own color and depth buffer before scenery can cover it.
            RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
            descriptor.msaaSamples = 1;
            descriptor.bindMS = false;
            descriptor.depthBufferBits = 24;
            RenderingUtils.ReAllocateIfNeeded(ref color, descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_FlashlightSkyBackground");
            ConfigureTarget(color, color);
            ConfigureClear(ClearFlag.All, renderingData.cameraData.camera.backgroundColor);
        }

        public void Dispose() { color?.Release(); }
    }

    private class NativeFogPass : ScriptableRenderPass
    {
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            // Suppress built-in fog on opaque geometry so the later custom pass does not fog it twice.
            CommandBuffer cmd = CommandBufferPool.Get("Flashlight native fog override");
            CoreUtils.SetKeyword(cmd, "FOG_LINEAR", false);
            CoreUtils.SetKeyword(cmd, "FOG_EXP", false);
            CoreUtils.SetKeyword(cmd, "FOG_EXP2", false);
            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
    }

    private class FogPass : ScriptableRenderPass
    {
        public FlashlightController flashlight;
        public Material material;
        public RTHandle source;
        public RTHandle depthSource;
        public SkyBackgroundPass skyBackground;
        private readonly Material silhouetteDepthMaterial;
        private RTHandle temporary;
        private RTHandle silhouetteDepth;
        private Texture2D skyPanorama;
        private int depthSamples;

        public FogPass(Shader silhouetteDepthShader)
        {
            // WebGL uses the resolved depth texture supplied by URP.
            if (Application.platform != RuntimePlatform.WebGLPlayer &&
                silhouetteDepthShader != null && silhouetteDepthShader.isSupported)
            {
                silhouetteDepthMaterial = CoreUtils.CreateEngineMaterial(silhouetteDepthShader);
            }
        }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            // Match the camera's size and color format, but use a resolved color texture for the full-screen shader.
            RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
            descriptor.depthBufferBits = 0;
            descriptor.msaaSamples = 1;
            descriptor.bindMS = false;
            RenderingUtils.ReAllocateIfNeeded(ref temporary, descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_FlashlightFogColor");
            // Individual depth samples are readable only when the camera depth texture exposes its MSAA data.
            depthSamples = silhouetteDepthMaterial != null && depthSource != null && depthSource.rt != null && depthSource.rt.bindTextureMS
                ? depthSource.rt.antiAliasing : 1;
            if (depthSamples > 1)
            {
                // Keep depth in a separate floating-point texture so resolving silhouettes cannot alter scene color.
                descriptor.graphicsFormat = GraphicsFormat.R32_SFloat;
                RenderingUtils.ReAllocateIfNeeded(ref silhouetteDepth, descriptor, FilterMode.Point, TextureWrapMode.Clamp, name: "_FlashlightSilhouetteDepth");
            }
            ConfigureTarget(source);
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (flashlight == null || source == null || temporary == null) return;
            Camera camera = renderingData.cameraData.camera;
            ConfigureSceneFog(camera);
            ConfigureOutdoorSky(camera);
            ConfigureFlashlightBeam();

            CommandBuffer cmd = CommandBufferPool.Get("Flashlight cone fog");
            BindSkyBackground(cmd);
            ResolveSilhouetteDepth(cmd);
            // Apply fog into a temporary texture before copying back; sampling and writing one target is unsafe.
            Blitter.BlitCameraTexture(cmd, source, temporary, material, 0);
            Blitter.BlitCameraTexture(cmd, temporary, source);
            // Transparent particles and glass retain their existing fog; they have no opaque depth here.
            RestoreNativeFogKeywords(cmd);
            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        private void ConfigureSceneFog(Camera camera)
        {
            // Match the fog color to the camera's working color space before sending it to the shader.
            Color fogColor = flashlight.SceneFogColor;
            if (QualitySettings.activeColorSpace == ColorSpace.Linear) fogColor = fogColor.linear;
            material.SetColor("_SceneFogColor", fogColor);
            material.SetVector("_SceneFogSettings", new Vector4((int)flashlight.SceneFogMode, flashlight.SceneFogDensity, flashlight.SceneFogStart, flashlight.SceneFogEnd));
            material.SetFloat("_SceneFogEnabled", flashlight.SceneFogEnabled ? 1f : 0f);
            // Keep the original fog background for cameras without an outdoor panorama.
            bool blendSkybox = skyBackground != null && skyBackground.color != null;
            material.SetFloat("_BlendSkyboxWithFog", blendSkybox ? 1f : 0f);
            // Use the camera's actual rays for both distance fog and the light cone at every viewing angle.
            float halfHeight = Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            material.SetVector("_FogViewForward", camera.transform.forward);
            material.SetVector("_FogViewUp", camera.transform.up * halfHeight);
            material.SetVector("_FogViewRight", camera.transform.right * halfHeight * camera.aspect);
        }

        private void ConfigureOutdoorSky(Camera camera)
        {
            skyPanorama = null;
            Material skybox = RenderSettings.skybox;
            if (flashlight.SceneFogEnabled && camera.clearFlags == CameraClearFlags.Skybox &&
                skybox != null && skybox.HasProperty("_MainTex"))
            {
                DockHouseTravel travel = camera.GetComponentInParent<DockHouseTravel>();
                if (travel == null || !travel.IsInside)
                {
                    skyPanorama = skybox.GetTexture("_MainTex") as Texture2D;
                }
            }

            material.SetFloat("_ShowOutdoorSky", skyPanorama != null ? 1f : 0f);
            if (skyPanorama == null) return;

            float rotation = skybox.HasProperty("_Rotation") ? skybox.GetFloat("_Rotation") * Mathf.Deg2Rad : 0f;
            material.SetVector("_SkyPanoramaRotation", new Vector4(Mathf.Cos(rotation), Mathf.Sin(rotation), 0f, 0f));
        }

        private void ConfigureFlashlightBeam()
        {
            // Use the actual spotlight origin and direction so the clearer cone follows the visible beam.
            Light beam = flashlight.beamLight;
            bool lit = flashlight.IsOn && beam != null && beam.isActiveAndEnabled;
            material.SetFloat("_UnlitFogMultiplier", Mathf.Max(1f, flashlight.unlitFogMultiplier));
            // A little light scattered by the mist makes the beam visible without changing the gray fog color.
            Color glowColor = beam != null ? beam.color : Color.white;
            if (QualitySettings.activeColorSpace == ColorSpace.Linear) glowColor = glowColor.linear;
            material.SetColor("_FlashlightFogLight", glowColor * flashlight.fogGlowStrength);
            Vector3 position = beam != null ? beam.transform.position : flashlight.transform.position;
            Vector3 direction = beam != null ? beam.transform.forward : flashlight.ViewCamera.transform.forward;
            material.SetVector("_FlashlightPosition", new Vector4(position.x, position.y, position.z, lit ? 1f : 0f));
            material.SetVector("_FlashlightDirection", direction);
            // Match the spotlight's full spread and reach so the visible cone joins its lit footprint.
            material.SetVector("_VisibleBeamShape", new Vector4(
                beam != null ? beam.range : 0f,
                beam != null ? Mathf.Tan(beam.spotAngle * 0.5f * Mathf.Deg2Rad) : 0f,
                flashlight.beamStartRadius, 0f));
            // Cosine thresholds give the shader the same inner and outer cone angles as the spotlight.
            material.SetVector("_FlashlightCone", new Vector4(
                beam != null ? Mathf.Cos(beam.spotAngle * 0.5f * Mathf.Deg2Rad) : 1f,
                beam != null ? Mathf.Cos(beam.innerSpotAngle * 0.5f * Mathf.Deg2Rad) : 1f,
                beam != null ? beam.range : 0f, flashlight.beamFogDensityMultiplier));
        }

        private void BindSkyBackground(CommandBuffer cmd)
        {
            if (skyBackground != null && skyBackground.color != null)
            {
                // Use the sky behind each surface, rather than a flat gray that would reveal its outline.
                cmd.SetGlobalTexture("_FlashlightSkyBackground", skyBackground.color.nameID);
            }
            if (skyPanorama != null)
            {
                cmd.SetGlobalTexture("_SkyPanorama", skyPanorama);
            }
        }

        private void ResolveSilhouetteDepth(CommandBuffer cmd)
        {
            bool resolveSilhouettes = depthSamples > 1 && silhouetteDepth != null;
            material.SetFloat("_UseSilhouetteDepth", resolveSilhouettes ? 1f : 0f);
            if (resolveSilhouettes)
            {
                // URP resolves to the farthest depth sample, which becomes sky along MSAA silhouettes.
                // Use the nearest covered sample for fog so partially covered trees cannot leak color.
                CoreUtils.SetKeyword(silhouetteDepthMaterial, "_FLASHLIGHT_DEPTH_MSAA_2", depthSamples == 2);
                CoreUtils.SetKeyword(silhouetteDepthMaterial, "_FLASHLIGHT_DEPTH_MSAA_4", depthSamples == 4);
                CoreUtils.SetKeyword(silhouetteDepthMaterial, "_FLASHLIGHT_DEPTH_MSAA_8", depthSamples == 8);
                silhouetteDepthMaterial.SetVector("_FlashlightDepthSize", new Vector4(depthSource.rt.width, depthSource.rt.height, 0f, 0f));
                cmd.SetGlobalTexture("_FlashlightNativeDepth", depthSource.nameID);
                Blitter.BlitCameraTexture(cmd, source, silhouetteDepth, silhouetteDepthMaterial, 0);
                cmd.SetGlobalTexture("_FlashlightSilhouetteDepth", silhouetteDepth.nameID);
            }
        }

        public override void OnCameraCleanup(CommandBuffer cmd)
        {
            if (flashlight == null) return;
            // Restore the correct fog variant for subsequent cameras and allow a fresh capture next frame.
            RestoreNativeFogKeywords(cmd);
            flashlight.EndFogOverride();
        }

        private void RestoreNativeFogKeywords(CommandBuffer cmd)
        {
            bool fogEnabled = flashlight.SceneFogEnabled;
            CoreUtils.SetKeyword(cmd, "FOG_LINEAR", fogEnabled && flashlight.SceneFogMode == FogMode.Linear);
            CoreUtils.SetKeyword(cmd, "FOG_EXP", fogEnabled && flashlight.SceneFogMode == FogMode.Exponential);
            CoreUtils.SetKeyword(cmd, "FOG_EXP2", fogEnabled && flashlight.SceneFogMode == FogMode.ExponentialSquared);
        }

        public void Dispose()
        {
            temporary?.Release();
            silhouetteDepth?.Release();
            CoreUtils.Destroy(silhouetteDepthMaterial);
        }
    }
}
