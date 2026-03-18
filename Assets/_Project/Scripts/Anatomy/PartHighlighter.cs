using System.Collections.Generic;
using AnatomyAR.Data;
using UnityEngine;

namespace AnatomyAR.Anatomy
{
    /// <summary>
    /// Manages visual highlighting of anatomical parts on the organ model.
    /// Supports glow, pulse, outline, and dimming of non-target parts.
    /// </summary>
    public class PartHighlighter : MonoBehaviour
    {
        [Header("Highlight Settings")]
        [SerializeField] private Color defaultColor      = Color.white;
        [SerializeField] private Color dimmedColor       = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        [SerializeField] private float pulsePeriod       = 1.2f;
        [SerializeField] private float pulseMinIntensity = 0.6f;
        [SerializeField] private float pulseMaxIntensity = 1.2f;

        private GameObject           _organRoot;
        private AnatomyPartData      _activePart;
        private HighlightStyle       _activeStyle;
        private Dictionary<string, Renderer[]> _partRenderers = new Dictionary<string, Renderer[]>();
        private bool _isDimming;

        /// <summary>
        /// Must be called once the organ is spawned with the organ's root GameObject.
        /// </summary>
        public void Initialize(GameObject organRoot, List<AnatomyPartData> parts)
        {
            _organRoot = organRoot;
            _partRenderers.Clear();

            foreach (AnatomyPartData part in parts)
            {
                if (string.IsNullOrEmpty(part.highlightTargetName)) continue;

                Transform partTransform = organRoot.transform.Find(part.highlightTargetName);
                if (partTransform == null)
                {
                    Debug.LogWarning($"[PartHighlighter] Cannot find part '{part.highlightTargetName}' on organ.");
                    continue;
                }

                _partRenderers[part.highlightTargetName] =
                    partTransform.GetComponentsInChildren<Renderer>();
            }
        }

        private void Update()
        {
            if (_activePart == null) return;
            if (_activeStyle == HighlightStyle.Pulse)
            {
                ApplyPulse();
            }
        }

        /// <summary>
        /// Highlights a specific part and optionally dims all others.
        /// </summary>
        public void HighlightPart(AnatomyPartData part, HighlightStyle style, bool dimOthers)
        {
            ClearHighlights();
            _activePart  = part;
            _activeStyle = style;
            _isDimming   = dimOthers;

            if (dimOthers) DimAllExcept(part.highlightTargetName);

            if (!_partRenderers.TryGetValue(part.highlightTargetName, out Renderer[] renderers))
                return;

            Color highlight = part.highlightColor;
            foreach (Renderer r in renderers)
            {
                foreach (Material m in r.materials)
                {
                    m.color = highlight;
                    EnableEmission(m, highlight);
                }
            }
        }

        /// <summary>
        /// Resets all parts to their default appearance.
        /// </summary>
        public void ClearHighlights()
        {
            _activePart = null;

            foreach (var kvp in _partRenderers)
            {
                foreach (Renderer r in kvp.Value)
                {
                    foreach (Material m in r.materials)
                    {
                        m.color = defaultColor;
                        DisableEmission(m);
                    }
                }
            }
        }

        private void DimAllExcept(string excludeName)
        {
            foreach (var kvp in _partRenderers)
            {
                if (kvp.Key == excludeName) continue;

                foreach (Renderer r in kvp.Value)
                {
                    foreach (Material m in r.materials)
                    {
                        m.color = dimmedColor;
                        DisableEmission(m);
                    }
                }
            }
        }

        private void ApplyPulse()
        {
            if (_activePart == null) return;
            if (!_partRenderers.TryGetValue(_activePart.highlightTargetName, out Renderer[] renderers))
                return;

            float t = Mathf.PingPong(Time.time / pulsePeriod, 1f);
            float intensity = Mathf.Lerp(pulseMinIntensity, pulseMaxIntensity, t);
            Color pulsed = _activePart.highlightColor * intensity;

            foreach (Renderer r in renderers)
            {
                foreach (Material m in r.materials)
                {
                    if (m.HasProperty("_EmissionColor"))
                        m.SetColor("_EmissionColor", pulsed);
                }
            }
        }

        private void EnableEmission(Material m, Color color)
        {
            if (!m.HasProperty("_EmissionColor")) return;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * 0.4f);
        }

        private void DisableEmission(Material m)
        {
            if (!m.HasProperty("_EmissionColor")) return;
            m.DisableKeyword("_EMISSION");
        }
    }
}
