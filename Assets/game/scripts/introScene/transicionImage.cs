using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicionImage : MonoBehaviour
{
    [Header("Disolver")]
    public CanvasGroup disolverCanvasGroup;

    public float tiempoDisolverEntrada;

    private void Start()
    {
        DisolverEntrada();
    }

    private void DisolverEntrada()
    {
        LeanTween.alphaCanvas(disolverCanvasGroup, 0f, tiempoDisolverEntrada);
    }
}
