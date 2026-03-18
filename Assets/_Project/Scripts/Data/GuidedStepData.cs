using UnityEngine;

namespace AnatomyAR.Data
{
    public enum HighlightStyle
    {
        Standard,
        Pulse,
        Glow,
        Outline
    }

    /// <summary>
    /// Defines a single step in a guided anatomy lesson.
    /// </summary>
    [System.Serializable]
    public class GuidedStepData
    {
        [Tooltip("Reference to the anatomical part featured in this step")]
        public AnatomyPartData targetPart;

        [Header("Content")]
        public string stepTitle;

        [TextArea(3, 6)]
        public string explanation;

        [Tooltip("Short hint shown as a camera or attention cue (e.g. 'Look at the upper left')")]
        public string attentionHint;

        [Header("Visual")]
        public HighlightStyle highlightStyle = HighlightStyle.Pulse;

        [Tooltip("Whether to dim all other parts during this step")]
        public bool dimOtherParts = true;
    }
}
