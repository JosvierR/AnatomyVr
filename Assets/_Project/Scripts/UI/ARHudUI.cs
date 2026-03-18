using AnatomyAR.Core;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AnatomyAR.UI
{
    /// <summary>
    /// Controls the AR heads-up display overlay.
    /// Shows tracking status hints and top mode bar.
    /// Communicates with the AR scene via ARSceneEvents (no circular dependency).
    /// </summary>
    public class ARHudUI : MonoBehaviour
    {
        [Header("Tracking Hint")]
        [SerializeField] private GameObject scanHintPanel;
        [SerializeField] private TMP_Text   scanHintText;
        [SerializeField] private Image      scanRingImage;

        [Header("Mode Bar")]
        [SerializeField] private TMP_Text   currentModeLabel;
        [SerializeField] private TMP_Text   organNameLabel;

        [Header("Top Buttons")]
        [SerializeField] private Button exitButton;
        [SerializeField] private Button settingsButton;

        [Header("Mode Switch Buttons")]
        [SerializeField] private Button guidedButton;
        [SerializeField] private Button exploreButton;
        [SerializeField] private Button quizButton;

        private void Start()
        {
            exitButton?.onClick.AddListener(OnExit);
            guidedButton?.onClick.AddListener(OnGuided);
            exploreButton?.onClick.AddListener(OnExplore);
            quizButton?.onClick.AddListener(OnQuiz);

            ARSceneEvents.OnMarkerFound += HandleMarkerFound;
            ARSceneEvents.OnMarkerLost  += HandleMarkerLost;

            AppStateManager.Instance.OnStateChanged += OnStateChanged;

            // Start in scan hint mode
            ShowScanHint(true);

            // Set organ name
            if (organNameLabel != null && SessionContext.Instance?.SelectedOrgan != null)
                organNameLabel.text = SessionContext.Instance.SelectedOrgan.displayName;
        }

        private void OnDestroy()
        {
            exitButton?.onClick.RemoveAllListeners();
            guidedButton?.onClick.RemoveAllListeners();
            exploreButton?.onClick.RemoveAllListeners();
            quizButton?.onClick.RemoveAllListeners();

            ARSceneEvents.OnMarkerFound -= HandleMarkerFound;
            ARSceneEvents.OnMarkerLost  -= HandleMarkerLost;

            if (AppStateManager.Instance != null)
                AppStateManager.Instance.OnStateChanged -= OnStateChanged;
        }

        private void HandleMarkerFound() => ShowScanHint(false);
        private void HandleMarkerLost()  => ShowScanHint(true);

        private void ShowScanHint(bool show)
        {
            if (scanHintPanel != null) scanHintPanel.SetActive(show);
        }

        private void OnStateChanged(AppState previous, AppState next)
        {
            if (currentModeLabel == null) return;

            currentModeLabel.text = next switch
            {
                AppState.ARScanning   => "Scanning",
                AppState.GuidedLesson => "Guided",
                AppState.FreeExplore  => "Explore",
                AppState.Quiz         => "Quiz",
                _                    => string.Empty
            };
        }

        private void OnExit()    => ARSceneEvents.RaiseExitToHome();
        private void OnGuided()  => AppStateManager.Instance?.TransitionTo(AppState.GuidedLesson);
        private void OnExplore() => ARSceneEvents.RaiseEnterExplore();
        private void OnQuiz()    => ARSceneEvents.RaiseEnterQuiz();
    }
}

