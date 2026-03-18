using AnatomyAR.Anatomy;
using AnatomyAR.Core;
using AnatomyAR.Data;
using AnatomyAR.Quiz;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace AnatomyAR.UI
{
    /// <summary>
    /// Controls the quiz UI panel.
    /// Presents questions, collects tap-based answers, and shows feedback.
    /// Controllers are assigned in the Inspector for clean scene-level wiring.
    /// </summary>
    public class QuizPanelUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [SerializeField] private CanvasGroup panelGroup;

        [Header("Controllers (set in Inspector)")]
        [SerializeField] private QuizController  quizController;
        [SerializeField] private PartSelector    partSelector;
        [SerializeField] private PartHighlighter highlighter;

        [Header("Question Area")]
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private Image    progressFill;
        [SerializeField] private TMP_Text instructionHint;

        [Header("Feedback")]
        [SerializeField] private GameObject feedbackPanel;
        [SerializeField] private TMP_Text   feedbackText;
        [SerializeField] private Image      feedbackBackground;
        [SerializeField] private Button     nextQuestionButton;

        [Header("Score Display")]
        [SerializeField] private TMP_Text liveScoreText;

        private void OnEnable()
        {
            AppStateManager.Instance.OnStateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            if (AppStateManager.Instance != null)
                AppStateManager.Instance.OnStateChanged -= OnStateChanged;
        }

        private void Start()
        {
            nextQuestionButton?.onClick.AddListener(OnNextQuestion);
            if (feedbackPanel != null) feedbackPanel.SetActive(false);
            SetVisible(false);

            BindComponents(quizController, partSelector, highlighter);
        }

        private void OnDestroy()
        {
            nextQuestionButton?.onClick.RemoveAllListeners();
            UnbindComponents();
        }

        /// <summary>
        /// Binds the panel to scene controllers. Can be called from code if Inspector is not used.
        /// </summary>
        public void BindComponents(QuizController quiz, PartSelector selector, PartHighlighter partHighlighter)
        {
            UnbindComponents();

            quizController = quiz;
            partSelector   = selector;
            highlighter    = partHighlighter;

            if (quizController != null)
            {
                quizController.OnQuestionPresented += HandleQuestionPresented;
                quizController.OnAnswerEvaluated   += HandleAnswerEvaluated;
                quizController.OnQuizComplete      += HandleQuizComplete;
            }

            if (partSelector != null)
                partSelector.OnPartSelected += HandlePartTapped;
        }

        private void UnbindComponents()
        {
            if (quizController != null)
            {
                quizController.OnQuestionPresented -= HandleQuestionPresented;
                quizController.OnAnswerEvaluated   -= HandleAnswerEvaluated;
                quizController.OnQuizComplete      -= HandleQuizComplete;
            }

            if (partSelector != null)
                partSelector.OnPartSelected -= HandlePartTapped;
        }

        private void HandleQuestionPresented(QuizItemData question, int index, int total)
        {
            if (questionText != null)  questionText.text  = question.questionPrompt;
            if (progressText != null)  progressText.text  = $"{index + 1} / {total}";
            if (progressFill != null)  progressFill.fillAmount = total > 0 ? (index + 1f) / total : 0f;
            if (liveScoreText != null) liveScoreText.text = $"Score: {quizController.Score}";

            if (feedbackPanel != null) feedbackPanel.SetActive(false);
            highlighter?.ClearHighlights();
            partSelector?.SetEnabled(true);
        }

        private void HandlePartTapped(AnatomyPartData tappedPart)
        {
            if (quizController == null || !quizController.IsActive) return;
            quizController.SubmitAnswer(tappedPart);
        }

        private void HandleAnswerEvaluated(QuizAnswerEventArgs args)
        {
            partSelector?.SetEnabled(false);

            bool isCorrect = args.Result == QuizAnswerResult.Correct;

            if (args.Question.correctPart != null && highlighter != null)
            {
                highlighter.HighlightPart(
                    args.Question.correctPart,
                    HighlightStyle.Pulse,
                    dimOthers: false);
            }

            ShowFeedback(
                isCorrect ? args.Question.correctFeedback : args.Question.incorrectFeedback,
                isCorrect);
        }

        private void HandleQuizComplete(int score, int total)
        {
            SetVisible(false);
            AppStateManager.Instance.TransitionTo(AppState.Results);
            SceneLoader.Instance.LoadScene(SceneLoader.SCENE_RESULTS);
        }

        private void ShowFeedback(string message, bool isCorrect)
        {
            if (feedbackPanel == null) return;

            feedbackPanel.SetActive(true);
            if (feedbackText != null) feedbackText.text = message;

            if (feedbackBackground != null)
                feedbackBackground.color = isCorrect ? UITheme.Success : UITheme.Error;

            StartCoroutine(UIAnimator.PunchScale(feedbackPanel.transform, 1.06f, 0.2f));
        }

        private void OnNextQuestion()
        {
            quizController?.AdvanceToNextQuestion();
        }

        private void OnStateChanged(AppState previous, AppState next)
        {
            bool isQuiz = next == AppState.Quiz;
            SetVisible(isQuiz);
            partSelector?.SetEnabled(isQuiz);

            if (isQuiz && quizController != null && !quizController.IsActive)
            {
                quizController.StartQuiz();
            }
        }

        private void SetVisible(bool visible)
        {
            if (panelGroup == null) return;
            StartCoroutine(
                UIAnimator.FadeCanvasGroup(panelGroup, visible ? 1f : 0f, UITheme.FadeDurationNormal));
        }
    }
}
