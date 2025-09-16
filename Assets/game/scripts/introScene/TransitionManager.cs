using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class TransitionManager : MonoBehaviour
{
    public Image fadeImage;            // Imagen negra en un Canvas
    public float fadeDuration = 2f;    // Duración del fade

    private static TransitionManager instance;

    void Awake()
    {
        // Singleton (no se destruye al cambiar de escena)
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // Asegurarnos que la pantalla arranque transparente
            if (fadeImage != null)
            {
                Color c = fadeImage.color;
                c.a = 0;
                fadeImage.color = c;
                fadeImage.gameObject.SetActive(false);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Llamar esta función para cambiar de escena con transición
    /// </summary>
    public static void ChangeScene(string sceneName)
    {
        if (instance != null)
        {
            instance.StartCoroutine(instance.FadeAndLoad(sceneName));
        }
        else
        {
            Debug.LogError("No existe TransitionManager en la escena.");
        }
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        // Activar panel si está apagado
        if (!fadeImage.gameObject.activeSelf)
            fadeImage.gameObject.SetActive(true);

        // Fade Out
        yield return StartCoroutine(Fade(1));

        // Cargar nueva escena
        yield return SceneManager.LoadSceneAsync(sceneName);

        // Fade In
        yield return StartCoroutine(Fade(0));

        // Desactivar panel después de terminar
        fadeImage.gameObject.SetActive(false);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        Color c = fadeImage.color;
        float startAlpha = c.a;
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(startAlpha, targetAlpha, t / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        // Asegurar valor final exacto
        c.a = targetAlpha;
        fadeImage.color = c;
    }
}
