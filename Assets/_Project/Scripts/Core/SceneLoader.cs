using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AnatomyAR.Core
{
    /// <summary>
    /// Handles async scene loading with an optional loading screen fade.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        [Header("Scenes")]
        public const string SCENE_BOOT           = "Boot";
        public const string SCENE_HOME           = "Home";
        public const string SCENE_ORGAN_SELECTION = "OrganSelection";
        public const string SCENE_AR_LEARNING    = "ARLearningScene";
        public const string SCENE_RESULTS        = "Results";

        [SerializeField] private float minimumLoadTime = 0.5f;

        public event Action OnLoadStart;
        public event Action OnLoadComplete;

        private bool _isLoading;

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
        /// Loads a scene by name with an async transition.
        /// </summary>
        public void LoadScene(string sceneName)
        {
            if (_isLoading) return;
            StartCoroutine(LoadSceneAsync(sceneName));
        }

        private IEnumerator LoadSceneAsync(string sceneName)
        {
            _isLoading = true;
            OnLoadStart?.Invoke();

            float startTime = Time.realtimeSinceStartup;
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;

            while (!op.isDone)
            {
                if (op.progress >= 0.9f)
                {
                    // Ensure a minimum display time for smooth UX
                    float elapsed = Time.realtimeSinceStartup - startTime;
                    if (elapsed >= minimumLoadTime)
                    {
                        op.allowSceneActivation = true;
                    }
                }
                yield return null;
            }

            _isLoading = false;
            OnLoadComplete?.Invoke();
        }
    }
}
