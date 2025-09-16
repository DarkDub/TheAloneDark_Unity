using UnityEngine;
using TMPro;
using System.Collections;

public class PopupManager : MonoBehaviour
{
    [Header("Popup Settings")]
    public GameObject popupPanel;
    public TextMeshProUGUI popupText;
    public float displayTime = 3f;
    public float animDuration = 0.4f;

    [Header("Narrative Timing")]
    public float firstMissionDelay = 2f;
    public float narrativeDelay = 2.5f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip popupSound;
    public AudioClip transformSound;     // Sonido inicial (blast)
    public AudioClip transformLoopSound; // Loop mientras dura la transformación

    private AudioSource loopSource;      // Instancia interna para el loop

    [Header("Player")]
    public GameObject player;  // Modelo principal

    [Header("Armor Parts")]
    public GameObject[] armorParts;
    public float pieceDuration = 0.7f;
    public float pieceDelay = 0.3f;

    [Header("VFX")]
    public ParticleSystem armorVFX;        // VFX global
    public ParticleSystem partVFX;         // VFX por pieza

    [Header("VFX Config")]
    public Vector3 armorVFXScale = new Vector3(1f, 1f, 1f);
    public float armorVFXSpeed = 2f;
    public float partVFXScale = 1f;
    public float partVFXSpeed = 1f;
    public float armorVFXHeightOffset = 1f;
    public float partVFXHeightOffset = 0.5f;

    private CanvasGroup canvasGroup;
    private RectTransform rect;

    private void Awake()
    {
        if (popupPanel != null)
        {
            rect = popupPanel.GetComponent<RectTransform>();
            canvasGroup = popupPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = popupPanel.AddComponent<CanvasGroup>();
            popupPanel.SetActive(false);
        }

        foreach (GameObject part in armorParts)
            if (part != null) part.SetActive(false);
    }

    private void Start()
    {
        StartCoroutine(MissionIntroSequence());
    }

    // --------------------------
    // Popups
    // --------------------------
    public IEnumerator ShowPopupSequence(string message)
    {
        if (popupPanel != null && popupText != null)
        {
            popupText.text = message;
            popupPanel.SetActive(true);

            if (popupSound != null)
            {
                if (audioSource != null)
                    audioSource.PlayOneShot(popupSound);
                else
                    AudioSource.PlayClipAtPoint(popupSound, Camera.main.transform.position);
            }

            yield return StartCoroutine(AnimatePopup()); // espera a que termine la animación
        }
    }


    private IEnumerator AnimatePopup()
    {
        rect.localScale = Vector3.zero;
        canvasGroup.alpha = 0f;

        float t = 0f;
        while (t < animDuration)
        {
            t += Time.deltaTime;
            float progress = t / animDuration;
            rect.localScale = Vector3.one * Mathf.SmoothStep(0f, 1.1f, progress);
            canvasGroup.alpha = progress;
            yield return null;
        }

        rect.localScale = Vector3.one;
        yield return new WaitForSeconds(displayTime);

        t = 0f;
        while (t < animDuration)
        {
            t += Time.deltaTime;
            float progress = t / animDuration;
            rect.localScale = Vector3.one * (1f - progress);
            canvasGroup.alpha = 1f - progress;
            yield return null;
        }

        popupPanel.SetActive(false);
    }

    // --------------------------
    // Narrativa inicial
    // --------------------------
    private IEnumerator MissionIntroSequence()
    {
        yield return new WaitForSeconds(firstMissionDelay);

        // Espera a que termine el primer popup
        yield return StartCoroutine(ShowPopupSequence("¡Primera misión: Sobrevivir!"));




    }

    // --------------------------
    // Activar armadura con animación épica
    // --------------------------
    public IEnumerator ActivateArmor()
    {
        if (player == null)
            yield break;

        // Llamar a la cinemática (si existe en la escena)
        ArmorCinematic cinematic = FindObjectOfType<ArmorCinematic>();
        if (cinematic != null)
        {
            cinematic.PlayCinematic();
        }

        // VFX global de transformación
        ParticleSystem globalVFX = null;
        if (armorVFX != null)
        {
            Vector3 posConAltura = player.transform.position + Vector3.up * armorVFXHeightOffset;
            globalVFX = Instantiate(armorVFX, posConAltura, Quaternion.identity);
            globalVFX.loop = true;
            globalVFX.transform.localScale = armorVFXScale;

            var main = globalVFX.main;
            main.simulationSpeed = armorVFXSpeed;
            globalVFX.Play();
        }

        // 🔊 Sonido de transformación (blast inicial)
        if (transformSound != null)
        {
            if (audioSource != null)
                audioSource.PlayOneShot(transformSound);
            else
                AudioSource.PlayClipAtPoint(transformSound, Camera.main.transform.position);
        }

        // 🔊 Loop de transformación (si existe)
        if (transformLoopSound != null)
        {
            loopSource = gameObject.AddComponent<AudioSource>();
            loopSource.clip = transformLoopSound;
            loopSource.loop = true;
            loopSource.Play();
        }

        // Animación de cada pieza
        foreach (GameObject part in armorParts)
        {
            if (part == null) continue;

            Vector3 finalPos = part.transform.position;
            Vector3 startPos = finalPos + Vector3.up * 2f + Vector3.forward * 0.5f;
            part.transform.position = startPos;
            part.transform.localScale = Vector3.zero;
            part.SetActive(true);

            // VFX por pieza
            if (partVFX != null)
            {
                Vector3 posConAltura = startPos + Vector3.up * partVFXHeightOffset;
                ParticleSystem pvfx = Instantiate(partVFX, posConAltura, Quaternion.identity);
                pvfx.transform.localScale *= partVFXScale;
                var main = pvfx.main;
                main.simulationSpeed = partVFXSpeed;
                pvfx.Play();
                Destroy(pvfx.gameObject, pvfx.main.duration);
            }

            float t = 0f;
            while (t < pieceDuration)
            {
                t += Time.deltaTime;
                float progress = t / pieceDuration;
                part.transform.position = Vector3.Lerp(startPos, finalPos, Mathf.SmoothStep(0f, 1f, progress));
                part.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, Mathf.SmoothStep(0f, 1f, progress));
                part.transform.rotation = Quaternion.Euler(0, 360 * progress, 0);
                yield return null;
            }

            part.transform.position = finalPos;
            part.transform.localScale = Vector3.one;
            part.transform.rotation = Quaternion.identity;

            yield return new WaitForSeconds(pieceDelay);
        }

        // Detener VFX y loop de sonido
        if (globalVFX != null)
        {
            globalVFX.Stop();
            Destroy(globalVFX.gameObject, globalVFX.main.startLifetime.constantMax);
        }

        if (loopSource != null)
        {
            loopSource.Stop();
            Destroy(loopSource);
        }
    }
}
