using AnatomyAR.Anatomy;
using AnatomyAR.Core;
using AnatomyAR.Data;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AnatomyAR.UI
{
    /// <summary>
    /// Controls the floating info card shown when the user taps a part in explore mode.
    /// Controllers are assigned in the Inspector for clean scene-level wiring.
    /// </summary>
    public class ExploreInfoPanelUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private RectTransform panelRect;

        [Header("Controllers (set in Inspector)")]
        [SerializeField] private PartSelector            partSelector;
        [SerializeField] private OrganRotationController rotationController;
        [SerializeField] private PartHighlighter         highlighter;

        [Header("Content")]
        [SerializeField] private TMP_Text partNameText;
        [SerializeField] private TMP_Text shortDescriptionText;
        [SerializeField] private TMP_Text longDescriptionText;
        [SerializeField] private Button   expandButton;
        [SerializeField] private Button   closeButton;

        [Header("Reset")]
        [SerializeField] private Button resetOrientationButton;

        private bool _isExpanded;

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
            closeButton?.onClick.AddListener(OnClose);
            expandButton?.onClick.AddListener(OnToggleExpand);
            resetOrientationButton?.onClick.AddListener(OnResetOrientation);

            if (longDescriptionText != null) longDescriptionText.gameObject.SetActive(false);
            SetVisible(false);

            BindComponents(partSelector, rotationController, highlighter);
        }

        private void OnDestroy()
        {
            closeButton?.onClick.RemoveAllListeners();
            expandButton?.onClick.RemoveAllListeners();
            resetOrientationButton?.onClick.RemoveAllListeners();
            UnbindComponents();
        }

        /// <summary>
        /// Binds the panel to scene controllers. Can be called from code if Inspector is not used.
        /// </summary>
        public void BindComponents(PartSelector selector, OrganRotationController rotation, PartHighlighter partHighlighter)
        {
            UnbindComponents();

            partSelector       = selector;
            rotationController = rotation;
            highlighter        = partHighlighter;

            if (partSelector != null)
            {
                partSelector.OnPartSelected    += HandlePartSelected;
                partSelector.OnNothingSelected += HandleNothingSelected;
            }
        }

        private void UnbindComponents()
        {
            if (partSelector == null) return;
            partSelector.OnPartSelected    -= HandlePartSelected;
            partSelector.OnNothingSelected -= HandleNothingSelected;
        }

        private void HandlePartSelected(AnatomyPartData part)
        {
            if (partNameText != null)        partNameText.text        = part.displayName;
            if (shortDescriptionText != null) shortDescriptionText.text = part.shortDescription;

            if (longDescriptionText != null)
            {
                longDescriptionText.text = part.longDescription;
                longDescriptionText.gameObject.SetActive(_isExpanded);
            }

            highlighter?.HighlightPart(part, HighlightStyle.Glow, false);

            SetVisible(true);
            if (panelRect != null)
                StartCoroutine(UIAnimator.SlideIn(panelRect,
                    new Vector2(0f, -UITheme.SlideDistance), UITheme.FadeDurationNormal));
        }

        private void HandleNothingSelected()
        {
            SetVisible(false);
            highlighter?.ClearHighlights();
        }

        private void OnStateChanged(AppState previous, AppState next)
        {
            bool isExplore = next == AppState.FreeExplore;
            partSelector?.SetEnabled(isExplore);
            rotationController?.SetEnabled(isExplore);

            if (!isExplore)
            {
                SetVisible(false);
                highlighter?.ClearHighlights();
            }
        }

        private void SetVisible(bool visible)
        {
            if (panelGroup == null) return;
            StartCoroutine(
                UIAnimator.FadeCanvasGroup(panelGroup, visible ? 1f : 0f, UITheme.FadeDurationFast));
        }

        private void OnClose()
        {
            SetVisible(false);
            highlighter?.ClearHighlights();
        }

        private void OnToggleExpand()
        {
            _isExpanded = !_isExpanded;
            if (longDescriptionText != null)
                longDescriptionText.gameObject.SetActive(_isExpanded);
        }

        private void OnResetOrientation()
        {
            rotationController?.ResetOrientation();
        }
    }
}
