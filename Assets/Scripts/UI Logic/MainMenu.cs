using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Настройки сцены")]
    [SerializeField] private string gameSceneName = "probnic";

    [Header("UI")]
    [SerializeField] private GameObject settingsPanel;

    public void PlayGame() => SceneManager.LoadScene(gameSceneName);

    public void QuitGame()
    {
        Debug.Log("Выход из игры");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OpenSettings() => settingsPanel?.SetActive(true);
    public void CloseSettings() => settingsPanel?.SetActive(false);
}
