using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    private float targetFill = 1f;

    void Update()
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = targetFill;
        }
    }

    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        targetFill = Mathf.Clamp01(currentHealth / maxHealth);
    }
}
