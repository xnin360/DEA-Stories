using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField]
    private GameObject _bullet;
    [SerializeField] 
    private GameObject firePoint;
    private float _canFire;
    [Header("Настройки стрельбы")]
    public float fireRate = 0.05f;
    public float bulletSpeed = 2.0f;
    [Header("Звук")]
    [SerializeField] private AudioClip shootSound;
    private AudioSource _audioSource;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        if (Time.time > _canFire && Mouse.current.leftButton.isPressed)
        {
            float angle = firePoint.transform.eulerAngles.z;
            Rigidbody2D rb = Instantiate(_bullet, firePoint.transform.position, Quaternion.Euler(0, 0, angle)).GetComponent<Rigidbody2D>();
            if (_audioSource != null && shootSound != null)
            {
                _audioSource.pitch = Random.Range(0.95f, 1.05f);
                _audioSource.PlayOneShot(shootSound);
            }
            rb.AddForce(firePoint.transform.right * bulletSpeed, ForceMode2D.Impulse);
            _canFire = Time.time + fireRate;
        }
    }
}
