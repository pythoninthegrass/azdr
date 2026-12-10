using UnityEngine;
using AzureDreamsReimagined.Rendering;

namespace AzureDreamsReimagined
{
    /// <summary>
    /// Graphics menu "Internal resolution": the grid the 3D scene is pixelated to.
    /// 240p is the original (320x240); 480p keeps the pixel look with a finer grid (much smoother
    /// edges when the camera moves); Native drops the low-res pass and supersamples against the
    /// window. Saved in PlayerPrefs (ad_internal_resolution). Independent of Classic/Reimagined.
    /// </summary>
    public sealed partial class TowerGameController
    {
        private enum InternalResolution { Original240 = 0, High480 = 1, Native = 2 }

        private const string InternalResolutionPref = "ad_internal_resolution";

        private static InternalResolution CurrentInternalResolution
        {
            get
            {
                // 480p is the default in both Classic and Reimagined: it removes the shimmer of the
                // 240p grid while keeping the pixel look.
                int value = PlayerPrefs.GetInt(InternalResolutionPref, (int)InternalResolution.High480);
                return value is >= 0 and <= 2 ? (InternalResolution)value : InternalResolution.High480;
            }
        }

        private void ApplyInternalResolution()
        {
            if (!_gameCamera || !_gameCamera.TryGetComponent(out PsxLowResRender lowRes)) return;
            var mode = CurrentInternalResolution;
            lowRes.nativeResolution = mode == InternalResolution.Native;
            // Square pixels in both pixel modes (the grid width follows the window aspect).
            // 240p keeps exactly 240 lines like the original; 480p snaps to an integer divisor of
            // the window height (540 on 1080p, 480 on 1440p) so all pixels are the same size.
            int height = mode == InternalResolution.High480 ? 480 : 240;
            lowRes.targetHeight = height;
            lowRes.targetWidth = height * 4 / 3; // Built-in pipeline fallback only.
            lowRes.squarePixels = true;
            lowRes.integerScale = mode == InternalResolution.High480;
        }

        private void SetInternalResolution(InternalResolution mode)
        {
            if (mode == CurrentInternalResolution) return;
            PlayerPrefs.SetInt(InternalResolutionPref, (int)mode);
            PlayerPrefs.Save();
            ApplyInternalResolution();
        }

        private static string InternalResolutionLabel(InternalResolution mode) => mode switch
        {
            InternalResolution.Original240 => "240p (original)",
            InternalResolution.High480 => "480p",
            _ => "Native",
        };

        /// <summary>Rows of the graphics form (HudForm): label + three choices, then a description.</summary>
        private void DrawInternalResolutionSetting()
        {
            var current = CurrentInternalResolution;
            if (HudFormRow(SettingsRowHeight, out var row))
            {
                int pick = HudFormChoice(row, "Internal resolution", 200f, false,
                    new[]
                    {
                        InternalResolutionLabel(InternalResolution.Original240),
                        InternalResolutionLabel(InternalResolution.High480),
                        InternalResolutionLabel(InternalResolution.Native),
                    }, (int)current);
                if (pick >= 0 && pick != (int)current) SetInternalResolution((InternalResolution)pick);
            }
            string text = current switch
            {
                InternalResolution.Original240 => "Original PS1 pixels, smoothed with 8x8 supersampling.",
                InternalResolution.High480 => "Finer pixel grid fitted to the screen (all pixels the same size): no shimmer.",
                _ => "Full screen resolution with 2x2 supersampling (no pixel look).",
            };
            // Height follows the wrapped text (narrow 4:3 windows / Portuguese need more lines).
            float height = Mathf.Max(SettingsRowHeight,
                CachedTextHeight(HudFormWrapStyle, text, HudFormWidth - GraphicsIndent) + 6f);
            if (HudFormRow(height, out var description, GraphicsIndent))
                HudFormLabel(description, text, style: HudFormWrapStyle);
        }
    }
}
