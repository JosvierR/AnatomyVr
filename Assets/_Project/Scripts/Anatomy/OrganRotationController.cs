using UnityEngine;

namespace AnatomyAR.Anatomy
{
    /// <summary>
    /// Allows the user to rotate the organ model smoothly with one-finger drag gestures.
    /// Also supports a reset-orientation button.
    /// Designed to work in both guided and free exploration modes.
    /// </summary>
    public class OrganRotationController : MonoBehaviour
    {
        [Header("Rotation Settings")]
        [SerializeField] private float rotationSensitivity = 0.3f;
        [SerializeField] private float inertiaDamping       = 0.92f;
        [SerializeField] private float maxRotationSpeed     = 400f;

        private GameObject _organTarget;
        private bool       _isEnabled;
        private Vector2    _lastTouchPosition;
        private Vector2    _rotationVelocity;
        private bool       _isDragging;
        private Quaternion _initialRotation;

        public void Initialize(GameObject organRoot)
        {
            _organTarget     = organRoot;
            _initialRotation = organRoot.transform.rotation;
        }

        public void SetEnabled(bool enabled)
        {
            _isEnabled = enabled;
            if (!enabled) _isDragging = false;
        }

        private void Update()
        {
            if (!_isEnabled || _organTarget == null) return;

            HandleInput();
            ApplyInertia();
        }

        private void HandleInput()
        {
#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0))
            {
                _isDragging = true;
                _lastTouchPosition = Input.mousePosition;
                _rotationVelocity = Vector2.zero;
            }
            else if (Input.GetMouseButton(0) && _isDragging)
            {
                Vector2 delta = (Vector2)Input.mousePosition - _lastTouchPosition;
                ApplyRotation(delta);
                _lastTouchPosition = Input.mousePosition;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                _isDragging = false;
            }
#else
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    _isDragging = true;
                    _lastTouchPosition = touch.position;
                    _rotationVelocity = Vector2.zero;
                }
                else if (touch.phase == TouchPhase.Moved && _isDragging)
                {
                    Vector2 delta = touch.position - _lastTouchPosition;
                    ApplyRotation(delta);
                    _lastTouchPosition = touch.position;
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    _isDragging = false;
                }
            }
#endif
        }

        private void ApplyRotation(Vector2 delta)
        {
            float rotX = Mathf.Clamp(-delta.y * rotationSensitivity, -maxRotationSpeed * Time.deltaTime, maxRotationSpeed * Time.deltaTime);
            float rotY = Mathf.Clamp( delta.x * rotationSensitivity, -maxRotationSpeed * Time.deltaTime, maxRotationSpeed * Time.deltaTime);

            _organTarget.transform.Rotate(Vector3.up,     rotY, Space.World);
            _organTarget.transform.Rotate(Vector3.right,  rotX, Space.World);

            _rotationVelocity = new Vector2(rotX, rotY);
        }

        private void ApplyInertia()
        {
            if (_isDragging || _rotationVelocity.sqrMagnitude < 0.0001f) return;

            _organTarget.transform.Rotate(Vector3.up,    _rotationVelocity.y, Space.World);
            _organTarget.transform.Rotate(Vector3.right, _rotationVelocity.x, Space.World);

            _rotationVelocity *= inertiaDamping;
        }

        /// <summary>
        /// Resets the organ to its initial spawned orientation.
        /// </summary>
        public void ResetOrientation()
        {
            if (_organTarget == null) return;
            _rotationVelocity = Vector2.zero;
            _organTarget.transform.rotation = _initialRotation;
        }
    }
}
