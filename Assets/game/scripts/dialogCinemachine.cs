using UnityEngine;
using Cinemachine;
using TMPro;
using System.Collections;

public class DialogCinemachine : MonoBehaviour
{
    [Header("Cinemachine Cameras")]
    public CinemachineFreeLook playerCam;
    public CinemachineVirtualCamera npcCam;

    [Header("UI")]
    public TextMeshProUGUI subtitleText;
    public GameObject subtitlePanel;
    public GameObject interactPanel;
    public Transform dialogPoint;
    public DialogUIManager uiManager;
    [Header("Timing")]
    public float cinematicDuration = 5f;
    [TextArea] public string dialogueLine = "Extraño viajero, el portal ha despertado... tu destino te llama.";
    public KeyCode interactKey = KeyCode.E;

    [Header("Audio")]
    public AudioSource uiAudioSource;
    public AudioClip popupShowSfx;
    public AudioClip popupHideSfx;
    public AudioClip interactSfx;

    [Header("Fade")]
    [Range(2f, 20f)] public float popupFadeSpeed = 10f;
    [Range(2f, 20f)] public float subtitleFadeSpeed = 10f;

    [Header("Optional: Deshabilitar durante cinemática")]
    public MonoBehaviour[] componentsToDisable;
    public GameObject direcctionObject;
    private bool playerInRange = false;
    private bool triggered = false;
    private Camera mainCam;

    // CanvasGroups
    private CanvasGroup interactCG;
    private CanvasGroup subtitleCG;

    // Coroutines
    private Coroutine interactFadeCo;
    private Coroutine subtitleFadeCo;

    private void Start()
    {
        npcCam.Priority = 5;
        playerCam.Priority = 20;

        playerCam.m_XAxis.m_MaxSpeed = 300f;
        playerCam.m_YAxis.m_MaxSpeed = 2f;

        mainCam = Camera.main;

        // Asegurarse de que cada panel tenga CanvasGroup
        SetupCanvasGroup(interactPanel, ref interactCG);
        SetupCanvasGroup(subtitlePanel, ref subtitleCG);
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
            if (interactPanel && dialogPoint && mainCam)
            {
                Vector3 screenPos = mainCam.WorldToScreenPoint(dialogPoint.position);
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
                StartCoroutine(PlayCinematic());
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

    private IEnumerator PlayCinematic()
    {
        triggered = true;

        if (uiAudioSource && interactSfx) uiAudioSource.PlayOneShot(interactSfx);

        HideInteractPopup();
        SetComponentsEnabled(false);

        npcCam.Priority = 20;
        playerCam.Priority = 10;

        if (uiManager != null)
        {
            uiManager.ShowSubtitle(dialogueLine);
        }
        else if (subtitleText != null)
        {
            // Fallback si no hay UI Manager
            subtitleText.text = dialogueLine;
        }
        yield return FadePanel(subtitlePanel, subtitleCG, 1f, subtitleFadeSpeed);

        yield return new WaitForSeconds(cinematicDuration);

        yield return FadePanel(subtitlePanel, subtitleCG, 0f, subtitleFadeSpeed);

        npcCam.Priority = 5;
        playerCam.Priority = 20;

        SetComponentsEnabled(true);

        triggered = false;

        if (playerInRange) ShowInteractPopup();

        // 🔹 Aquí activas el objeto de la escena
        if (direcctionObject != null)
        {
            direcctionObject.SetActive(true);
            Debug.Log("direccion activada en la escena");
        }

        Debug.Log("Misión activada: Ve al portal");
    }

    // ====== UI / FADES ======
    private void ShowInteractPopup()
    {
        if (!interactPanel) return;
        if (!interactPanel.activeSelf) interactPanel.SetActive(true);
        if (uiAudioSource && popupShowSfx) uiAudioSource.PlayOneShot(popupShowSfx);
        StartFade(interactPanel, interactCG, 1f, popupFadeSpeed, ref interactFadeCo);
    }

    private void HideInteractPopup()
    {
        if (!interactPanel) return;
        if (uiAudioSource && popupHideSfx) uiAudioSource.PlayOneShot(popupHideSfx);
        StartFade(interactPanel, interactCG, 0f, popupFadeSpeed, ref interactFadeCo, true);
    }

    private void StartFade(GameObject panel, CanvasGroup cg, float target, float speed, ref Coroutine co, bool deactivateOnEnd = false)
    {
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(FadePanel(panel, cg, target, speed, deactivateOnEnd));
    }

    private IEnumerator FadePanel(GameObject panel, CanvasGroup cg, float targetAlpha, float speed, bool deactivateOnEnd = false)
    {
        if (!panel) yield break;

        // Asegurarse de que el CanvasGroup exista
        if (cg == null)
        {
            cg = panel.GetComponent<CanvasGroup>();
            if (!cg) cg = panel.AddComponent<CanvasGroup>();
        }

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

    private void SetComponentsEnabled(bool enabled)
    {
        if (componentsToDisable == null) return;
        foreach (var comp in componentsToDisable)
        {
            if (comp != null) comp.enabled = enabled;
        }
    }
}
