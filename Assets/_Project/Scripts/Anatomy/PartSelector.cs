using System.Collections.Generic;
using AnatomyAR.Data;
using UnityEngine;

namespace AnatomyAR.Anatomy
{
    /// <summary>
    /// Handles tap-based part selection in free exploration mode.
    /// Fires an event when the user taps a named anatomical part.
    /// Uses a Collider-keyed dictionary to avoid modifying GameObject names.
    /// </summary>
    public class PartSelector : MonoBehaviour
    {
        public event System.Action<AnatomyPartData> OnPartSelected;
        public event System.Action                  OnNothingSelected;

        [SerializeField] private Camera arCamera;
        [SerializeField] private LayerMask selectableLayer;

        // Maps collider instance ID → AnatomyPartData for O(1) lookup
        private readonly Dictionary<int, AnatomyPartData> _colliderPartMap
            = new Dictionary<int, AnatomyPartData>();

        private bool _isEnabled;

        private void Update()
        {
            if (!_isEnabled) return;

            if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                HandleTouch(Input.GetTouch(0).position);
            }
#if UNITY_EDITOR
            else if (Input.GetMouseButtonDown(0))
            {
                HandleTouch(Input.mousePosition);
            }
#endif
        }

        /// <summary>
        /// Registers the selectable parts and enables selection.
        /// </summary>
        public void Initialize(List<AnatomyPartData> parts, GameObject organRoot)
        {
            _colliderPartMap.Clear();

            foreach (AnatomyPartData part in parts)
            {
                if (string.IsNullOrEmpty(part.highlightTargetName)) continue;

                Transform t = organRoot.transform.Find(part.highlightTargetName);
                if (t == null) continue;

                // Map every child collider to this part — no name mutation required
                Collider[] colliders = t.GetComponentsInChildren<Collider>();
                foreach (Collider c in colliders)
                {
                    _colliderPartMap[c.GetInstanceID()] = part;
                }
            }

            _isEnabled = true;
        }

        public void SetEnabled(bool enabled) => _isEnabled = enabled;

        private void HandleTouch(Vector2 screenPosition)
        {
            if (arCamera == null) return;

            Ray ray = arCamera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, selectableLayer))
            {
                int colliderId = hit.collider.GetInstanceID();
                if (_colliderPartMap.TryGetValue(colliderId, out AnatomyPartData part))
                {
                    OnPartSelected?.Invoke(part);
                    return;
                }
            }

            OnNothingSelected?.Invoke();
        }
    }
}
