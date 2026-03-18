using UnityEngine;

namespace AnatomyAR.Data
{
    /// <summary>
    /// ScriptableObject that defines a single anatomical part of an organ.
    /// </summary>
    [CreateAssetMenu(fileName = "NewAnatomyPart", menuName = "AnatomyAR/Anatomy Part")]
    public class AnatomyPartData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Unique identifier for this part (e.g. 'left_ventricle')")]
        public string partId;

        [Tooltip("Human-readable display name")]
        public string displayName;

        [Header("Content")]
        [TextArea(2, 4)]
        public string shortDescription;

        [TextArea(4, 8)]
        public string longDescription;

        [Header("References")]
        [Tooltip("Name of the child GameObject on the organ prefab to highlight")]
        public string highlightTargetName;

        [Tooltip("Optional local offset for the floating label anchor")]
        public Vector3 labelAnchorOffset = Vector3.zero;

        [Header("Audio (Future)")]
        [Tooltip("Optional audio clip for narration of this part")]
        public AudioClip narrationClip;

        [Header("Visual")]
        [Tooltip("Color used to highlight this part")]
        public Color highlightColor = new Color(0.2f, 0.8f, 1f, 1f);
    }
}
