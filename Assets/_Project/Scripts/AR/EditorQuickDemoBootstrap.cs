using AnatomyAR.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AnatomyAR.AR
{
    /// <summary>
    /// Ensures a visible demo setup when the user presses Play in an empty scene.
    /// This is editor-focused and helps first-run validation.
    /// </summary>
    public class EditorQuickDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private float organDistanceFromCamera = 2.5f;
        [SerializeField] private float organVerticalOffset = -0.15f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureDemoBootstrap()
        {
#if UNITY_EDITOR
            if (FindObjectOfType<HumanBodyMenuDemoBootstrap>() != null) return;
            Scene activeScene = SceneManager.GetActiveScene();
            bool sceneLooksEmpty = activeScene.rootCount <= 2;
            bool isUntitled = string.IsNullOrWhiteSpace(activeScene.name) || activeScene.name == "Untitled";
            if (!sceneLooksEmpty && !isUntitled) return;

            if (FindObjectOfType<EditorQuickDemoBootstrap>() != null) return;
            GameObject go = new GameObject("EditorQuickDemoBootstrap");
            go.AddComponent<EditorQuickDemoBootstrap>();
#endif
        }

        private void Start()
        {
#if UNITY_EDITOR
            if (FindObjectOfType<HumanBodyMenuDemoBootstrap>() != null)
            {
                Destroy(gameObject);
                return;
            }
            CreateFallbackOrganInFrontOfCamera();
#endif
        }

        private void CreateFallbackOrganInFrontOfCamera()
        {
            if (GameObject.Find("HeartOrgan_Demo") != null) return;

            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject cameraGo = new GameObject("Main Camera");
                cam = cameraGo.AddComponent<Camera>();
                cameraGo.tag = "MainCamera";
                cameraGo.transform.position = new Vector3(0f, 0.4f, -5f);
                cameraGo.transform.rotation = Quaternion.Euler(6f, 0f, 0f);
            }

            if (FindObjectOfType<Light>() == null)
            {
                GameObject lightGo = new GameObject("Directional Light");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.3f;
                lightGo.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
            }

            GameObject organ = DefaultOrganFactory.CreateFallbackHeartPrefab();
            organ.name = "HeartOrgan_Demo";
            organ.SetActive(true);

            Transform ct = cam.transform;
            organ.transform.position = ct.position + (ct.forward * organDistanceFromCamera) + (ct.up * organVerticalOffset);
            organ.transform.rotation = Quaternion.LookRotation(-ct.forward, Vector3.up);
            organ.transform.localScale = Vector3.one * 0.8f;

            organ.AddComponent<SimpleAutoRotate>();
            Debug.Log("[EditorQuickDemoBootstrap] Demo heart generated successfully.");
        }
    }

    public class SimpleAutoRotate : MonoBehaviour
    {
        [SerializeField] private float speedDegreesPerSecond = 35f;

        private void Update()
        {
            transform.Rotate(Vector3.up, speedDegreesPerSecond * Time.deltaTime, Space.World);
        }
    }
}
