using UnityEngine;
using Cinemachine;
using System.Collections;

public class ArmorCinematic : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineVirtualCamera normalCam;       // Cámara normal del juego
    public CinemachineVirtualCamera transformCam;    // Cámara especial para la transformación

    [Header("Settings")]
    public float cinematicTime = 5f; // Duración de la cinemática

    private bool isCinematic = false;

    public void PlayCinematic()
    {
        if (isCinematic) return;
        StartCoroutine(CinematicSequence());
    }

    private IEnumerator CinematicSequence()
    {
        isCinematic = true;

        // Activar cámara de transformación
        transformCam.Priority = 20;
        normalCam.Priority = 10;

        // Esperar mientras dura la transformación
        yield return new WaitForSeconds(cinematicTime);

        // Volver a la cámara normal
        transformCam.Priority = 10;
        normalCam.Priority = 20;

        isCinematic = false;
    }
}
