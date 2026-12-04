using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Патруль")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 2f;
    public float rotateSpeed = 180f;

    [Header("Стрельба (как у игрока)")]
    [SerializeField] private GameObject _bullet;
    [SerializeField] private GameObject firePoint;
    public float fireRate = 0.5f;
    public float bulletSpeed = 2.0f;

    private float _canFire;
    private int _patrolIndex = 0;
    private EnemyVision _vision;

    void Start()
    {
        _vision = GetComponent<EnemyVision>();
    }

    void Update()
    {
        if (_vision != null && _vision.CanSeePlayer)
        {
            LookAtPlayer();
            Shoot();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        Transform target = patrolPoints[_patrolIndex];
        Vector2 dir = target.position - transform.position;

        transform.position = Vector2.MoveTowards(
            transform.position, target.position, patrolSpeed * Time.deltaTime);

        RotateTowards(dir);

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
            _patrolIndex = (_patrolIndex + 1) % patrolPoints.Length;
    }

    void LookAtPlayer()
    {
        if (_vision.player == null) return;
        Vector2 dir = _vision.player.position - transform.position;
        RotateTowards(dir);
    }

    void RotateTowards(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.001f) return;
        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        float angle = Mathf.MoveTowardsAngle(
            transform.eulerAngles.z, targetAngle, rotateSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    // стрельба — точно как у вас в PlayerShoot
    void Shoot()
    {
        if (_bullet == null || firePoint == null) return;
        if (Time.time <= _canFire) return;

        float angle = firePoint.transform.eulerAngles.z;
        Rigidbody2D rb = Instantiate(_bullet, firePoint.transform.position,
            Quaternion.Euler(0, 0, angle)).GetComponent<Rigidbody2D>();
        rb.AddForce(firePoint.transform.right * bulletSpeed, ForceMode2D.Impulse);
        _canFire = Time.time + fireRate;
    }
}