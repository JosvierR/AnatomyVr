using AnatomyAR.Anatomy;
using AnatomyAR.Core;
using AnatomyAR.Data;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AnatomyAR.UI
{
    /// <summary>
    /// Controls the guided lesson bottom panel.
    /// Subscribes to GuidedLessonController events and updates UI accordingly.
    /// Binds to its controller via Inspector reference for clean dependency injection.
    /// </summary>
    public class GuidedPanelUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [SerializeField] private CanvasGroup panelGroup;

        [Header("Controller (set in Inspector)")]
        [SerializeField] private GuidedLessonController lessonController;

        [Header("Content")]
        [SerializeField] private TMP_Text stepTitleText;
        [SerializeField] private TMP_Text explanationText;
        [SerializeField] private TMP_Text attentionHintText;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text nextButtonLabel;

        [Header("Buttons")]
        [SerializeField] private Button nextButton;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button switchToExploreButton;

        [Header("Progress Bar")]
        [SerializeField] private Image progressFill;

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
            nextButton?.onClick.AddListener(OnNext);
            previousButton?.onClick.AddListener(OnPrevious);
            replayButton?.onClick.AddListener(OnReplay);
            switchToExploreButton?.onClick.AddListener(OnSwitchToExplore);

            if (lessonController != null)
                BindLesson(lessonController);

            SetVisible(false);
        }

        private void OnDestroy()
        {
            nextButton?.onClick.RemoveAllListeners();
            previousButton?.onClick.RemoveAllListeners();
            replayButton?.onClick.RemoveAllListeners();
            switchToExploreButton?.onClick.RemoveAllListeners();

            UnbindLesson();
        }

        /// <summary>
        /// Binds to a GuidedLessonController. Can also be called externally if needed.
        /// </summary>
        public void BindLesson(GuidedLessonController controller)
        {
            UnbindLesson();
            lessonController = controller;
            lessonController.OnStepChanged   += HandleStepChanged;
            lessonController.OnLessonComplete += HandleLessonComplete;
        }

        private void UnbindLesson()
        {
            if (lessonController == null) return;
            lessonController.OnStepChanged   -= HandleStepChanged;
            lessonController.OnLessonComplete -= HandleLessonComplete;
        }

        private void HandleStepChanged(GuidedStepData step, int index, int total)
        {
            if (stepTitleText != null)    stepTitleText.text    = step.stepTitle;
            if (explanationText != null)  explanationText.text  = step.explanation;

            if (attentionHintText != null)
            {
                bool hasHint = !string.IsNullOrEmpty(step.attentionHint);
                attentionHintText.gameObject.SetActive(hasHint);
                if (hasHint) attentionHintText.text = step.attentionHint;
            }

            if (progressText != null)
                progressText.text = $"{index + 1} / {total}";

            if (progressFill != null)
                progressFill.fillAmount = total > 0 ? (index + 1f) / total : 0f;

            if (previousButton != null)
                previousButton.interactable = index > 0;

            if (nextButtonLabel != null)
                nextButtonLabel.text = index == total - 1 ? "Finish" : "Next";
        }

        private void HandleLessonComplete()
        {
            SetVisible(false);
            AppStateManager.Instance.TransitionTo(AppState.Results);
            SceneLoader.Instance.LoadScene(SceneLoader.SCENE_RESULTS);
        }

        private void OnStateChanged(AppState previous, AppState next)
        {
            SetVisible(next == AppState.GuidedLesson);

            if (next == AppState.GuidedLesson && lessonController != null
                && !lessonController.IsActive)
            {
                lessonController.StartLesson();
            }
        }

        private void SetVisible(bool visible)
        {
            if (panelGroup == null) return;
            StartCoroutine(
                UIAnimator.FadeCanvasGroup(panelGroup, visible ? 1f : 0f, UITheme.FadeDurationNormal));
        }

        private void OnNext()     => lessonController?.NextStep();
        private void OnPrevious() => lessonController?.PreviousStep();
        private void OnReplay()   => lessonController?.ReplayStep();

        private void OnSwitchToExplore()
        {
            lessonController?.StopLesson();
            AppStateManager.Instance.TransitionTo(AppState.FreeExplore);
        }
    }
}
