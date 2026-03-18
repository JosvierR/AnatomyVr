using AnatomyAR.Data;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AnatomyAR.UI
{
    /// <summary>
    /// A single organ selection card. Setup is called externally by OrganSelectionUI.
    /// </summary>
    public class OrganCard : MonoBehaviour
    {
        [SerializeField] private Image    thumbnailImage;
        [SerializeField] private TMP_Text organNameText;
        [SerializeField] private TMP_Text organDescriptionText;
        [SerializeField] private Button   selectButton;
        [SerializeField] private Image    cardBackground;

        private System.Action _onSelectCallback;

        public void Setup(OrganData organ, System.Action onSelect)
        {
            _onSelectCallback = onSelect;

            if (organNameText != null)         organNameText.text        = organ.displayName;
            if (organDescriptionText != null)  organDescriptionText.text = organ.organDescription;
            if (thumbnailImage != null && organ.thumbnail != null)
                thumbnailImage.sprite = organ.thumbnail;

            selectButton?.onClick.AddListener(OnSelect);
        }

        private void OnDestroy()
        {
            selectButton?.onClick.RemoveAllListeners();
        }

        private void OnSelect()
        {
            _onSelectCallback?.Invoke();
            StartCoroutine(UIAnimator.PunchScale(transform, 1.05f, 0.18f));
        }
    }
}
