using UnityEngine;
using System;

public class DialogTrigger : MonoBehaviour
{
    public static event Action OnPlayerEnter;
    public static event Action OnPlayerExit;
    public static event Action OnInteract;

    public KeyCode interactKey = KeyCode.E;

    private bool playerInRange = false;

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            OnInteract?.Invoke();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            OnPlayerEnter?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            OnPlayerExit?.Invoke();
        }
    }
}
