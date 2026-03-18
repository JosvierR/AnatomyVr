using UnityEngine;

namespace AnatomyAR.Data
{
    public enum QuizDifficulty
    {
        Easy,
        Medium,
        Hard
    }

    /// <summary>
    /// Defines a single quiz question for an organ.
    /// </summary>
    [System.Serializable]
    public class QuizItemData
    {
        [Header("Question")]
        [TextArea(2, 4)]
        public string questionPrompt;

        [Tooltip("The anatomical part the student must identify")]
        public AnatomyPartData correctPart;

        [Header("Feedback")]
        [Tooltip("Message shown when the student answers correctly")]
        public string correctFeedback = "Correct! Well done.";

        [TextArea(2, 3)]
        [Tooltip("Message shown when the student answers incorrectly")]
        public string incorrectFeedback = "Not quite. Try again!";

        [Header("Meta")]
        public QuizDifficulty difficulty = QuizDifficulty.Medium;

        [Tooltip("Optional additional explanation shown after answering")]
        [TextArea(2, 4)]
        public string explanationAfterAnswer;
    }
}
