using AnatomyAR.Core;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AnatomyAR.UI
{
    /// <summary>
    /// Controls the Home screen UI.
    /// Handles navigation to all main app destinations.
    /// </summary>
    public class HomeScreenUI : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button startLearningButton;
        [SerializeField] private Button exploreOrgansButton;
        [SerializeField] private Button quizModeButton;
        [SerializeField] private Button aboutButton;

        [Header("Text")]
        [SerializeField] private TMP_Text appTitleText;
        [SerializeField] private TMP_Text taglineText;

        [Header("About Panel")]
        [SerializeField] private GameObject aboutPanel;
        [SerializeField] private Button     aboutCloseButton;

        private CanvasGroup _canvasGroup;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        private void Start()
        {
            AppStateManager.Instance?.TransitionTo(AppState.Home);

            startLearningButton.onClick.AddListener(OnStartLearning);
            exploreOrgansButton.onClick.AddListener(OnExploreOrgans);
            quizModeButton.onClick.AddListener(OnQuizMode);
            aboutButton.onClick.AddListener(OnAbout);
            aboutCloseButton?.onClick.AddListener(CloseAbout);

            if (aboutPanel != null) aboutPanel.SetActive(false);

            // Entrance animation
            _canvasGroup.alpha = 0f;
            StartCoroutine(UIAnimator.FadeCanvasGroup(_canvasGroup, 1f, UITheme.FadeDurationSlow));
        }

        private void OnDestroy()
        {
            startLearningButton.onClick.RemoveAllListeners();
            exploreOrgansButton.onClick.RemoveAllListeners();
            quizModeButton.onClick.RemoveAllListeners();
            aboutButton.onClick.RemoveAllListeners();
            aboutCloseButton?.onClick.RemoveAllListeners();
        }

        private void OnStartLearning()
        {
            SceneLoader.Instance?.LoadScene(SceneLoader.SCENE_ORGAN_SELECTION);
        }

        private void OnExploreOrgans()
        {
            // Navigate to organ selection, which then opens in explore mode
            SessionContext.Instance?.ClearSession();
            SceneLoader.Instance?.LoadScene(SceneLoader.SCENE_ORGAN_SELECTION);
        }

        private void OnQuizMode()
        {
            SessionContext.Instance?.ClearSession();
            SceneLoader.Instance?.LoadScene(SceneLoader.SCENE_ORGAN_SELECTION);
        }

        private void OnAbout()
        {
            if (aboutPanel != null) aboutPanel.SetActive(true);
        }

        private void CloseAbout()
        {
            if (aboutPanel != null) aboutPanel.SetActive(false);
        }
    }
}
