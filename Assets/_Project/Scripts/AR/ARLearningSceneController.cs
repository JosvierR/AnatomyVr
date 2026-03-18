using AnatomyAR.Core;
using UnityEngine;

namespace AnatomyAR.AR
{
    /// <summary>
    /// Top-level AR scene orchestrator.
    /// Coordinates AR session, organ spawning, and mode transitions.
    /// Fires ARSceneEvents so UI components can react without circular dependencies.
    /// </summary>
    public class ARLearningSceneController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ARSessionManager arSessionManager;
        [SerializeField] private OrganSpawner     organSpawner;

        private void Start()
        {
            var session = SessionContext.Instance;
            if (session == null || session.SelectedOrgan == null)
            {
                Debug.LogError("[ARLearningScene] No organ selected. Returning home.");
                SceneLoader.Instance.LoadScene(SceneLoader.SCENE_HOME);
                return;
            }

            organSpawner.SetOrgan(session.SelectedOrgan);
            organSpawner.OnOrganSpawned   += HandleOrganSpawned;
            organSpawner.OnOrganDespawned += HandleOrganDespawned;

            arSessionManager.OnMarkerFound  += _ => ARSceneEvents.RaiseMarkerFound();
            arSessionManager.OnMarkerLost   += _ => ARSceneEvents.RaiseMarkerLost();

            // Subscribe to UI-driven mode requests
            ARSceneEvents.OnExitToHomeRequested  += ExitToHome;
            ARSceneEvents.OnEnterExploreRequested += EnterExploreMode;
            ARSceneEvents.OnEnterQuizRequested    += EnterQuizMode;

            AppStateManager.Instance.TransitionTo(AppState.ARScanning);
        }

        private void OnDestroy()
        {
            if (organSpawner != null)
            {
                organSpawner.OnOrganSpawned   -= HandleOrganSpawned;
                organSpawner.OnOrganDespawned -= HandleOrganDespawned;
            }

            ARSceneEvents.OnExitToHomeRequested   -= ExitToHome;
            ARSceneEvents.OnEnterExploreRequested -= EnterExploreMode;
            ARSceneEvents.OnEnterQuizRequested    -= EnterQuizMode;
        }

        private void HandleOrganSpawned(GameObject organ)
        {
            // Default to Guided mode on first spawn
            AppStateManager.Instance.TransitionTo(AppState.GuidedLesson);
        }

        private void HandleOrganDespawned()
        {
            AppStateManager.Instance.TransitionTo(AppState.ARScanning);
        }

        public void EnterExploreMode()
        {
            AppStateManager.Instance.TransitionTo(AppState.FreeExplore);
        }

        public void EnterQuizMode()
        {
            AppStateManager.Instance.TransitionTo(AppState.Quiz);
        }

        public void ExitToHome()
        {
            organSpawner.DespawnOrgan();
            AppStateManager.Instance.TransitionTo(AppState.Home);
            SceneLoader.Instance.LoadScene(SceneLoader.SCENE_HOME);
        }
    }
}
