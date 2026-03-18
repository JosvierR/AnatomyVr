using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AnatomyAR.UI
{
    /// <summary>
    /// Central color/typography theme constants.
    /// Reference this from all UI controllers to ensure visual consistency.
    /// </summary>
    public static class UITheme
    {
        // ── Palette ──────────────────────────────────────────────────────────
        public static readonly Color Background       = new Color(0.07f, 0.08f, 0.12f, 1.00f);
        public static readonly Color SurfaceCard      = new Color(0.11f, 0.13f, 0.18f, 0.92f);
        public static readonly Color Accent           = new Color(0.18f, 0.82f, 0.95f, 1.00f);  // cyan
        public static readonly Color AccentSecondary  = new Color(0.40f, 0.50f, 1.00f, 1.00f);  // electric blue
        public static readonly Color TextPrimary      = new Color(0.95f, 0.97f, 1.00f, 1.00f);
        public static readonly Color TextSecondary    = new Color(0.60f, 0.65f, 0.75f, 1.00f);
        public static readonly Color TextMuted        = new Color(0.38f, 0.42f, 0.50f, 1.00f);
        public static readonly Color Success          = new Color(0.22f, 0.83f, 0.58f, 1.00f);  // green
        public static readonly Color Error            = new Color(0.95f, 0.33f, 0.38f, 1.00f);  // red
        public static readonly Color Warning          = new Color(0.98f, 0.73f, 0.26f, 1.00f);  // amber
        public static readonly Color DividerLine      = new Color(1.00f, 1.00f, 1.00f, 0.08f);
        public static readonly Color OverlayDark      = new Color(0.00f, 0.00f, 0.00f, 0.55f);

        // ── Glassmorphism card ───────────────────────────────────────────────
        public static readonly Color GlassBackground  = new Color(0.12f, 0.15f, 0.22f, 0.80f);
        public static readonly Color GlassBorder      = new Color(1.00f, 1.00f, 1.00f, 0.12f);

        // ── Timing ───────────────────────────────────────────────────────────
        public const float FadeDurationFast   = 0.15f;
        public const float FadeDurationNormal = 0.25f;
        public const float FadeDurationSlow   = 0.45f;
        public const float SlideDistance      = 40f;

        // ── Helpers ──────────────────────────────────────────────────────────

        /// <summary>
        /// Applies the standard card appearance to a UI Image.
        /// </summary>
        public static void ApplyCardStyle(Image image)
        {
            if (image == null) return;
            image.color = GlassBackground;
        }

        /// <summary>
        /// Configures a TextMeshProUGUI to the primary body style.
        /// </summary>
        public static void ApplyBodyText(TMP_Text text)
        {
            if (text == null) return;
            text.color    = TextPrimary;
            text.fontSize = 16f;
        }

        /// <summary>
        /// Configures a TextMeshProUGUI to the secondary / description style.
        /// </summary>
        public static void ApplyDescriptionText(TMP_Text text)
        {
            if (text == null) return;
            text.color    = TextSecondary;
            text.fontSize = 14f;
        }
    }
}
