using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // 👈 Importante
using System.Collections;

public class PortalTeleport : MonoBehaviour
{
    [Header("Teleport Settings")]
    public Transform teleportTarget;    // Si no usas escenas nuevas, el portal lleva aquí
    public float delayBeforeFade = 2f;  // Tiempo del VFX antes del fade

    [Header("Fade Settings")]
    public Image fadeImage;
    public float fadeDuration = 1f;

    [Header("VFX Settings")]
    public GameObject portalVFX;
    public AudioSource portalSound;

    [Header("Scene Settings")]
    public string targetSceneName; // 👈 Nombre de la escena a cargar

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(TeleportSequence(other.gameObject));
        }
    }

    private IEnumerator TeleportSequence(GameObject player)
    {
        // 1. Activa el VFX y sonido
        if (portalVFX != null)
        {
            portalVFX.SetActive(true);

            if (portalSound != null)
                portalSound.Play();

            yield return new WaitForSeconds(delayBeforeFade);
        }

        // 2. Fade-Out
        yield return StartCoroutine(Fade(0f, 1f));
        if (portalSound) portalSound.Stop();

        // 3. Si hay nombre de escena definido → carga esa escena
        if (!string.IsNullOrEmpty(targetSceneName))
        {
            SceneLoader.Instance.LoadScene(targetSceneName);

            yield break; // 👈 Termina aquí, no sigue al teletransportar
        }

        // 3b. Si NO hay escena → hace teletransporte normal
        if (teleportTarget != null)
            player.transform.position = teleportTarget.position;

        // 4. Fade-In (solo si no cambias de escena)
        yield return StartCoroutine(Fade(1f, 0f));

        // 5. Desactiva el VFX
        if (portalVFX != null)
            portalVFX.SetActive(false);
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        fadeImage.gameObject.SetActive(true);
        Color color = fadeImage.color;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            fadeImage.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        fadeImage.color = new Color(color.r, color.g, color.b, endAlpha);

        if (endAlpha == 0f)
            fadeImage.gameObject.SetActive(false);
    }
}
