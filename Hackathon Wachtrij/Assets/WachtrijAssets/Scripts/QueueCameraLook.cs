using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SwitchbackPark.QueueAssets
{
    [DisallowMultipleComponent]
    public sealed class QueueCameraLook : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float sensitivity = 0.11f;
        [SerializeField, Range(0f, 180f)] private float horizontalLimit = 110f;
        [SerializeField, Range(0f, 89f)] private float verticalLimit = 75f;
        [SerializeField] private bool lockCursorOnStart = true;

        private Quaternion initialRotation;
        private float yaw;
        private float pitch;
        private bool ownsCursorLock;

        private void Awake()
        {
            initialRotation = transform.localRotation;
        }

        private void Start()
        {
            if (lockCursorOnStart)
                LockCursor();
        }

        private void LateUpdate()
        {
            ReadInput(out Vector2 mouseDelta, out bool release, out bool capture);

            if (release)
            {
                ReleaseCursor();
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (capture)
                    LockCursor();
                return;
            }

            yaw = Mathf.Clamp(yaw + mouseDelta.x * sensitivity, -horizontalLimit, horizontalLimit);
            pitch = Mathf.Clamp(pitch - mouseDelta.y * sensitivity, -verticalLimit, verticalLimit);
            transform.localRotation = initialRotation * Quaternion.Euler(pitch, yaw, 0f);
        }

        private void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            ownsCursorLock = true;
        }

        private void ReleaseCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            ownsCursorLock = false;
        }

        private void OnDisable()
        {
            if (ownsCursorLock)
                ReleaseCursor();
        }

        private static void ReadInput(out Vector2 mouseDelta, out bool release, out bool capture)
        {
            mouseDelta = Vector2.zero;
            release = false;
            capture = false;
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
                release = keyboard.escapeKey.wasPressedThisFrame;

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                mouseDelta = mouse.delta.ReadValue();
                capture = mouse.leftButton.wasPressedThisFrame;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 12f;
            release = Input.GetKeyDown(KeyCode.Escape);
            capture = Input.GetMouseButtonDown(0);
#endif
        }
    }
}
