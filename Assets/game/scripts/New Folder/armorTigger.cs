using UnityEngine;
using System.Collections;

public class ArmorTrigger : MonoBehaviour
{
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true;
            PopupManager manager = FindObjectOfType<PopupManager>();
            if (manager != null)
            {
                StartCoroutine(Sequence(manager));
            }
        }
    }

    private IEnumerator Sequence(PopupManager manager)
    {
        // Mostrar popup y esperar a que termine
        yield return manager.StartCoroutine(manager.ShowPopupSequence("¡Necesitas equipamiento para enfrentar al jefe!"));

        // Cuando termina el popup, empieza la animación de la armadura
        yield return manager.StartCoroutine(manager.ActivateArmor());
    }
}
