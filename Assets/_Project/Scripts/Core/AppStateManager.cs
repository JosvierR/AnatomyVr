using System;
using UnityEngine;

namespace AnatomyAR.Core
{
    public enum AppState
    {
        Boot,
        Home,
        OrganSelection,
        ARScanning,
        GuidedLesson,
        FreeExplore,
        Quiz,
        Results
    }

    /// <summary>
    /// Central application state manager. Persists across scenes via DontDestroyOnLoad.
    /// Provides a clean event-driven state machine for the app flow.
    /// </summary>
    public class AppStateManager : MonoBehaviour
    {
        public static AppStateManager Instance { get; private set; }

        public AppState CurrentState { get; private set; } = AppState.Boot;

        public event Action<AppState, AppState> OnStateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Transitions to a new app state and fires the change event.
        /// </summary>
        public void TransitionTo(AppState newState)
        {
            if (CurrentState == newState) return;

            AppState previous = CurrentState;
            CurrentState = newState;

            Debug.Log($"[AppState] {previous} → {newState}");
            OnStateChanged?.Invoke(previous, newState);
        }
    }
}
