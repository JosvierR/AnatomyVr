using System.Collections;
using UnityEngine;

namespace AnatomyAR.Core
{
    /// <summary>
    /// Bootstraps all persistent singleton managers and transitions to Home.
    /// Attach this to a GameObject in the Boot scene.
    /// </summary>
    public class BootController : MonoBehaviour
    {
        [SerializeField] private float minimumSplashDuration = 2.0f;

        private IEnumerator Start()
        {
            // Ensure all singleton managers exist
            EnsureSingleton<AppStateManager>("AppStateManager");
            EnsureSingleton<SceneLoader>("SceneLoader");
            EnsureSingleton<SessionContext>("SessionContext");

            // Minimum splash time for branding display
            yield return new WaitForSeconds(minimumSplashDuration);

            AppStateManager.Instance.TransitionTo(AppState.Home);
            SceneLoader.Instance.LoadScene(SceneLoader.SCENE_HOME);
        }

        private static void EnsureSingleton<T>(string objectName) where T : MonoBehaviour
        {
            if (FindObjectOfType<T>() == null)
            {
                GameObject go = new GameObject(objectName);
                go.AddComponent<T>();
            }
        }
    }
}
