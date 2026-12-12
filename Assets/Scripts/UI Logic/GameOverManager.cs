using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject healthBar;
    [SerializeField] private GameObject counter;


    [Header("Настройки сцены")]
    [Tooltip("Точное название сцены главного меню для кнопки 'В меню'")]
    [SerializeField] private string mainMenuSceneName = "MainMenu"; // Название по умолчанию

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        healthBar.SetActive(false);
        counter.SetActive(false);

        Time.timeScale = 0f;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Кнопка "Заново"
    public void RestartGame()
    {
        // Возвращаем время в норму перед перезагрузкой!
        Time.timeScale = 1f;

        // Перезагружаем ТЕКУЩУЮ сцену (её индекс берется автоматически)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Кнопка "В главное меню"
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        // Загружаем сцену, название которой указано в Инспекторе
        SceneManager.LoadScene(mainMenuSceneName);
    }
}