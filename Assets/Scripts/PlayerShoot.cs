using System.Collections;
using System.Collections.Generic;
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

    void Update()
    {
        if (Time.time > _canFire && Mouse.current.leftButton.isPressed)
        {
            float angle = firePoint.transform.eulerAngles.z;
            Rigidbody2D rb = Instantiate(_bullet, firePoint.transform.position, Quaternion.Euler(0, 0, angle)).GetComponent<Rigidbody2D>();
            rb.AddForce(firePoint.transform.right * bulletSpeed, ForceMode2D.Impulse);
            _canFire = Time.time + fireRate;
        }
    }
}
