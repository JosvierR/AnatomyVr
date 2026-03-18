using System.Collections.Generic;
using UnityEngine;

namespace AnatomyAR.Data
{
    /// <summary>
    /// ScriptableObject that defines a complete organ with all its content,
    /// AR references, guided steps, and quiz questions.
    /// </summary>
    [CreateAssetMenu(fileName = "NewOrganData", menuName = "AnatomyAR/Organ Data")]
    public class OrganData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Unique identifier (e.g. 'heart')")]
        public string organId;

        [Tooltip("Display name shown in the UI (e.g. 'The Heart')")]
        public string displayName;

        [TextArea(3, 5)]
        public string organDescription;

        [Tooltip("Thumbnail sprite shown in organ selection screen")]
        public Sprite thumbnail;

        [Header("AR Configuration")]
        [Tooltip("Prefab of the 3D organ model spawned in AR")]
        public GameObject organPrefab;

        [Tooltip("AR tracked image / marker name that triggers this organ")]
        public string markerImageName;

        [Tooltip("Scale applied to the spawned organ model")]
        public float defaultScale = 0.15f;

        [Tooltip("Positional offset relative to the marker anchor")]
        public Vector3 spawnPositionOffset = Vector3.zero;

        [Tooltip("Rotation offset applied when spawning")]
        public Vector3 spawnRotationOffset = Vector3.zero;

        [Header("Anatomy Parts")]
        [Tooltip("All named parts of this organ")]
        public List<AnatomyPartData> anatomyParts = new List<AnatomyPartData>();

        [Header("Guided Lesson")]
        [Tooltip("Ordered sequence of guided lesson steps")]
        public List<GuidedStepData> guidedSteps = new List<GuidedStepData>();

        [Header("Quiz")]
        [Tooltip("Pool of quiz questions for this organ")]
        public List<QuizItemData> quizItems = new List<QuizItemData>();

        [Tooltip("How many questions to draw per quiz session")]
        public int quizQuestionCount = 5;
    }
}
