using System.Collections.Generic;
using AnatomyAR.Data;
using UnityEngine;

namespace AnatomyAR.Utilities
{
    /// <summary>
    /// Manages a pool of floating AR labels for an organ's anatomy parts.
    /// Labels are shown/hidden based on the active interaction mode.
    /// </summary>
    public class ARLabelManager : MonoBehaviour
    {
        [SerializeField] private ARFloatingLabel labelPrefab;

        private readonly List<ARFloatingLabel> _labels = new List<ARFloatingLabel>();

        /// <summary>
        /// Spawns labels for all parts that have a valid anchor.
        /// Call after the organ is spawned.
        /// </summary>
        public void SpawnLabels(List<AnatomyPartData> parts, GameObject organRoot)
        {
            ClearLabels();

            foreach (AnatomyPartData part in parts)
            {
                if (string.IsNullOrEmpty(part.highlightTargetName)) continue;

                Transform partTransform = organRoot.transform.Find(part.highlightTargetName);
                if (partTransform == null) continue;

                ARFloatingLabel label = Instantiate(labelPrefab, transform);
                label.Setup(part.displayName, partTransform, part.labelAnchorOffset);
                label.SetVisible(false);
                _labels.Add(label);
            }
        }

        /// <summary>
        /// Shows or hides all labels.
        /// </summary>
        public void SetLabelsVisible(bool visible)
        {
            foreach (ARFloatingLabel label in _labels)
                label.SetVisible(visible);
        }

        public void ClearLabels()
        {
            foreach (ARFloatingLabel label in _labels)
            {
                if (label != null) Destroy(label.gameObject);
            }

            _labels.Clear();
        }
    }
}
