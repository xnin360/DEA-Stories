using UnityEngine;

public class PlayerHealth2D : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    // ДОБАВЛЕНО: Ссылка на наш скрипт меню смерти
    [SerializeField] private GameOverManager gameOverManager;

    private void Start()
    {
        currentHealth = maxHealth;
        Debug.Log("Игра началась. Здоровье: " + currentHealth);
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0f) return;

        currentHealth -= amount;

        if (currentHealth < 0f) currentHealth = 0f;

        Debug.Log("Игрок получил урон! Текущее здоровье: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Debug.Log("Игрок умер!");

            // ДОБАВЛЕНО: Вызываем меню смерти
            if (gameOverManager != null)
            {
                gameOverManager.ShowGameOver();
            }
            else
            {
                Debug.LogError("Ошибка! В инспекторе не привязан Game Over Manager!");
            }
        }
    }

    public void Heal(float amount)
    {
        if (currentHealth <= 0f) return;

        currentHealth += amount;

        if (currentHealth > maxHealth) currentHealth = maxHealth;

        Debug.Log("Игрок вылечился! Текущее здоровье: " + currentHealth);
    }
}
