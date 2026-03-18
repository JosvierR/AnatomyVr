using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace AnatomyAR.AR
{
    public enum TrackingStatus
    {
        Searching,
        Tracking,
        Lost
    }

    /// <summary>
    /// Manages the AR image tracking session.
    /// Notifies listeners when a target marker is found, updated, or lost.
    /// </summary>
    [RequireComponent(typeof(ARTrackedImageManager))]
    public class ARSessionManager : MonoBehaviour
    {
        public static ARSessionManager Instance { get; private set; }

        public TrackingStatus CurrentStatus { get; private set; } = TrackingStatus.Searching;

        public event Action<ARTrackedImage> OnMarkerFound;
        public event Action<ARTrackedImage> OnMarkerUpdated;
        public event Action<string>         OnMarkerLost;

        private ARTrackedImageManager _imageManager;
        private readonly Dictionary<string, ARTrackedImage> _trackedImages
            = new Dictionary<string, ARTrackedImage>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _imageManager = GetComponent<ARTrackedImageManager>();
        }

        private void OnEnable()
        {
            _imageManager.trackedImagesChanged += OnTrackedImagesChanged;
        }

        private void OnDisable()
        {
            _imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
        }

        private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
        {
            foreach (ARTrackedImage added in args.added)
            {
                HandleAdded(added);
            }

            foreach (ARTrackedImage updated in args.updated)
            {
                HandleUpdated(updated);
            }

            foreach (ARTrackedImage removed in args.removed)
            {
                HandleRemoved(removed);
            }
        }

        private void HandleAdded(ARTrackedImage image)
        {
            string name = image.referenceImage.name;
            _trackedImages[name] = image;

            if (image.trackingState == TrackingState.Tracking)
            {
                CurrentStatus = TrackingStatus.Tracking;
                Debug.Log($"[AR] Marker found: {name}");
                OnMarkerFound?.Invoke(image);
            }
        }

        private void HandleUpdated(ARTrackedImage image)
        {
            string name = image.referenceImage.name;
            _trackedImages[name] = image;

            if (image.trackingState == TrackingState.Tracking)
            {
                if (CurrentStatus != TrackingStatus.Tracking)
                {
                    CurrentStatus = TrackingStatus.Tracking;
                    OnMarkerFound?.Invoke(image);
                }
                else
                {
                    OnMarkerUpdated?.Invoke(image);
                }
            }
            else if (image.trackingState == TrackingState.Limited
                     || image.trackingState == TrackingState.None)
            {
                if (CurrentStatus == TrackingStatus.Tracking)
                {
                    CurrentStatus = TrackingStatus.Lost;
                    Debug.Log($"[AR] Marker lost: {name}");
                    OnMarkerLost?.Invoke(name);
                }
            }
        }

        private void HandleRemoved(ARTrackedImage image)
        {
            string name = image.referenceImage.name;
            _trackedImages.Remove(name);

            if (CurrentStatus == TrackingStatus.Tracking)
            {
                CurrentStatus = TrackingStatus.Lost;
                OnMarkerLost?.Invoke(name);
            }
        }

        /// <summary>
        /// Returns the most recent tracked image for a given reference name, or null.
        /// </summary>
        public ARTrackedImage GetTrackedImage(string imageName)
        {
            _trackedImages.TryGetValue(imageName, out ARTrackedImage img);
            return img;
        }
    }
}
