    using UnityEngine;
    #if ENABLE_INPUT_SYSTEM
    using UnityEngine.InputSystem;
    #endif

    namespace RPGCharacterAnims
    {
        public class CameraController : MonoBehaviour
        {
            [Header("Target")]
            public Transform cameraTarget;       // Jugador o el objeto a seguir
            public float cameraTargetOffsetY = 1.5f;

            [Header("Camera Settings")]
            public float mouseSensitivity = 2f;  // Sensibilidad del mouse
            public float rotateSpeed = 5f;       // Velocidad de rotación
            public float height = 3.0f;          // Altura de la cámara
            public float distance = 5.0f;        // Distancia desde el jugador
            public float zoomSpeed = 2f;         // Velocidad de zoom
            public float minDistance = 2f;
            public float maxDistance = 10f;
            public float smoothing = 10f;        // Suavidad en el movimiento

            private float yaw;   // Rotación horizontal (mouse X)
            private float pitch; // Rotación vertical (mouse Y)
            private Vector3 currentVelocity;

            private void Start()
            {
                if (cameraTarget == null)
                {
                    GameObject player = GameObject.FindWithTag("Player");
                    if (player != null) cameraTarget = player.transform;
                }

                if (!cameraTarget)
                {
                    Debug.LogError("No target assigned for CameraController.");
                }

                // 🔒 Bloquear cursor
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            private void Update()
            {
                if (!cameraTarget) return;

                HandleMouseInput();
                HandleZoom();
            }

            private void LateUpdate()
            {
                if (!cameraTarget) return;
                UpdateCameraPosition();
            }

            private void HandleMouseInput()
            {
    #if ENABLE_INPUT_SYSTEM
                Vector2 mouseDelta = Mouse.current.delta.ReadValue();
                yaw += mouseDelta.x * mouseSensitivity * Time.deltaTime;
                pitch -= mouseDelta.y * mouseSensitivity * Time.deltaTime;
    #else
                yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
                pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
    #endif
                // Limitar ángulo vertical
                pitch = Mathf.Clamp(pitch, -20f, 60f);
            }

            private void HandleZoom()
            {
    #if ENABLE_INPUT_SYSTEM
                float scroll = Mouse.current.scroll.ReadValue().y;
    #else
                float scroll = Input.mouseScrollDelta.y;
    #endif
                distance -= scroll * zoomSpeed * Time.deltaTime * 100f;
                distance = Mathf.Clamp(distance, minDistance, maxDistance);
            }

            private void UpdateCameraPosition()
            {
                // Rotación de la cámara alrededor del jugador
                Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

                // Posición deseada detrás del target
                Vector3 targetPos = cameraTarget.position + Vector3.up * cameraTargetOffsetY;
                Vector3 desiredPos = targetPos - rotation * Vector3.forward * distance;

                // Movimiento suave
                transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref currentVelocity, 1f / smoothing);

                // Mirar hacia el jugador
                transform.LookAt(targetPos);
            }
        }
    }
