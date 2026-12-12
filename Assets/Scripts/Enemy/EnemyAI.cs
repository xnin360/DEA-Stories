using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Патруль")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 5f;
    public float rotateSpeed = 270f;

    [Header("Стрельба (как у игрока)")]
    [SerializeField] private GameObject _bullet;
    [SerializeField] private GameObject firePoint;
    public float fireRate = 0.2f;
    public float bulletSpeed = 10f;
    [Header("Звук")]
    [SerializeField] private AudioClip shootSound;
    private AudioSource _audioSource;

    private float _canFire;
    private int _patrolIndex = 0;
    private EnemyVision _vision;
    private bool _isTurning = false;

    void Start()
    {
        _vision = GetComponent<EnemyVision>();
        _audioSource = GetComponent<AudioSource>();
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
            // Сначала враг идет до точки патрулирования, потом останавливается
            // После чего поворачивается в обратную сторону и повторяет цикл заново
            if (_isTurning)
                RotateBack();
            else
                Patrol();
        }
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        Transform target = patrolPoints[_patrolIndex];

        transform.position = Vector2.MoveTowards(
            transform.position, target.position, patrolSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            _patrolIndex = (_patrolIndex + 1) % patrolPoints.Length;
            _isTurning = true;
        }
    }

    void LookAtPlayer()
    {
        if (_vision.player == null) return;
        Vector2 dir = _vision.player.position - transform.position;
        RotateTowards(dir);
    }

    void RotateTowards(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.001f)
        {
            _isTurning = false;
            return;
        }
        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        float angle = Mathf.MoveTowardsAngle(
            transform.eulerAngles.z, targetAngle, rotateSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, angle);

        if (Mathf.Abs(Mathf.DeltaAngle(angle, targetAngle)) < 1f)
        {
            _isTurning = false;
        }
    }

    void Shoot()
    {
        if (_bullet == null || firePoint == null) return;
        
        if (Time.time <= _canFire) return;

        float angle = firePoint.transform.eulerAngles.z;
        if (_audioSource != null && shootSound != null)
        {
            _audioSource.pitch = Random.Range(0.95f, 1.05f);
            _audioSource.PlayOneShot(shootSound);
        }
        Rigidbody2D rb = Instantiate(_bullet, firePoint.transform.position,
            Quaternion.Euler(0, 0, angle)).GetComponent<Rigidbody2D>();
        rb.AddForce(firePoint.transform.right * bulletSpeed, ForceMode2D.Impulse);
        _canFire = Time.time + fireRate;
    }
    void RotateBack()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        Vector2 dir = patrolPoints[_patrolIndex].position - transform.position;
        RotateTowards(dir);

    }
}