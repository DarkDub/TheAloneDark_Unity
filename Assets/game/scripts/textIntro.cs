using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Importante para cambiar de escena

public class textIntro : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sonidoTecla;
    public TextMeshProUGUI textoIntro;
    public Image pantallaNegra; // Imagen de transición
    public float velocidad = 0.05f;
    public string escenaSiguiente = "Nivel1"; // Pon el nombre de tu escena aquí

    private string[] mensajes = {
        "El traidor despertó la oscuridad...",
        "Un guerrero entra en las tierras oscuras...",
        "Algo no está bien. ¿Traición?"
    };

    void Start()
    {
        StartCoroutine(MostrarSecuencia());
    }

    IEnumerator MostrarSecuencia()
    {
        foreach (string mensaje in mensajes)
        {
            yield return StartCoroutine(MostrarTexto(mensaje));
            yield return new WaitForSeconds(1f);
            yield return StartCoroutine(FadeOutTexto());
        }

        // Al terminar los textos, hacer fade a negro
        yield return StartCoroutine(FadeInPantallaNegra());

        // Cargar siguiente escena
        SceneManager.LoadScene(escenaSiguiente);
    }

    IEnumerator MostrarTexto(string mensaje)
    {
        Color color = textoIntro.color;
        color.a = 1;
        textoIntro.color = color;

        textoIntro.text = "";

        foreach (char letra in mensaje)
        {
            textoIntro.text += letra;
            if (sonidoTecla != null && audioSource != null)
                audioSource.PlayOneShot(sonidoTecla, 0.7f);
            yield return new WaitForSeconds(velocidad);
        }
    }

    IEnumerator FadeOutTexto()
    {
        Color color = textoIntro.color;
        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            color.a = 1 - t;
            textoIntro.color = color;
            yield return null;
        }
    }

    IEnumerator FadeInPantallaNegra()
    {
        Color color = pantallaNegra.color;
        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            color.a = t; // De transparente a negro
            pantallaNegra.color = color;
            yield return null;
        }
    }
}
