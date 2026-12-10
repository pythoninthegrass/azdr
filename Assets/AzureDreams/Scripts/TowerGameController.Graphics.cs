using UnityEngine;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        [SerializeField] private PostProcessingController _postProcessPrefab;
        private PostProcessingController _cameraEffects;
        private Vector2 _graphicsScroll;

        private void InstallCameraEffects()
        {
            if (!_gameCamera) return;
            if (_gameCamera.TryGetComponent(out _cameraEffects)) return;
            if (!_postProcessPrefab) return;
            _cameraEffects = _gameCamera.gameObject.AddComponent<PostProcessingController>();
            _cameraEffects.ApplyPrefabPreset(_postProcessPrefab);
        }

        private const float GraphicsIndent = 28f;

        private void DrawGraphicsSettings(Rect viewport)
        {
            BeginHudForm(viewport, _graphicsScroll.y, _graphicsContentHeight);
            // Independent of the post-processing effects below (works without them).
            DrawInternalResolutionSetting();
            DrawTileReliefSetting();
            var effects = _cameraEffects;
            if (!effects)
            {
                if (HudFormRow(SettingsRowHeight, out var missing))
                    HudFormLabel(missing, "Graphics effects are unavailable.");
                _graphicsScroll.y = EndHudForm(out _graphicsContentHeight);
                return;
            }
            if (!effects.EffectSupported && HudFormRow(SettingsRowHeight, out var unsupported))
                HudFormLabel(unsupported, "The post-processing shader is unavailable.");

            effects.enablePostProcessing = GraphicsToggle("Post-processing", effects.enablePostProcessing);
            bool previouslyEnabled = GUI.enabled;
            GUI.enabled = previouslyEnabled && effects.RetroSupported;
            if (HudFormRow(SettingsRowHeight, out var preset) && HudFormButton(preset, "Pixel Art Preset"))
                effects.ApplyPixelArtPreset();
            GUI.enabled = GUI.enabled && effects.enablePostProcessing;
            effects.lowResolution = GraphicsToggle("Low resolution (point filter)", effects.lowResolution);
            if (effects.lowResolution)
                effects.pixelHeight = Mathf.RoundToInt(GraphicsSlider("Pixel height", effects.pixelHeight, 120, 480, true));
            effects.colorQuantization = GraphicsToggle("PS1 color quantization", effects.colorQuantization);
            if (effects.colorQuantization)
            {
                effects.colorBits = Mathf.RoundToInt(GraphicsSlider("Bits per channel", effects.colorBits, 3, 8, true));
                effects.ditherStrength = GraphicsSlider("Dithering", effects.ditherStrength, 0, 1);
            }
            effects.crtScanlines = GraphicsToggle("CRT scanlines", effects.crtScanlines);
            if (effects.crtScanlines)
                effects.scanlineStrength = GraphicsSlider("Intensity", effects.scanlineStrength, 0, 0.6f);
            // These two don't need enablePostProcessing: they're vertex/fragment effects baked
            // into the scene's own PsxVertexLit/PsxIndexed materials, not a screen-space pass.
            GUI.enabled = previouslyEnabled && effects.RetroSupported;
            effects.psxVertexSnap = GraphicsToggle("PS1 vertex snapping", effects.psxVertexSnap);
            if (effects.psxVertexSnap)
                effects.vertexSnapResolution = Mathf.RoundToInt(GraphicsSlider(
                    "Snap resolution", effects.vertexSnapResolution, 60, 480, true));
            effects.psxAffineWarp = GraphicsToggle("PS1 affine texture warp", effects.psxAffineWarp);
            if (effects.psxAffineWarp)
                effects.affineWarpStrength = GraphicsSlider("Warp strength", effects.affineWarpStrength, 0, 1);

            GUI.enabled = previouslyEnabled && effects.enablePostProcessing;
            // FXAA only runs without supersampling (Native internal resolution): the 240p/480p modes
            // already average 4x4-8x8 samples per pixel. SMAA was an alias of FXAA and MSAA was forced
            // off by the URP pass, so both toggles were removed (the fields stay for saved presets).
            bool supersampled = _gameCamera && _gameCamera.TryGetComponent<Rendering.PsxLowResRender>(out var lowRes) &&
                lowRes.isActiveAndEnabled && !lowRes.nativeResolution;
            bool fxaaEnabled = GUI.enabled;
            GUI.enabled = fxaaEnabled && !supersampled;
            effects.fxaa = GraphicsToggle(supersampled ? "FXAA (Native resolution only)" : "FXAA", effects.fxaa);
            GUI.enabled = fxaaEnabled;
            effects.smaa = false;
            effects.bloom = GraphicsToggle("Bloom", effects.bloom);
            if (effects.bloom)
            {
                effects.bloomIntensity = GraphicsSlider("Intensity", effects.bloomIntensity, 0, 10);
                effects.bloomThreshold = GraphicsSlider("Threshold", effects.bloomThreshold, 0, 1);
            }
            effects.colorGrading = GraphicsToggle("Color grading", effects.colorGrading);
            if (effects.colorGrading)
            {
                effects.temperature = GraphicsSlider("Temperature", effects.temperature, -100, 100);
                effects.tint = GraphicsSlider("Tint", effects.tint, -100, 100);
                effects.saturation = GraphicsSlider("Saturation", effects.saturation, 0, 2);
                effects.contrast = GraphicsSlider("Contrast", effects.contrast, 0, 2);
            }
            effects.vignette = GraphicsEffect("Vignette", effects.vignette, ref effects.vignetteIntensity);
            effects.ambientOcclusion = GraphicsEffect("Ambient occlusion",
                effects.ambientOcclusion, ref effects.aoIntensity);
            effects.depthOfField = GraphicsToggle("Depth of field", effects.depthOfField);
            if (effects.depthOfField)
                effects.focalDistance = GraphicsSlider("Focal distance", effects.focalDistance, 0.1f, 100);
            effects.chromaticAberration = GraphicsEffect("Chromatic aberration",
                effects.chromaticAberration, ref effects.chromaticIntensity);
            effects.filmGrain = GraphicsEffect("Film grain", effects.filmGrain, ref effects.grainIntensity);
            GUI.enabled = previouslyEnabled;
            effects.msaa = false;
            if (HudFormRow(SettingsRowHeight, out var reset) && HudFormButton(reset, "Reset to preset"))
                effects.ApplyPrefabPreset(_postProcessPrefab);
            _graphicsScroll.y = EndHudForm(out _graphicsContentHeight);
            effects.ApplyPsxVertexGlobals();
        }

        private bool GraphicsToggle(string label, bool value) =>
            HudFormRow(SettingsRowHeight, out var row) ? HudFormToggle(row, label, value) : value;

        private bool GraphicsEffect(string label, bool enabled, ref float intensity)
        {
            enabled = GraphicsToggle(label, enabled);
            if (enabled) intensity = GraphicsSlider("Intensity", intensity, 0, 1);
            return enabled;
        }

        /// <summary>Indented slider row (it belongs to the toggle above it).</summary>
        private float GraphicsSlider(string label, float value, float min, float max, bool integer = false)
        {
            if (!HudFormRow(SettingsRowHeight, out var row, GraphicsIndent)) return value;
            return HudFormSlider(row, label, value, min, max,
                integer ? Mathf.RoundToInt(value).ToString() : value.ToString("0.00"), 170f);
        }
    }
}
