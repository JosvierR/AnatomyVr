using System;
using System.Collections.Generic;
using AnatomyAR.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Reflection;

namespace AnatomyAR.AR
{
    /// <summary>
    /// Runtime demo menu to browse human systems and organs quickly.
    /// Works even in an empty scene and spawns preview-friendly models.
    /// </summary>
    public class HumanBodyMenuDemoBootstrap : MonoBehaviour
    {
        private readonly Dictionary<string, List<OrganPreviewItem>> _systems = new Dictionary<string, List<OrganPreviewItem>>();
        private Transform _spawnAnchor;
        private GameObject _activeModel;
        private string _selectedSystem;
        private Vector2 _scrollPosition;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrap()
        {
#if UNITY_EDITOR
            if (FindObjectOfType<HumanBodyMenuDemoBootstrap>() != null) return;
            Scene scene = SceneManager.GetActiveScene();
            bool isEmptyOrUntitled = scene.rootCount <= 3 || string.IsNullOrWhiteSpace(scene.name) || scene.name == "Untitled";
            if (!isEmptyOrUntitled) return;

            GameObject go = new GameObject("HumanBodyMenuDemoBootstrap");
            go.AddComponent<HumanBodyMenuDemoBootstrap>();
#endif
        }

        private void Start()
        {
            EnsureCameraAndLight();
            EnsureEventSystem();
            BuildCatalog();
            RemoveLegacyDemoObjects();

            _selectedSystem = "Circulatorio";
            SpawnFirstFromSystem(_selectedSystem);
        }

        private void OnGUI()
        {
            GUIStyle boxStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 14,
                alignment = TextAnchor.UpperLeft
            };

            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 14,
                alignment = TextAnchor.MiddleLeft
            };

            GUI.Box(new Rect(15, 15, 340, Screen.height - 30), "Anatomia Humana - Menu", boxStyle);
            GUILayout.BeginArea(new Rect(25, 45, 320, Screen.height - 70));
            _scrollPosition = GUILayout.BeginScrollView(_scrollPosition);

