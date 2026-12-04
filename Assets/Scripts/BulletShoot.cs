using UnityEngine;

public class BulletShoot : MonoBehaviour
{
    [SerializeField] private int damage = 10;

    private GameObject _shooter;

    public void SetShooter(GameObject shooter)
    {
        _shooter = shooter;
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == _shooter) return;

        PlayerHealth2D playerHealth = other.GetComponentInParent<PlayerHealth2D>();
        Enemy enemyHealth = other.GetComponentInParent<Enemy>();

        bool hitSomething = false;

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            hitSomething = true;
        }
        else if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
            hitSomething = true;
        }

        if (other.CompareTag("Wall"))
        {
            hitSomething = true;
        }

        if (hitSomething)
        {
            Destroy(gameObject);
        }
    }
}