using UnityEngine;
using TMPro;
using System.Collections;

public class DialogUIManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI subtitleText;
    [Range(0.01f, 0.2f)]
    public float typingSpeed = 0.03f;

    private Coroutine typingCo;

    /// <summary>
    /// Muestra el texto con efecto máquina de escribir
    /// </summary>
    public void ShowSubtitle(string text)
    {
        // Detener cualquier animación anterior
        if (typingCo != null)
            StopCoroutine(typingCo);

        typingCo = StartCoroutine(TypeText(text));
    }

    /// <summary>
    /// Oculta el texto inmediatamente
    /// </summary>
    public void HideSubtitle()
    {
        if (typingCo != null)
            StopCoroutine(typingCo);

        if (subtitleText != null)
            subtitleText.text = "";
    }

    private IEnumerator TypeText(string fullText)
    {
        subtitleText.text = "";
        foreach (char c in fullText)
        {
            subtitleText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        typingCo = null;
    }
}