            foreach (var kvp in _systems)
            {
                string systemName = kvp.Key;
                bool isSelected = _selectedSystem == systemName;
                string systemLabel = isSelected ? $"> {systemName}" : systemName;
                if (GUILayout.Button($"Sistema: {systemLabel}", buttonStyle, GUILayout.Height(32)))
                {
                    _selectedSystem = systemName;
                    SpawnFirstFromSystem(systemName);
                }

                List<OrganPreviewItem> organs = kvp.Value;
                for (int i = 0; i < organs.Count; i++)
                {
                    OrganPreviewItem item = organs[i];
                    if (GUILayout.Button($"   - {item.DisplayName}", buttonStyle, GUILayout.Height(30)))
                    {
                        SpawnOrgan(item);
                    }
                }

                GUILayout.Space(6);
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void BuildCatalog()
        {
            _systems["Circulatorio"] = new List<OrganPreviewItem>
            {
                new OrganPreviewItem("Corazon", "RealisticOrgans/Heart", new[] { "heart", "corazon", "cardiac" }, () => DefaultOrganFactory.CreateFallbackHeartPrefab()),
                new OrganPreviewItem("Aorta", "RealisticOrgans/Aorta", new[] { "aorta" }, CreateAortaModel)
            };

            _systems["Respiratorio"] = new List<OrganPreviewItem>
            {
                new OrganPreviewItem("Pulmones", "RealisticOrgans/Lungs", new[] { "lung", "lungs", "pulmon" }, CreateLungsModel),
                new OrganPreviewItem("Traquea", "RealisticOrgans/Trachea", new[] { "trachea", "trache", "windpipe" }, CreateTracheaModel)
            };

            _systems["Nervioso"] = new List<OrganPreviewItem>
            {
                new OrganPreviewItem("Cerebro", "RealisticOrgans/Brain", new[] { "brain", "cerebro" }, CreateBrainModel),
                new OrganPreviewItem("Sistema Nervioso", "RealisticOrgans/NervousSystem", new[] { "nervous", "nervio", "nerves", "spinal" }, CreateNervousSystemModel)
            };

            _systems["Digestivo"] = new List<OrganPreviewItem>
            {
                new OrganPreviewItem("Higado", "RealisticOrgans/Liver", new[] { "liver", "higado" }, CreateLiverModel),
                new OrganPreviewItem("Estomago", "RealisticOrgans/Stomach", new[] { "stomach", "estomago", "gastric" }, CreateStomachModel)
            };

            _systems["Urinario"] = new List<OrganPreviewItem>
            {
                new OrganPreviewItem("Rinones", "RealisticOrgans/Kidneys", new[] { "kidney", "kidneys", "rinon", "renal" }, CreateKidneysModel)
            };
        }

        private void BuildUI()
        {
            Canvas canvas = CreateCanvas();
            GameObject panel = CreatePanel(canvas.transform);
            VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10f;
            layout.padding = new RectOffset(14, 14, 14, 14);
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;

            CreateTitle(panel.transform, "Anatomia Humana - Menu");

            foreach (var kvp in _systems)
            {
                string systemName = kvp.Key;
                Button systemButton = CreateButton(panel.transform, $"Sistema: {systemName}", new Color(0.15f, 0.22f, 0.3f, 0.95f));
                systemButton.onClick.AddListener(() =>
                {
                    _selectedSystem = systemName;
                    SpawnFirstFromSystem(systemName);
                });

                foreach (var organ in kvp.Value)
                {
                    OrganPreviewItem captured = organ;
                    Button organButton = CreateButton(panel.transform, $"  - {captured.DisplayName}", new Color(0.12f, 0.12f, 0.12f, 0.9f));
                    organButton.onClick.AddListener(() => SpawnOrgan(captured));
                }
            }
        }

        private void SpawnFirstFromSystem(string systemName)
        {
            if (!_systems.TryGetValue(systemName, out var list) || list.Count == 0) return;
            SpawnOrgan(list[0]);
        }

        private void SpawnOrgan(OrganPreviewItem item)
        {
            ClearSpawnedModels();
            _activeModel = item.CreateModel();
            _activeModel.SetActive(true);
            _activeModel.name = item.DisplayName.Replace(" ", "_");
            _activeModel.transform.SetParent(null, false);
            _activeModel.transform.position = Vector3.zero;
            _activeModel.transform.rotation = Quaternion.identity;
            _activeModel.transform.localScale = Vector3.one;

            NormalizeModelForDisplay(_activeModel, 1.5f);
            _activeModel.transform.position = _spawnAnchor.position;
            _activeModel.transform.rotation = Quaternion.identity;
            _activeModel.AddComponent<OrganSpawnMarker>();

            if (_activeModel.GetComponent<SimpleAutoRotate>() == null)
                _activeModel.AddComponent<SimpleAutoRotate>();
        }

        private static void ClearSpawnedModels()
        {
            OrganSpawnMarker[] markers = FindObjectsOfType<OrganSpawnMarker>();
            for (int i = 0; i < markers.Length; i++)
            {
                if (markers[i] != null)
                    Destroy(markers[i].gameObject);
            }

            GameObject legacy = GameObject.Find("HeartOrgan_Demo");
            if (legacy != null) Destroy(legacy);
        }

        private static void RemoveLegacyDemoObjects()
        {
            EditorQuickDemoBootstrap[] oldBootstraps = FindObjectsOfType<EditorQuickDemoBootstrap>();
            for (int i = 0; i < oldBootstraps.Length; i++)
            {
                if (oldBootstraps[i] != null)
                    Destroy(oldBootstraps[i].gameObject);
            }

            GameObject oldHeart = GameObject.Find("HeartOrgan_Demo");
            if (oldHeart != null) Destroy(oldHeart);
        }

        private void EnsureCameraAndLight()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject cameraGo = new GameObject("Main Camera");
                cam = cameraGo.AddComponent<Camera>();
                cameraGo.tag = "MainCamera";
                cameraGo.transform.position = new Vector3(0f, 0.45f, -4f);
                cameraGo.transform.rotation = Quaternion.Euler(5f, 0f, 0f);
            }

