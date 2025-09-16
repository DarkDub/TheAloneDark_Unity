using UnityEngine;
using UnityEngine.Playables;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DoorInteractionUI : MonoBehaviour
{
    [Header("Puerta y Timeline")]
    public PlayableDirector bossDoorTimeline;
    public GameObject door;

    [Header("UI Interacción")]
    public GameObject interactPanel;
    public Transform interactPoint;
    public KeyCode interactKey = KeyCode.E;

    [Header("Fade Final Cinemática")]
    public CanvasGroup fadePanel; // Panel negro (Image con alpha)
    public Image gameLogo;        // Logo del juego como imagen
    public float fadeDuration = 2f;
    public float logoDelay = 1f;

    [Range(2f, 20f)] public float popupFadeSpeed = 10f;

    private bool playerInRange = false;
    private bool triggered = false;
    private Camera mainCam;

    private CanvasGroup interactCG;
    private Coroutine fadeCo;

    private void Start()
    {
        mainCam = Camera.main;
        SetupCanvasGroup(interactPanel, ref interactCG);

        if (fadePanel)
        {
            fadePanel.alpha = 0f;
            fadePanel.gameObject.SetActive(false);
        }

        if (gameLogo)
        {
            gameLogo.color = new Color(gameLogo.color.r, gameLogo.color.g, gameLogo.color.b, 0f);
            gameLogo.gameObject.SetActive(false);
        }
    }

    private void SetupCanvasGroup(GameObject panel, ref CanvasGroup cg)
    {
        if (!panel) return;

        cg = panel.GetComponent<CanvasGroup>();
        if (!cg) cg = panel.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        panel.SetActive(false);
    }

    private void Update()
    {
        if (playerInRange && !triggered)
        {
            if (interactPanel && interactPoint && mainCam)
            {
                Vector3 screenPos = mainCam.WorldToScreenPoint(interactPoint.position);
                bool inFront = screenPos.z > 0f;

                if (inFront)
                {
                    if (!interactPanel.activeSelf) ShowInteractPopup();
                    interactPanel.transform.position = screenPos;
                }
                else
                {
                    if (interactPanel.activeSelf) HideInteractPopup();
                }
            }

            if (Input.GetKeyDown(interactKey))
            {
                StartCoroutine(OpenDoorCinematic());
            }
        }
    }

    private IEnumerator OpenDoorCinematic()
    {
        triggered = true;
        HideInteractPopup();

        if (bossDoorTimeline != null)
            bossDoorTimeline.Play();

        // Espera hasta que termine el Timeline
        yield return new WaitForSeconds((float)bossDoorTimeline.duration);

        // Activa el fade final
        yield return StartCoroutine(FadeToBlackAndShowLogo());
    }

    private IEnumerator FadeToBlackAndShowLogo()
    {
        if (fadePanel)
        {
            fadePanel.gameObject.SetActive(true);

            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                fadePanel.alpha = Mathf.Clamp01(t / fadeDuration);
                yield return null;
            }
        }

        // Pequeña espera antes de mostrar el logo
        yield return new WaitForSeconds(logoDelay);

        if (gameLogo)
        {
            gameLogo.gameObject.SetActive(true);

            float t = 0f;
            Color c = gameLogo.color;

            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Clamp01(t / fadeDuration);
                gameLogo.color = new Color(c.r, c.g, c.b, alpha);
                yield return null;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !triggered)
        {
            playerInRange = true;
            ShowInteractPopup();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            HideInteractPopup();
        }
    }

    private void ShowInteractPopup()
    {
        if (!interactPanel) return;
        if (!interactPanel.activeSelf) interactPanel.SetActive(true);
        StartFade(interactPanel, interactCG, 1f, popupFadeSpeed, ref fadeCo);
    }

    private void HideInteractPopup()
    {
        if (!interactPanel) return;
        StartFade(interactPanel, interactCG, 0f, popupFadeSpeed, ref fadeCo, true);
    }

    private void StartFade(GameObject panel, CanvasGroup cg, float target, float speed, ref Coroutine co, bool deactivateOnEnd = false)
    {
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(FadePanel(panel, cg, target, speed, deactivateOnEnd));
    }

    private IEnumerator FadePanel(GameObject panel, CanvasGroup cg, float targetAlpha, float speed, bool deactivateOnEnd = false)
    {
        if (!panel) yield break;

        if (!cg) cg = panel.AddComponent<CanvasGroup>();
        if (!panel.activeSelf) panel.SetActive(true);

        while (!Mathf.Approximately(cg.alpha, targetAlpha))
        {
            cg.alpha = Mathf.MoveTowards(cg.alpha, targetAlpha, Time.deltaTime * speed);
            yield return null;
        }

        cg.alpha = targetAlpha;

        if (deactivateOnEnd && Mathf.Approximately(targetAlpha, 0f))
            panel.SetActive(false);
    }
}
