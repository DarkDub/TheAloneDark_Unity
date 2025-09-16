using UnityEngine;
using UnityEngine.InputSystem;
using Cinemachine;

public class ThirdPersonFreeLook : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Asigna aquí la Cinemachine FreeLook que sigue al Player")]
    public CinemachineFreeLook freeLookCam;

    [Header("Rotation Settings")]
    [Range(0.1f, 10f)] public float sensitivityX = 1f;
    [Range(0.1f, 10f)] public float sensitivityY = 1f;
    public bool invertX = false;
    public bool invertY = false;

    [Header("Rotation Limits")]
    [Tooltip("Límites de rotación vertical (0 = suelo, 1 = cielo).")]
    [Range(0f, 1f)] public float minY = 0.15f;
    [Range(0f, 1f)] public float maxY = 0.85f;

    [Tooltip("Límites de rotación horizontal en grados (-180 a 180).")]
    public bool limitX = false;
    public float minX = -90f;
    public float maxX = 90f;

    [Header("Smoothness")]
    [Range(0f, 1f)] public float rotationSmoothness = 0.1f;

    private float currentX;
    private float currentY;
    private float xVelocity;
    private float yVelocity;

    private void Awake()
    {
        if (freeLookCam == null)
        {
            Debug.LogError("⚠️ No hay CinemachineFreeLook asignada.");
            return;
        }

        // 🔒 Bloquear y ocultar el mouse dentro de la ventana de juego
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // valores iniciales de ejes
        currentX = freeLookCam.m_XAxis.Value;
        currentY = freeLookCam.m_YAxis.Value;
    }

    private void Update()
    {
        if (freeLookCam == null) return;

        HandleRotation();
    }

    private void HandleRotation()
    {
        Vector2 look = Vector2.zero;

        // Leer movimiento del mouse directamente
        if (Mouse.current != null)
            look = Mouse.current.delta.ReadValue();

        if (look.sqrMagnitude > 0.01f)
        {
            float xInput = invertX ? -look.x : look.x;
            float yInput = invertY ? -look.y : look.y;

            // aplicar sensibilidad con deltaTime
            currentX += xInput * sensitivityX * Time.deltaTime;
            currentY += yInput * sensitivityY * Time.deltaTime;

            // 🔒 clamp vertical
            currentY = Mathf.Clamp(currentY, minY, maxY);

            // 🔒 clamp horizontal (opcional)
            if (limitX)
                currentX = Mathf.Clamp(currentX, minX, maxX);
        }

        // suavizar transición de la cámara
        float smoothX = Mathf.SmoothDamp(freeLookCam.m_XAxis.Value, currentX, ref xVelocity, rotationSmoothness);
        float smoothY = Mathf.SmoothDamp(freeLookCam.m_YAxis.Value, currentY, ref yVelocity, rotationSmoothness);

        freeLookCam.m_XAxis.Value = smoothX;
        freeLookCam.m_YAxis.Value = smoothY;
    }
}
