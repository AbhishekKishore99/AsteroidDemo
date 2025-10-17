using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;

public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField] private Asteroid[] smallAsteroidObjects;
    [SerializeField] private Asteroid[] mediumAsteroidObjects;
    [SerializeField] private Asteroid[] largeAsteroidObjects;
    [SerializeField] private int minAsteroidsToSpawn = 3, maxAsteroidsToSpawn = 6;
    [SerializeField] private float asteroidDistanceFromPlayer = 2f;

    private Dictionary<AsteroidSize, IObjectPool<Asteroid>> asteroidPool = new();
    private List<Asteroid> asteroidList = new();
    private Transform objectTransform;
    private int SpawnCount => UnityEngine.Random.Range(minAsteroidsToSpawn, maxAsteroidsToSpawn);

    Camera mainCamera => Camera.main;
    Vector3 ScreenBottomLeft => mainCamera.ViewportToWorldPoint(Vector3.zero);
    Vector3 ScreenTopRight => mainCamera.ViewportToWorldPoint(Vector3.one);


    private void Awake()
    {
        objectTransform = this.transform;
    }

    public void SpawnAsteroids()
    {
        asteroidList.Clear();
        IObjectPool<Asteroid> pool = GetPool(AsteroidSize.Large);
        for (int i = 0; i < SpawnCount; i++)
        {
            Asteroid asteroid = pool.Get();
            if (!asteroid) continue;
            Vector3 spawnPoint = GetRandomSpawnPoint();
            asteroid.SetAsteroid(this, spawnPoint);
            asteroidList.Add(asteroid);
        }
    }
    public void DestroyAsteroid(Asteroid asteroid, Vector3 position)
    {
        GameManager.Instance.AddScore(asteroid.AsteroidScorePoints);
        SplitAsteroid(asteroid);
        ReleaseAsteroidToPool(asteroid);
        if (asteroidList.Count == 0)
        {
            GameManager.Instance.StartNewRound();
        }
    }

    [ContextMenu("Destroy All Asteroids")]
    void DestroyAllAsteroids()
    {
        List<Asteroid> asteroids = asteroidList.ToList();
        foreach (Asteroid asteroid in asteroids)
        {
            DestroyAsteroid(asteroid, asteroid.transform.position);
        }
    }


    IObjectPool<Asteroid> GetPool(AsteroidSize size)
    {
        if (asteroidPool.TryGetValue(size, out IObjectPool<Asteroid> pool)) return pool;

        pool = new ObjectPool<Asteroid>(() => InstantiateAsteroid(size), OnTakeAsteroidFromPool, OnReturnAsteroidToPool, OnDestroyAsteroid, collectionCheck: true, 20, 100);
        asteroidPool.Add(size, pool);
        return pool;
    }

    Vector3 GetRandomSpawnPoint()
    {
        Vector3 playerPosition = Vector3.zero;
        if (GameManager.Instance.PlayerController != null)
        {
            playerPosition = GameManager.Instance.PlayerController.transform.position;
        }

        Vector3 spawnPoint;
        do
        {
            spawnPoint = GetRandomVisiblePosition();
        }while (Vector3.Distance(spawnPoint, playerPosition) < asteroidDistanceFromPlayer);

        return spawnPoint;
    }

    void SplitAsteroid(Asteroid asteroid)
    {
        if (asteroid.AsteriodObject.asteroidSize == AsteroidSize.Small) return;
        IObjectPool<Asteroid> pool = GetPool(asteroid.AsteriodObject.asteroidSize - 1);
        for (int i = 0; i < 2; i++)
        {
            Asteroid newAsteroid = pool.Get();
            if (!newAsteroid) continue;

            newAsteroid.SetAsteroid(this, asteroid.transform.position);
            asteroidList.Add(newAsteroid);
        }
    }

    void ReleaseAsteroidToPool(Asteroid asteroid)
    {
        asteroid.gameObject.SetActive(false);
        int index = asteroidList.IndexOf(asteroid);
        asteroidList.RemoveAt(index);
        GetPool(asteroid.AsteriodObject.asteroidSize).Release(asteroid);
    }

    Asteroid InstantiateAsteroid(AsteroidSize size)
    {
        Asteroid prefab = GetRandomPrefab(size);
        if (!prefab)
        {
            return null;
        }
        Asteroid asteroid = Instantiate(prefab, objectTransform);
        asteroid.gameObject.SetActive(false);
        return asteroid;
    }

    void OnTakeAsteroidFromPool(Asteroid asteroid)
    {
    }

    void OnReturnAsteroidToPool(Asteroid asteroid)
    {
        asteroid.gameObject.SetActive(false);
    }

    void OnDestroyAsteroid(Asteroid asteroid)
    {
        Destroy(asteroid);
    }

    Asteroid GetRandomPrefab(AsteroidSize size)
    {
        return size switch
        {
            AsteroidSize.Small => smallAsteroidObjects[UnityEngine.Random.Range(0, smallAsteroidObjects.Length)],
            AsteroidSize.Medium => mediumAsteroidObjects[UnityEngine.Random.Range(0, mediumAsteroidObjects.Length)],
            AsteroidSize.Large => largeAsteroidObjects[UnityEngine.Random.Range(0, largeAsteroidObjects.Length)],
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public Vector3 GetRandomVisiblePosition()
    {
        float x = UnityEngine.Random.Range(ScreenBottomLeft.x, ScreenTopRight.x);
        float y = UnityEngine.Random.Range(ScreenBottomLeft.y, ScreenTopRight.y);
        return new Vector3(x, y, 0f);
    }


}
