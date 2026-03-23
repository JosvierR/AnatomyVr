using System.Collections.Generic;
using AnatomyAR.Core;
using AnatomyAR.Data;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AnatomyAR.UI
{
    /// <summary>
    /// Controls the organ selection screen.
    /// Dynamically builds organ cards from the registered organ list.
    /// </summary>
    public class OrganSelectionUI : MonoBehaviour
    {
        [Header("Organ Registry")]
        [SerializeField] private List<OrganData> availableOrgans;

        [Header("UI References")]
        [SerializeField] private Transform     organCardContainer;
        [SerializeField] private GameObject    organCardPrefab;
        [SerializeField] private Button        backButton;
        [SerializeField] private TMP_Text      screenTitleText;
        [SerializeField] private TMP_Text      selectedOrganDescriptionText;
        [SerializeField] private Button        startARButton;
        [SerializeField] private CanvasGroup   detailPanel;

        private OrganData _selectedOrgan;
        private readonly List<GameObject> _spawnedCards = new List<GameObject>();

        private void Start()
        {
            backButton.onClick.AddListener(OnBack);
            startARButton.onClick.AddListener(OnStartAR);
            startARButton.interactable = false;

            if (detailPanel != null) detailPanel.alpha = 0f;

            BuildOrganCards();
        }

        private void OnDestroy()
        {
            backButton.onClick.RemoveAllListeners();
            startARButton.onClick.RemoveAllListeners();
        }

        private void BuildOrganCards()
        {
            if (organCardPrefab == null || organCardContainer == null) return;
            if (availableOrgans == null) availableOrgans = new List<OrganData>();
            if (availableOrgans.Count == 0)
            {
                availableOrgans.Add(DefaultOrganFactory.CreateFallbackHeartOrgan());
            }

            foreach (GameObject card in _spawnedCards)
                Destroy(card);
            _spawnedCards.Clear();

            foreach (OrganData organ in availableOrgans)
            {
                GameObject cardGO = Instantiate(organCardPrefab, organCardContainer);
                _spawnedCards.Add(cardGO);

                OrganCard cardComponent = cardGO.GetComponent<OrganCard>();
                if (cardComponent != null)
                {
                    OrganData capturedOrgan = organ;
                    cardComponent.Setup(organ, () => SelectOrgan(capturedOrgan));
                }
            }
        }

        private void SelectOrgan(OrganData organ)
        {
            _selectedOrgan = organ;

            if (selectedOrganDescriptionText != null)
                selectedOrganDescriptionText.text = organ.organDescription;

            startARButton.interactable = true;

            if (detailPanel != null)
                StartCoroutine(UIAnimator.FadeCanvasGroup(detailPanel, 1f, UITheme.FadeDurationNormal));

            // Punch the start button to draw attention
            StartCoroutine(UIAnimator.PunchScale(startARButton.transform, 1.08f, 0.2f));
        }

        private void OnStartAR()
        {
            if (_selectedOrgan == null) return;

            SessionContext.Instance.SetSelectedOrgan(_selectedOrgan);
            AppStateManager.Instance.TransitionTo(AppState.ARScanning);
            SceneLoader.Instance.LoadScene(SceneLoader.SCENE_AR_LEARNING);
        }

        private void OnBack()
        {
            SceneLoader.Instance.LoadScene(SceneLoader.SCENE_HOME);
        }
    }
}
