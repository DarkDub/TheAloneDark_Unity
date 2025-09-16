using UnityEngine;
using UnityEngine.Playables; // Para controlar el Timeline
using System.Collections;

public class IntroManager : MonoBehaviour
{
    [Header("References")]
    public uiManager ui;                // Tu script de UI
    public PlayableDirector timeline;   // Timeline de la cinemática
    public GameObject player;           // Jugador para activar/desactivar

    private void Start()
    {
        // Al iniciar desactivamos el control del jugador
        if (player != null) player.SetActive(false);

        // Lanzamos la secuencia completa
        StartCoroutine(RunIntroSequence());
    }

    private IEnumerator RunIntroSequence()
    {
        // Mostrar mensaje 1
        yield return ui.ShowMessageCoroutine("El mundo te necesita..", 2f);

        // Mostrar mensaje 2
        yield return ui.ShowMessageCoroutine("Solo tú puedes cumplir esta misión…", 2f);
        yield return ui.ShowMessageCoroutine("Prepárate…..", 2f);
        
        // Aquí ya pasamos a la cinemática
        if (timeline != null)
        {
            timeline.Play();

            // Esperar a que termine la cinemática
            yield return new WaitForSeconds((float)timeline.duration);
        }

        // Después de la cinemática → activar jugador
        if (player != null) player.SetActive(true);

        // Aquí puedes activar el portal o cualquier otra cosa
        Debug.Log("Intro terminada. Gameplay iniciado.");
        TransitionManager.ChangeScene("sample");

    }
}