            if (FindObjectOfType<Light>() == null)
            {
                GameObject lightGo = new GameObject("Directional Light");
                Light light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.2f;
                lightGo.transform.rotation = Quaternion.Euler(50f, -40f, 0f);
            }

            GameObject anchor = new GameObject("OrganSpawnAnchor");
            _spawnAnchor = anchor.transform;
            _spawnAnchor.position = cam.transform.position + cam.transform.forward * 2.6f + cam.transform.up * -0.1f;
        }

        private static void EnsureEventSystem()
        {
            EventSystem eventSystem = FindObjectOfType<EventSystem>();
            if (eventSystem == null)
            {
                GameObject es = new GameObject("EventSystem");
                eventSystem = es.AddComponent<EventSystem>();
            }

            // Support both legacy and new input systems.
            bool hasStandalone = eventSystem.GetComponent<StandaloneInputModule>() != null;
            if (!hasStandalone)
                eventSystem.gameObject.AddComponent<StandaloneInputModule>();

            // Add InputSystemUIInputModule via reflection when Unity Input System package is active.
            bool hasInputSystemModule = HasInputSystemUIModule(eventSystem.gameObject);
            if (!hasInputSystemModule)
                TryAddInputSystemUIModule(eventSystem.gameObject);
        }

        private static bool HasInputSystemUIModule(GameObject go)
        {
            Component[] components = go.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] == null) continue;
                string fullName = components[i].GetType().FullName;
                if (fullName == "UnityEngine.InputSystem.UI.InputSystemUIInputModule")
                    return true;
            }
            return false;
        }

        private static void TryAddInputSystemUIModule(GameObject go)
        {
            var inputSystemModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModuleType == null) return;

            var addComponentMethod = typeof(GameObject).GetMethod("AddComponent", BindingFlags.Public | BindingFlags.Instance, null, new[] { typeof(Type) }, null);
            if (addComponentMethod != null)
            {
                addComponentMethod.Invoke(go, new object[] { inputSystemModuleType });
            }
        }

        private static void NormalizeModelForDisplay(GameObject root, float targetHeight)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers == null || renderers.Length == 0) return;

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            // Move so model center is on XZ origin and feet/base sits near y=0.
            Vector3 offsetToCenter = new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z);
            root.transform.position += offsetToCenter;

            // Recalculate after centering, then scale to consistent display size.
            renderers = root.GetComponentsInChildren<Renderer>();
            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            float currentHeight = Mathf.Max(bounds.size.y, 0.001f);
            float scaleFactor = targetHeight / currentHeight;
            root.transform.localScale *= scaleFactor;
        }

        private static Canvas CreateCanvas()
        {
            GameObject canvasGO = new GameObject("HumanBodyMenuCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGO.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static GameObject CreatePanel(Transform parent)
        {
            GameObject panel = new GameObject("Panel");
            panel.transform.SetParent(parent, false);
            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(420f, 760f);
            rt.anchoredPosition = new Vector2(20f, -20f);

            Image image = panel.AddComponent<Image>();
            image.color = new Color(0.04f, 0.06f, 0.1f, 0.9f);
            return panel;
        }

        private static void CreateTitle(Transform parent, string text)
        {
            GameObject go = new GameObject("Title");
            go.transform.SetParent(parent, false);
            TMP_Text label = go.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = 30;
            label.color = new Color(0.2f, 0.85f, 1f, 1f);
            label.alignment = TextAlignmentOptions.Left;
            label.enableWordWrapping = false;

            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 46f;
        }

        private static Button CreateButton(Transform parent, string text, Color background)
        {
            GameObject buttonGO = new GameObject(text);
            buttonGO.transform.SetParent(parent, false);
            Image image = buttonGO.AddComponent<Image>();
            image.color = background;

            Button button = buttonGO.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = background * 1.15f;
            colors.pressedColor = background * 0.85f;
            button.colors = colors;

            RectTransform rt = buttonGO.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, 44f);
            LayoutElement element = buttonGO.AddComponent<LayoutElement>();
            element.preferredHeight = 44f;
            element.minHeight = 40f;
            element.preferredWidth = 392f;

            GameObject labelGO = new GameObject("Label");
            labelGO.transform.SetParent(buttonGO.transform, false);
            TMP_Text label = labelGO.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = 22;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Left;
            label.enableWordWrapping = false;
            label.overflowMode = TextOverflowModes.Ellipsis;

            RectTransform labelRT = labelGO.GetComponent<RectTransform>();
            labelRT.anchorMin = Vector2.zero;
            labelRT.anchorMax = Vector2.one;
            labelRT.offsetMin = new Vector2(14f, 0f);
            labelRT.offsetMax = new Vector2(-14f, 0f);

            return button;
        }

        private static GameObject CreateAortaModel()
        {
            GameObject root = new GameObject("Aorta");
            CreatePrimitive(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.3f, 0f), new Vector3(0.22f, 0.8f, 0.22f), new Color(1f, 0.45f, 0.2f, 1f));
            return root;
        }

        private static GameObject CreateLungsModel()
        {
            GameObject root = new GameObject("Lungs");
            CreatePrimitive(root.transform, PrimitiveType.Capsule, new Vector3(-0.28f, 0f, 0f), new Vector3(0.42f, 0.75f, 0.42f), new Color(0.95f, 0.52f, 0.58f, 1f));
            CreatePrimitive(root.transform, PrimitiveType.Capsule, new Vector3(0.28f, 0f, 0f), new Vector3(0.42f, 0.75f, 0.42f), new Color(0.95f, 0.52f, 0.58f, 1f));
            CreatePrimitive(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.45f, 0f), new Vector3(0.12f, 0.45f, 0.12f), new Color(0.85f, 0.7f, 0.45f, 1f));
            return root;
        }

        private static GameObject CreateTracheaModel()
        {
            GameObject root = new GameObject("Trachea");
            CreatePrimitive(root.transform, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.18f, 0.95f, 0.18f), new Color(0.9f, 0.78f, 0.54f, 1f));
            return root;
        }

        private static GameObject CreateBrainModel()
        {
            GameObject root = new GameObject("Brain");
            CreatePrimitive(root.transform, PrimitiveType.Sphere, new Vector3(-0.18f, 0f, 0f), new Vector3(0.8f, 0.62f, 0.72f), new Color(0.98f, 0.67f, 0.73f, 1f));
            CreatePrimitive(root.transform, PrimitiveType.Sphere, new Vector3(0.18f, 0f, 0f), new Vector3(0.8f, 0.62f, 0.72f), new Color(0.98f, 0.67f, 0.73f, 1f));
            CreatePrimitive(root.transform, PrimitiveType.Cylinder, new Vector3(0f, -0.55f, 0f), new Vector3(0.18f, 0.35f, 0.18f), new Color(0.95f, 0.6f, 0.65f, 1f));
            return root;
        }

        private static GameObject CreateNervousSystemModel()
        {
            GameObject root = new GameObject("NervousSystem");
            Color c = new Color(1f, 0.9f, 0.2f, 1f);

            CreatePrimitive(root.transform, PrimitiveType.Sphere, new Vector3(0f, 0.7f, 0f), new Vector3(0.7f, 0.52f, 0.62f), c);
            CreatePrimitive(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0f), new Vector3(0.08f, 0.8f, 0.08f), c);

            for (int i = -3; i <= 3; i++)
            {
                if (i == 0) continue;
                float y = i * 0.18f;
                CreatePrimitive(root.transform, PrimitiveType.Cylinder, new Vector3(0.32f, y, 0f), new Vector3(0.03f, 0.26f, 0.03f), c, Quaternion.Euler(0f, 0f, 65f));
                CreatePrimitive(root.transform, PrimitiveType.Cylinder, new Vector3(-0.32f, y, 0f), new Vector3(0.03f, 0.26f, 0.03f), c, Quaternion.Euler(0f, 0f, -65f));
            }

            return root;
        }

        private static GameObject CreateLiverModel()
        {
            GameObject root = new GameObject("Liver");
            CreatePrimitive(root.transform, PrimitiveType.Cube, Vector3.zero, new Vector3(1.2f, 0.42f, 0.7f), new Color(0.52f, 0.2f, 0.12f, 1f));
            return root;
        }

        private static GameObject CreateStomachModel()
        {
            GameObject root = new GameObject("Stomach");
            CreatePrimitive(root.transform, PrimitiveType.Sphere, new Vector3(-0.08f, 0f, 0f), new Vector3(0.8f, 1.1f, 0.7f), new Color(0.95f, 0.62f, 0.7f, 1f));
            return root;
        }

        private static GameObject CreateKidneysModel()
        {
            GameObject root = new GameObject("Kidneys");
            CreatePrimitive(root.transform, PrimitiveType.Sphere, new Vector3(-0.36f, 0f, 0f), new Vector3(0.46f, 0.62f, 0.3f), new Color(0.64f, 0.16f, 0.2f, 1f));
            CreatePrimitive(root.transform, PrimitiveType.Sphere, new Vector3(0.36f, 0f, 0f), new Vector3(0.46f, 0.62f, 0.3f), new Color(0.64f, 0.16f, 0.2f, 1f));
            return root;
        }

        private static void CreatePrimitive(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 localScale, Color color)
        {
            CreatePrimitive(parent, type, localPos, localScale, color, Quaternion.identity);
        }

        private static void CreatePrimitive(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 localScale, Color color, Quaternion localRot)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            go.transform.localScale = localScale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                renderer.material = mat;
            }
        }

        private class OrganPreviewItem
        {
            private static GameObject[] s_realisticPrefabs;
            public string DisplayName { get; }
            private readonly string _resourcePath;
            private readonly string[] _keywords;
            private readonly Func<GameObject> _fallbackFactory;

            public OrganPreviewItem(string displayName, string resourcePath, string[] keywords, Func<GameObject> fallbackFactory)
            {
                DisplayName = displayName;
                _resourcePath = resourcePath;
                _keywords = keywords;
                _fallbackFactory = fallbackFactory;
            }

            public GameObject CreateModel()
            {
                if (!string.IsNullOrWhiteSpace(_resourcePath))
                {
                    GameObject prefab = Resources.Load<GameObject>(_resourcePath);
                    if (prefab != null)
                        return Instantiate(prefab);
                }

                GameObject detected = FindByKeywords(_keywords);
                if (detected != null)
                    return Instantiate(detected);

                return _fallbackFactory();
            }

            private static GameObject FindByKeywords(string[] keywords)
            {
                if (keywords == null || keywords.Length == 0) return null;
                if (s_realisticPrefabs == null)
                    s_realisticPrefabs = Resources.LoadAll<GameObject>("RealisticOrgans");

                if (s_realisticPrefabs == null || s_realisticPrefabs.Length == 0) return null;

                for (int i = 0; i < s_realisticPrefabs.Length; i++)
                {
                    GameObject candidate = s_realisticPrefabs[i];
                    if (candidate == null) continue;

                    string n = candidate.name.ToLowerInvariant();
                    for (int k = 0; k < keywords.Length; k++)
                    {
                        if (n.Contains(keywords[k]))
                            return candidate;
                    }
                }

                return null;
            }
        }

        private class OrganSpawnMarker : MonoBehaviour { }
    }
}
