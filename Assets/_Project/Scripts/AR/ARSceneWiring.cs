using AnatomyAR.Anatomy;
using AnatomyAR.Core;
using AnatomyAR.Data;
using AnatomyAR.Quiz;
using AnatomyAR.Utilities;
using UnityEngine;

namespace AnatomyAR.AR
{
    /// <summary>
    /// High-level wiring script for the ARLearningScene.
    /// Connects AR spawning, highlighting, rotation, selection, guided lesson, and quiz.
    /// UI panels self-bind to their respective controllers (no circular dependency to UI assembly).
    /// Attach to a scene root object alongside all AR components.
    /// </summary>
    public class ARSceneWiring : MonoBehaviour
    {
        [Header("AR")]
        [SerializeField] private ARSessionManager         arSessionManager;
        [SerializeField] private OrganSpawner             organSpawner;
        [SerializeField] private ARLearningSceneController sceneController;

        [Header("Anatomy Controllers")]
        [SerializeField] private PartHighlighter          partHighlighter;
        [SerializeField] private GuidedLessonController   guidedLesson;
        [SerializeField] private OrganRotationController  rotationController;
        [SerializeField] private PartSelector             partSelector;

        [Header("Quiz")]
        [SerializeField] private QuizController           quizController;

        [Header("Labels")]
        [SerializeField] private ARLabelManager           labelManager;

        private OrganData _organData;

        private void Start()
        {
            _organData = SessionContext.Instance?.SelectedOrgan;

            if (_organData == null)
            {
                Debug.LogError("[ARSceneWiring] No organ selected.");
                return;
            }

            organSpawner.SetOrgan(_organData);
            organSpawner.OnOrganSpawned += OnOrganSpawned;

            // Initialize quiz from organ data
            quizController.Initialize(_organData.quizItems, _organData.quizQuestionCount);
        }

        private void OnOrganSpawned(GameObject organ)
        {
            // Initialize all anatomy controllers with the spawned organ
            partHighlighter.Initialize(organ, _organData.anatomyParts);
            guidedLesson.Initialize(_organData.guidedSteps, partHighlighter);
            rotationController.Initialize(organ);
            partSelector.Initialize(_organData.anatomyParts, organ);

            // Spawn floating labels
            labelManager.SpawnLabels(_organData.anatomyParts, organ);

            // Notify via event so UI panels can self-bind
            // (UI panels use FindObjectOfType or direct Inspector references to get controllers)
            AppStateManager.Instance.TransitionTo(AppState.GuidedLesson);
        }

        private void OnDestroy()
        {
            if (organSpawner != null)
                organSpawner.OnOrganSpawned -= OnOrganSpawned;
        }
    }
}
