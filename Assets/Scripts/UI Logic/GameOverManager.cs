using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Настройки сцены")]
    [Tooltip("Точное название сцены главного меню для кнопки 'В меню'")]
    [SerializeField] private string mainMenuSceneName = "MainMenu"; // Название по умолчанию

    // Этот метод мы вызовем, когда игрок умрёт
    public void ShowGameOver()
    {
        // 1. Показываем панель
        gameOverPanel.SetActive(true);

        // 2. Останавливаем время в игре (ставим на паузу)
        Time.timeScale = 0f;

        // 3. Возвращаем курсор мыши (актуально для 3D игр)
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