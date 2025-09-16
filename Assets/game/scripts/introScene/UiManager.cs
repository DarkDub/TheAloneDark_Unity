using UnityEngine;
using TMPro;
using System.Collections;

public class uiManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panel;           // Panel que contiene el TextMeshPro
    public TextMeshProUGUI messageText;
    public float fadeDuration = 1f;

   

    // -------------------------------
    // Método público para mostrar texto
    // -------------------------------
    public void ShowMessage(string message, float displayTime)
    {
        StartCoroutine(FadeText(message, displayTime));
    }

    // -------------------------------
    // Método que devuelve IEnumerator para usar con "yield return"
    // -------------------------------
    public IEnumerator ShowMessageCoroutine(string message, float displayTime)
    {
        yield return FadeText(message, displayTime);
    }

    // -------------------------------
    // Fade in/out del texto
    // -------------------------------
    private IEnumerator FadeText(string message, float displayTime)
    {
        if (panel != null)
            panel.SetActive(true); // Activar panel al mostrar texto

        messageText.text = message;
        Color color = messageText.color;
        color.a = 0;
        messageText.color = color;

        // Fade in
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(0, 1, t / fadeDuration);
            messageText.color = color;
            yield return null;
        }

        // Mantener visible
        yield return new WaitForSeconds(displayTime);

        // Fade out
        t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(1, 0, t / fadeDuration);
            messageText.color = color;
            yield return null;
        }

        if (panel != null)
            panel.SetActive(false); // Desactivar panel al terminar
    }

    // -------------------------------
    // Método opcional para probar la intro
    // -------------------------------
   
}
