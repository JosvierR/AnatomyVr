using AnatomyAR.Data;
using UnityEngine;

namespace AnatomyAR.Core
{
    /// <summary>
    /// Lightweight session context passed between scenes.
    /// Persists across scene loads as a DontDestroyOnLoad singleton.
    /// </summary>
    public class SessionContext : MonoBehaviour
    {
        public static SessionContext Instance { get; private set; }

        // Currently selected organ for the active session
        public OrganData SelectedOrgan { get; private set; }

        // Results from the most recent quiz session
        public int LastQuizScore { get; private set; }
        public int LastQuizTotal { get; private set; }
        public int LastGuidedStepsCompleted { get; private set; }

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

        public void SetSelectedOrgan(OrganData organ)
        {
            SelectedOrgan = organ;
        }

        public void RecordQuizResult(int score, int total)
        {
            LastQuizScore = score;
            LastQuizTotal = total;
        }

        public void RecordGuidedStepsCompleted(int steps)
        {
            LastGuidedStepsCompleted = steps;
        }

        public void ClearSession()
        {
            SelectedOrgan = null;
            LastQuizScore = 0;
            LastQuizTotal = 0;
            LastGuidedStepsCompleted = 0;
        }
    }
}
