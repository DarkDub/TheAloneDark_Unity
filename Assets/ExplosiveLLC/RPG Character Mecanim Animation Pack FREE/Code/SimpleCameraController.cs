using UnityEngine;

public class SimpleCameraController : MonoBehaviour
{
    public Transform target;   // El jugador
    public float distance = 5f; // Distancia de la cámara al jugador
    public float sensitivity = 2f; // Sensibilidad del mouse
    public float smoothSpeed = 10f; // Suavidad del movimiento

    private float rotationX;
    private float rotationY;

    void Start()
    {
        // Bloquea el cursor en el centro del juego y lo esconde
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Rotación con el mouse
        rotationX += Input.GetAxis("Mouse X") * sensitivity;
        rotationY -= Input.GetAxis("Mouse Y") * sensitivity;
        rotationY = Mathf.Clamp(rotationY, -30f, 60f); // Limita arriba y abajo

        // Rotación suave
        Quaternion rotation = Quaternion.Euler(rotationY, rotationX, 0);
        Vector3 desiredPosition = target.position - rotation * Vector3.forward * distance;

        // Interpolación suave
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);
        transform.LookAt(target);
    }
}
