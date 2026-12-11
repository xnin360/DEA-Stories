using UnityEngine;

public class PlayerHealth2D : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public HealthBar healthBar;

    [SerializeField] private GameOverManager gameOverManager;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth < 0f) currentHealth = 0f;
        healthBar.UpdateHealthBar(currentHealth, maxHealth);
        if (currentHealth <= 0f)
        {
            healthBar.UpdateHealthBar(0, 1);

            if (gameOverManager != null)
            {
                gameOverManager.ShowGameOver();
            }
        }
        
    }

    public void Heal(float amount)
    {
        if (currentHealth <= 0f) return;

        currentHealth += amount;

        if (currentHealth > maxHealth) currentHealth = maxHealth;
            
        healthBar.UpdateHealthBar(currentHealth, maxHealth);
    }
}
