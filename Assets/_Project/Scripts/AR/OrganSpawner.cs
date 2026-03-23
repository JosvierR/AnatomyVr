using System;
using AnatomyAR.Core;
using AnatomyAR.Data;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace AnatomyAR.AR
{
    /// <summary>
    /// Spawns and manages the 3D organ model anchored to the AR marker.
    /// Handles first-time spawn, tracking updates, and loss of tracking.
    /// </summary>
    public class OrganSpawner : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private float trackingLossFadeDelay = 1.5f;
        [SerializeField] private bool spawnInEditorWithoutMarker = true;

        public event Action<GameObject> OnOrganSpawned;
        public event Action             OnOrganDespawned;

        private OrganData    _organData;
        private GameObject   _spawnedOrgan;
        private ARSessionManager _arSession;
        private bool         _hasSpawned;

        private void Awake()
        {
            _arSession = FindObjectOfType<ARSessionManager>();
        }

        private void OnEnable()
        {
            if (_arSession != null)
            {
                _arSession.OnMarkerFound   += HandleMarkerFound;
                _arSession.OnMarkerUpdated += HandleMarkerUpdated;
                _arSession.OnMarkerLost    += HandleMarkerLost;
            }
        }

        private void OnDisable()
        {
            if (_arSession != null)
            {
                _arSession.OnMarkerFound   -= HandleMarkerFound;
                _arSession.OnMarkerUpdated -= HandleMarkerUpdated;
                _arSession.OnMarkerLost    -= HandleMarkerLost;
            }
        }

        /// <summary>
        /// Sets the organ to spawn when the correct marker is detected.
        /// </summary>
        public void SetOrgan(OrganData organ)
        {
            _organData = organ;
            _hasSpawned = false;

#if UNITY_EDITOR
            if (spawnInEditorWithoutMarker && _organData != null && _spawnedOrgan == null)
            {
                SpawnEditorPreviewOrgan();
            }
#endif
        }

        private void HandleMarkerFound(ARTrackedImage trackedImage)
        {
            if (_organData == null) return;
            if (trackedImage.referenceImage.name != _organData.markerImageName) return;
            if (_hasSpawned && _spawnedOrgan != null) return;

            SpawnOrgan(trackedImage);
        }

        private void HandleMarkerUpdated(ARTrackedImage trackedImage)
        {
            if (_organData == null) return;
            if (trackedImage.referenceImage.name != _organData.markerImageName) return;
            if (_spawnedOrgan == null) return;

            // Keep the organ anchored to the tracked image transform
            AlignOrganToMarker(trackedImage);
        }

        private void HandleMarkerLost(string markerName)
        {
            if (_spawnedOrgan == null) return;
            if (_organData == null || markerName != _organData.markerImageName) return;

            // Keep the organ visible but slightly faded to indicate lost tracking
            SetOrganTrackedAppearance(false);
        }

        private void SpawnOrgan(ARTrackedImage trackedImage)
        {
            if (_organData.organPrefab == null)
            {
                Debug.LogWarning("[OrganSpawner] Organ prefab is null. Using fallback generated heart.");
                _organData.organPrefab = DefaultOrganFactory.CreateFallbackHeartPrefab();
            }

            _spawnedOrgan = Instantiate(_organData.organPrefab);
            _spawnedOrgan.SetActive(true);
            AlignOrganToMarker(trackedImage);

            _hasSpawned = true;
            SetOrganTrackedAppearance(true);

            Debug.Log($"[OrganSpawner] Spawned: {_organData.displayName}");
            OnOrganSpawned?.Invoke(_spawnedOrgan);
        }

#if UNITY_EDITOR
        private void SpawnEditorPreviewOrgan()
        {
            if (_hasSpawned || _organData == null) return;

            if (_organData.organPrefab == null)
            {
                _organData.organPrefab = DefaultOrganFactory.CreateFallbackHeartPrefab();
            }

            _spawnedOrgan = Instantiate(_organData.organPrefab);
            _spawnedOrgan.SetActive(true);
            _spawnedOrgan.transform.position = Vector3.zero;
            _spawnedOrgan.transform.rotation = Quaternion.identity;
            _spawnedOrgan.transform.localScale = Vector3.one * _organData.defaultScale;

            _hasSpawned = true;
            SetOrganTrackedAppearance(true);
            Debug.Log("[OrganSpawner] Editor preview organ spawned without marker.");
            OnOrganSpawned?.Invoke(_spawnedOrgan);
        }
#endif

        private void AlignOrganToMarker(ARTrackedImage trackedImage)
        {
            if (_spawnedOrgan == null) return;

            Transform markerTransform = trackedImage.transform;
            _spawnedOrgan.transform.position = markerTransform.position
                + markerTransform.TransformVector(_organData.spawnPositionOffset);

            _spawnedOrgan.transform.rotation = markerTransform.rotation
                * Quaternion.Euler(_organData.spawnRotationOffset);

            _spawnedOrgan.transform.localScale =
                Vector3.one * _organData.defaultScale;
        }

        private void SetOrganTrackedAppearance(bool isTracking)
        {
            if (_spawnedOrgan == null) return;

            Renderer[] renderers = _spawnedOrgan.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
            {
                foreach (Material mat in r.materials)
                {
                    Color c = mat.color;
                    c.a = isTracking ? 1f : 0.5f;
                    mat.color = c;
                }
            }
        }

        /// <summary>
        /// Destroys the spawned organ and resets state.
        /// </summary>
        public void DespawnOrgan()
        {
            if (_spawnedOrgan != null)
            {
                Destroy(_spawnedOrgan);
                _spawnedOrgan = null;
            }

            _hasSpawned = false;
            OnOrganDespawned?.Invoke();
        }

        /// <summary>
        /// Returns the currently spawned organ GameObject, or null.
        /// </summary>
        public GameObject GetSpawnedOrgan() => _spawnedOrgan;
    }
}
