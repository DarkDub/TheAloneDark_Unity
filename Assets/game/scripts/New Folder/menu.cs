using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Botones del Menú")]
    public Button playButton;   // Arrastras aquí tu botón Play desde el Inspector

    [Header("Escena del juego")]
    public string gameSceneName = "GameScene"; // Cambia por el nombre real de tu escena del juego

    private void Start()
    {
        // Asignar función al botón
        playButton.onClick.AddListener(PlayGame);
    }

    private void PlayGame()
    {
        // Usamos tu SceneLoader para cargar con fade
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(gameSceneName);
        }
        else
        {
            Debug.LogError("⚠️ No hay SceneLoader en la escena.");
        }
    }
}
