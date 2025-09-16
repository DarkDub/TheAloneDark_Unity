using UnityEngine;

public class PortalStoneEffect : MonoBehaviour
{
    [Header("Stone Settings")]
    public Transform[] stones; // Piedras a animar
    public float floatHeight = 0.5f; // Altura de levitación
    public float floatSpeed = 2f;    // Velocidad de subir/bajar
    public float rotationSpeed = 30f; // Velocidad de rotación en círculo

    [Header("Activation")]
    public Transform portalCenter;   // Centro del portal
    public float orbitRadius = 2f;   // Radio del giro alrededor del portal
    private bool activated = false;

    private Vector3[] initialPositions;

    void Start()
    {
        // Guardamos las posiciones originales
        initialPositions = new Vector3[stones.Length];
        for (int i = 0; i < stones.Length; i++)
        {
            initialPositions[i] = stones[i].position;
        }
    }

    void Update()
    {
        if (activated)
        {
            AnimateStones();
        }
    }

    void AnimateStones()
    {
        for (int i = 0; i < stones.Length; i++)
        {
            Transform stone = stones[i];

            // Movimiento de levitación (sube y baja)
            float newY = Mathf.Sin(Time.time * floatSpeed + i) * floatHeight;

            // Movimiento circular alrededor del portal
            float angle = Time.time * rotationSpeed + (i * (360f / stones.Length));
            Vector3 orbitPos = portalCenter.position + new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad) * orbitRadius,
                newY,
                Mathf.Sin(angle * Mathf.Deg2Rad) * orbitRadius
            );

            stone.position = orbitPos;
        }
    }

    // Cuando el jugador entra en el área del portal
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            activated = true;
        }
    }

    // Opcional: si quieres que se detengan al salir
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            activated = false;

            // Vuelven a su posición original
            for (int i = 0; i < stones.Length; i++)
            {
                stones[i].position = initialPositions[i];
            }
        }
    }
}
