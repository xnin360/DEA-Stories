using UnityEngine;

public class PlayerHealth2D : MonoBehaviour
{
    // Убрали private и сделали public, чтобы другие скрипты (аптечка, шипы) могли читать эти значения
    public float maxHealth = 100f;
    public float currentHealth;

    private void Start()
    {
        // При старте игры здоровье становится максимальным
        currentHealth = maxHealth;
        Debug.Log("Игра началась. Здоровье: " + currentHealth);
    }

    public void TakeDamage(float amount)
    {
        // Если игрок уже мертв, не наносим урон
        if (currentHealth <= 0f) return;

        currentHealth -= amount;

        // Не даем здоровью уйти в минус
        if (currentHealth < 0f) currentHealth = 0f;

        Debug.Log("Игрок получил урон! Текущее здоровье: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Debug.Log("Игрок умер!");
            // Здесь потом можно добавить перезагрузку уровня или анимацию смерти
        }
    }

    public void Heal(float amount)
    {
        // Мертвых не лечим
        if (currentHealth <= 0f) return;

        currentHealth += amount;

        // Не даем здоровью превысить максимум
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        Debug.Log("Игрок вылечился! Текущее здоровье: " + currentHealth);
    }
}
