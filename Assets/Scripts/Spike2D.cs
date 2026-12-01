using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Spike2D : MonoBehaviour
{
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private float damageCooldown = 1f;

    private float nextDamageTime = 0f;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < nextDamageTime) return;

        PlayerHealth2D health = other.GetComponentInParent<PlayerHealth2D>();

        if (health != null)
        {
            health.TakeDamage(damageAmount);
            nextDamageTime = Time.time + damageCooldown;
        }
    }
}