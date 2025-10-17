using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class FireBullets : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform bulletParent;
    private Transform bulletSpawnPoint;
    private IObjectPool<Bullet> bulletPool;

    private void Awake()
    {
        bulletPool = new ObjectPool<Bullet>(CreateBullet, OnGetBullet, OnReleaseBullet, OnDestroyBullet, true, 10, 20);
    }

    private void OnEnable()
    {
        if (playerController != null)
        {
            playerController.OnShootBullet += PlayerController_OnShootBullet; ;
        }
    }

    private void OnDisable()
    {
        if (playerController != null)
        {
            playerController.OnShootBullet -= PlayerController_OnShootBullet;
        }
    }
    private void PlayerController_OnShootBullet(object sender, PlayerController.OnShootBulletEventArgs e)
    {
        this.bulletSpawnPoint = e.bulletSpawnPoint;
        bulletPool.Get();
    }

    private void OnReleaseBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }

    private void OnGetBullet(Bullet bullet)
    {
        bullet.transform.SetPositionAndRotation(bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        bullet.SetBulletSpawnDirection(bulletSpawnPoint);

        bullet.gameObject.SetActive(true);
    }
    private void OnDestroyBullet(Bullet bullet)
    {
        Destroy(bullet.gameObject);
    }

    private Bullet CreateBullet()
    {
        Bullet bullet = Instantiate(bulletPrefab, bulletParent);
        bullet.SetBulletSpawnDirection(bulletSpawnPoint);
        bullet.SetPool(bulletPool);
        return bullet;
    }

    //public Vector3 GetBulletSpawnPoint() => bulletSpawnPoint.position;
}
