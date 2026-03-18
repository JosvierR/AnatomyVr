using UnityEngine;

namespace AnatomyAR.Utilities
{
    /// <summary>
    /// Floating world-space label for anatomy parts in AR.
    /// Faces the camera and updates its position from a world anchor.
    /// </summary>
    public class ARFloatingLabel : MonoBehaviour
    {
        [SerializeField] private TMPro.TMP_Text labelText;
        [SerializeField] private LineRenderer   connectorLine;
        [SerializeField] private float          floatAmplitude = 0.005f;
        [SerializeField] private float          floatSpeed     = 1.2f;

        private Transform _anchorTransform;
        private Vector3   _anchorLocalOffset;
        private Camera    _camera;
        private float     _floatSeed;

        private void Awake()
        {
            _camera    = Camera.main;
            _floatSeed = Random.Range(0f, Mathf.PI * 2f);
        }

        /// <summary>
        /// Sets the label text and the world-space anchor this label floats above.
        /// </summary>
        public void Setup(string text, Transform anchor, Vector3 localOffset)
        {
            if (labelText != null) labelText.text = text;
            _anchorTransform   = anchor;
            _anchorLocalOffset = localOffset;
        }

        private void LateUpdate()
        {
            if (_anchorTransform == null) return;

            // Face the camera
            if (_camera != null)
                transform.forward = _camera.transform.forward;

            // Float animation
            float floatOffset = Mathf.Sin(Time.time * floatSpeed + _floatSeed) * floatAmplitude;
            Vector3 anchorWorldPos = _anchorTransform.TransformPoint(_anchorLocalOffset);
            transform.position = anchorWorldPos + Vector3.up * floatOffset;

            // Update connector line
            if (connectorLine != null)
            {
                connectorLine.SetPosition(0, anchorWorldPos);
                connectorLine.SetPosition(1, transform.position);
            }
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);
    }
}
