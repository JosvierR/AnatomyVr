using AnatomyAR.Core;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AnatomyAR.UI
{
    /// <summary>
    /// Controls the session results screen shown after completing a lesson or quiz.
    /// Reads data from SessionContext and presents it cleanly.
    /// </summary>
    public class ResultsPanelUI : MonoBehaviour
    {
        [Header("Organ Info")]
        [SerializeField] private TMP_Text organNameText;
        [SerializeField] private Image    organThumbnail;

        [Header("Lesson Stats")]
        [SerializeField] private TMP_Text stepsCompletedText;

        [Header("Quiz Stats")]
        [SerializeField] private TMP_Text quizScoreText;
        [SerializeField] private TMP_Text quizRatingText;
        [SerializeField] private Image    quizRatingBar;
        [SerializeField] private GameObject quizStatsSection;

        [Header("Encouragement")]
        [SerializeField] private TMP_Text encouragementText;

        [Header("Action Buttons")]
        [SerializeField] private Button retryButton;
        [SerializeField] private Button exploreButton;
        [SerializeField] private Button homeButton;

        private CanvasGroup _canvasGroup;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        private void Start()
        {
            retryButton?.onClick.AddListener(OnRetry);
            exploreButton?.onClick.AddListener(OnExplore);
            homeButton?.onClick.AddListener(OnHome);

            PopulateResults();

            _canvasGroup.alpha = 0f;
            StartCoroutine(UIAnimator.FadeCanvasGroup(_canvasGroup, 1f, UITheme.FadeDurationSlow));
        }

        private void OnDestroy()
        {
            retryButton?.onClick.RemoveAllListeners();
            exploreButton?.onClick.RemoveAllListeners();
            homeButton?.onClick.RemoveAllListeners();
        }

        private void PopulateResults()
        {
            var session = SessionContext.Instance;
            if (session == null) return;

            // Organ info
            if (session.SelectedOrgan != null)
            {
                if (organNameText != null)
                    organNameText.text = session.SelectedOrgan.displayName;

                if (organThumbnail != null && session.SelectedOrgan.thumbnail != null)
                    organThumbnail.sprite = session.SelectedOrgan.thumbnail;
            }

            // Guided steps
            if (stepsCompletedText != null)
                stepsCompletedText.text = $"{session.LastGuidedStepsCompleted} steps completed";

            // Quiz results
            bool hasQuizResult = session.LastQuizTotal > 0;
            if (quizStatsSection != null)
                quizStatsSection.SetActive(hasQuizResult);

            if (hasQuizResult)
            {
                int    score   = session.LastQuizScore;
                int    total   = session.LastQuizTotal;
                float  ratio   = total > 0 ? (float)score / total : 0f;

                if (quizScoreText != null)
                    quizScoreText.text = $"{score} / {total}";

                if (quizRatingBar != null)
                    quizRatingBar.fillAmount = ratio;

                string rating = ratio >= 0.8f ? "Excellent!" : ratio >= 0.6f ? "Good work!" : "Keep practicing!";
                if (quizRatingText != null)
                    quizRatingText.text = rating;

                if (encouragementText != null)
                    encouragementText.text = GetEncouragement(ratio);
            }
            else
            {
                if (encouragementText != null)
                    encouragementText.text = "Great work studying!";
            }
        }

        private static string GetEncouragement(float ratio)
        {
            return ratio >= 0.9f ? "Outstanding! You're a heart expert!"
                 : ratio >= 0.7f ? "Well done! A bit more practice and you'll master it."
                 : ratio >= 0.5f ? "Good effort — review the guided lesson and try again."
                 : "Don't give up! Every expert was once a beginner.";
        }

        private void OnRetry()
        {
            AppStateManager.Instance.TransitionTo(AppState.ARScanning);
            SceneLoader.Instance.LoadScene(SceneLoader.SCENE_AR_LEARNING);
        }

        private void OnExplore()
        {
            AppStateManager.Instance.TransitionTo(AppState.FreeExplore);
            SceneLoader.Instance.LoadScene(SceneLoader.SCENE_AR_LEARNING);
        }

        private void OnHome()
        {
            SessionContext.Instance?.ClearSession();
            AppStateManager.Instance.TransitionTo(AppState.Home);
            SceneLoader.Instance.LoadScene(SceneLoader.SCENE_HOME);
        }
    }
}
