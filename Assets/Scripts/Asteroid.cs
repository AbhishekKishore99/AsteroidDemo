using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private AsteriodsSO asteroidSO;
    public AsteriodsSO AsteriodObject => asteroidSO;
    public int AsteroidScorePoints => asteroidSO.asteroidScorePoints;

    private AsteroidSpawner asteroidSpawner;
    private Rigidbody2D rigidbody2D;
    private Transform asteroidTransform;
    private PolygonCollider2D asteroidCollider;
    private Renderer asteroidRenderer;
    private bool isAsteroidDestroyed;

    private void Awake()
    {
        asteroidTransform = this.transform;
        rigidbody2D = GetComponent<Rigidbody2D>();
        asteroidCollider = GetComponent<PolygonCollider2D>();
        asteroidRenderer = GetComponent<Renderer>();
    }

    private void OnEnable()
    {
        DisableAsteroidComponents();
    }
    private void OnDisable()
    {
        DisableAsteroidComponents();
    }

    public void SetAsteroid(AsteroidSpawner asteroidSpawner, Vector3 position)
    {
        this.asteroidSpawner = asteroidSpawner;
        this.transform.position = position;
        isAsteroidDestroyed = false;
        EnableAndApplyForceToAsteroid();
    }

    public void OnDisableAsteroid()
    {
        asteroidCollider.enabled = false;
        asteroidRenderer.enabled = false;
        rigidbody2D.velocity = Vector2.zero;
        rigidbody2D.angularVelocity = 0f;
        gameObject.SetActive(false);
    }

    private void DisableAsteroidComponents()
    {
        asteroidCollider.enabled = false;
        asteroidRenderer.enabled = false;
        rigidbody2D.velocity = Vector2.zero;
        rigidbody2D.angularVelocity = 0f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.TryGetComponent<Bullet>(out _) && !collision.TryGetComponent<PlayerController>(out _))
        {
            return;
        }
        if (isAsteroidDestroyed) return;
        isAsteroidDestroyed = true;

        if(asteroidSpawner != null) asteroidSpawner.DestroyAsteroid(this, collision.transform.position);
    }

    private void EnableAndApplyForceToAsteroid()
    {
        gameObject.SetActive(true);
        Vector2 force = UnityEngine.Random.insideUnitCircle.normalized * GetRandomSpeed();
        rigidbody2D.velocity = Vector2.zero;
        rigidbody2D.angularVelocity = 0f;
        rigidbody2D.AddForce(force, ForceMode2D.Impulse);
        rigidbody2D.AddTorque(UnityEngine.Random.Range(asteroidSO.asteroidMinRotation, asteroidSO.asteroidMaxRotation));
        asteroidCollider.enabled = true;
        asteroidRenderer.enabled = true;
    }

    private float GetRandomSpeed() => UnityEngine.Random.Range(asteroidSO.asteroidMinSpeed, asteroidSO.asteroidMaxSpeed);
}
