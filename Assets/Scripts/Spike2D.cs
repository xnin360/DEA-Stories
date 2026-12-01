using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Spike2D : MonoBehaviour
{
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private float damageCooldown = 1f; // ”рон будет проходить раз в 1 секунду

    private float nextDamageTime = 0f;

    private void Awake()
    {
        // Ўипы должны быть триггерами, чтобы игрок проходил сквозь них, но получал урон
        GetComponent<Collider2D>().isTrigger = true;
    }

    // OnTriggerStay2D срабатывает каждый кадр, пока игрок находитс€ внутри коллайдера шипов
    private void OnTriggerStay2D(Collider2D other)
    {
        // ѕровер€ем, прошло ли достаточно времени с последнего урона
        if (Time.time < nextDamageTime) return;

        PlayerHealth2D health = other.GetComponentInParent<PlayerHealth2D>();

        if (health != null)
        {
            // Ќаносим урон
            health.TakeDamage(damageAmount);

            // «аписываем врем€, когда можно будет нанести следующий урон
            nextDamageTime = Time.time + damageCooldown;
        }
    }
}