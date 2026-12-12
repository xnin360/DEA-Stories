using UnityEngine;

public class BulletShoot : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private LayerMask wallLayer;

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
        if (_shooter != null && (other.gameObject == _shooter || other.transform.IsChildOf(_shooter.transform))) return;

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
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

        if (((1 << other.gameObject.layer) & wallLayer) != 0)
        {
            hitSomething = true;
        }

        if (hitSomething)
        {
            Destroy(gameObject);
        }
    }
}