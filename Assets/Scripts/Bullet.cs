using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    private IObjectPool<Bullet> bulletPool;
    private Rigidbody2D bulletRigidbody2D;
    private Transform bulletSpawnDirection;

    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float bulletLifetime = 2f;
    public void SetPool(IObjectPool<Bullet> pool)
    {
        bulletPool = pool;
    }

    private void Start()
    {
        bulletRigidbody2D = GetComponent<Rigidbody2D>();
        SetBulletVelocity();
    }

    private void OnEnable()
    {
        SetBulletVelocity();
        StartCoroutine(BulletLifeTimeRoutine());
    }

    private void SetBulletVelocity()
    {
        if (bulletSpawnDirection != null)
        {
            bulletRigidbody2D.velocity = bulletSpawnDirection.up * bulletSpeed;
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Asteroid>(out _))
        {
            StopAllCoroutines();
            bulletPool.Release(this);
        }
    }

    private IEnumerator BulletLifeTimeRoutine()
    {
        yield return new WaitForSeconds(bulletLifetime);
        bulletPool.Release(this);
    }
    public Transform SetBulletSpawnDirection(Transform direction) => bulletSpawnDirection = direction;
}
