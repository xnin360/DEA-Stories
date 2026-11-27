using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Medkit2D : MonoBehaviour
{
    [SerializeField] private float healAmount = 25f;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth2D health = other.GetComponentInParent<PlayerHealth2D>();
        if (health == null) return;
        if (health.CurrentHealth >= health.MaxHealth) return;

        health.Heal(healAmount);
        Destroy(gameObject);
    }
}