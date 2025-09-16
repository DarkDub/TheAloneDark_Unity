using System.Collections;
using UnityEngine;

public class Demo_Controller : MonoBehaviour
{
    [Header("Elementos de la demo (solo asigna los que quieras usar)")]
    [SerializeField] private Runestone_Controller runestoneScript;
    [SerializeField] private Portal_Controller portalSimpleScripts;
    [SerializeField] private PortalRound_Controller portalRoundScripts;
    [SerializeField] private PortalGate_Controller portalGateScript;
    [SerializeField] private Vortex_Controller vortexScript;
    [SerializeField] private Rift_Controller riftScript;

    [Header("Extras opcionales")]
    [SerializeField] private Transform camBaseTF;
    [SerializeField] private Light lightMain;
    [SerializeField] private GameObject[] SSCameras;

    private int ssCamNR, ssCamsMax;

    private void Start()
    {
        if (SSCameras != null)
            ssCamsMax = SSCameras.Length;

        if (lightMain != null)
            lightMain.intensity = 0f;

        StartCoroutine(DemoRoutine());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
    }

    private IEnumerator DemoRoutine()
    {
        // 🔹 Ejemplo: solo activa lo que tengas asignado (los demás los ignora)
        // Puedes comentar o quitar lo que no quieras que corra

        yield return new WaitForSeconds(1f);
        SafeToggle(() => runestoneScript.ToggleRuneStone(true));
        yield return new WaitForSeconds(1f);
        SafeToggle(() => portalGateScript.F_TogglePortalGate(true));
        yield return new WaitForSeconds(3f);
        if (camBaseTF != null)
            StartCoroutine(CameraRoutine());

        yield return new WaitForSeconds(2f);
        SafeToggle(() => portalRoundScripts.F_TogglePortalRound(true));

        yield return new WaitForSeconds(4f);
        SafeToggle(() => vortexScript.F_ToggleVortex(true));

        

        yield return new WaitForSeconds(7f);
        SafeToggle(() => portalSimpleScripts.TogglePortal(true));

        yield return new WaitForSeconds(9f);
        SafeToggle(() => riftScript.F_ToggleRift(true));

        yield return new WaitForSeconds(3f);
        if (lightMain != null)
            StartCoroutine(FadeLight());

        yield return new WaitForSeconds(45f);

        // --- Apagado ---
        yield return new WaitForSeconds(8f);
        SafeToggle(() => runestoneScript.ToggleRuneStone(false));

        yield return new WaitForSeconds(2f);
        SafeToggle(() => portalRoundScripts.F_TogglePortalRound(false));

        yield return new WaitForSeconds(5f);
        SafeToggle(() => vortexScript.F_ToggleVortex(false));

        

        yield return new WaitForSeconds(7f);
        SafeToggle(() => portalSimpleScripts.TogglePortal(false));

        yield return new WaitForSeconds(10f);
        SafeToggle(() => riftScript.F_ToggleRift(false));
    }

    // --- Helpers ---
    private void SafeToggle(System.Action action)
    {
        try
        {
            action?.Invoke();
        }
        catch { /* Ignora si el objeto está inactivo o no existe */ }
    }

    private IEnumerator CameraRoutine()
    {
        while (true)
        {
            camBaseTF.Rotate(Vector3.up, Time.deltaTime * -8f);
            yield return null;
        }
    }

    private IEnumerator FadeLight()
    {
        float fadeFloat = 0f;

        while (fadeFloat < 1f)
        {
            fadeFloat = Mathf.MoveTowards(fadeFloat, 1f, Time.deltaTime * 0.02f);
            if (lightMain != null)
                lightMain.intensity = fadeFloat;
            yield return new WaitForSeconds(Time.deltaTime);
        }
    }
}
