using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Medkit2D : MonoBehaviour
{
    [SerializeField] private float healAmount = 25f;

    private void Awake()
    {
        // Автоматически ставим галочку Is Trigger у коллайдера
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ищем скрипт здоровья на объекте, в который врезались
        PlayerHealth2D health = other.GetComponentInParent<PlayerHealth2D>();

        // Если это не игрок - ничего не делаем
        if (health == null) return;

        // Если у игрока полное здоровье - не тратим аптечку
        if (health.currentHealth >= health.maxHealth) return;

        // Лечим и уничтожаем аптечку
        health.Heal(healAmount);
        Destroy(gameObject);
    }
}