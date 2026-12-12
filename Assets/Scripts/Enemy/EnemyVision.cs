using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    public Transform player;
    public float viewRadius = 6f;
    [Range(0, 360)] public float viewAngle = 90f;
    public LayerMask obstacleMask;

    public bool CanSeePlayer { get; private set; }

    private void Start()
    {
        player = PlayerHealth.InstanceTransform;
    }
    private void Update()
    {
        CanSeePlayer = false;
        if (player == null) return;

        Vector2 dirToPlayer = player.position - transform.position;
        if (dirToPlayer.magnitude > viewRadius) return;

        if (Vector2.Angle(transform.right, dirToPlayer) > viewAngle / 2f) return;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position, dirToPlayer.normalized, dirToPlayer.magnitude, obstacleMask);
        if (hit.collider == null) CanSeePlayer = true;
    }
}