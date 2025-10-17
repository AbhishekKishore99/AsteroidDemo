using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rigidBody2D;

    [SerializeField] private float turnSpeed = 10f;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float maxMoveVelocity = 10f;

    private bool playerMoving;
    private bool isPlayerAlive = true;

    //Player Shooting Variables
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private float bulletFireRate = 0.25f;
    public event EventHandler<OnShootBulletEventArgs> OnShootBullet;
    public class OnShootBulletEventArgs : EventArgs
    {
        public Transform bulletSpawnPoint;
    }


    private void Start()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (rigidBody2D != null)
            HandlePlayerInput();
    }

    private void FixedUpdate()
    {
        if(playerMoving && rigidBody2D != null)
        {
            HandlePlayerMovement();
        }
    }

    private void HandlePlayerInput()
    {
        if(!isPlayerAlive) { return; }

        isPlayerMoving();
        HandlePlayerRotation();
        HandlePlayerShooting();
    }

    //Rotating
    private void HandlePlayerRotation()
    {
        float targetRotation = Input.GetAxis("Horizontal") * -turnSpeed;
        transform.Rotate(targetRotation * Time.deltaTime * transform.forward);
    }

    //Moving the player
    private void HandlePlayerMovement()
    {
        if (Input.GetKey(KeyCode.W) && isPlayerAlive)
        {
            rigidBody2D.AddForce(moveSpeed * Time.fixedDeltaTime * transform.up);
            rigidBody2D.velocity = Vector3.ClampMagnitude(rigidBody2D.velocity, maxMoveVelocity);
        }
    }

    private void HandlePlayerShooting()
    {
        if (bulletFireRate > 0)
        {
            bulletFireRate -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Space) && bulletFireRate <= 0)
        {
            OnShootBullet?.Invoke(this, new OnShootBulletEventArgs { bulletSpawnPoint = this.bulletSpawnPoint});
            bulletFireRate = 0.25f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent<Asteroid>(out _))
        {
            isPlayerAlive = false;
            GameManager.Instance.PlayerDied();
        }
    }

    private bool isPlayerMoving()
    {
        return playerMoving = Input.GetKey(KeyCode.W);
    }

}
