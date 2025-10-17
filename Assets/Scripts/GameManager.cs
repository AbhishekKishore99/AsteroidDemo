using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using System;

public class GameManager : MonoBehaviour
{
    public event EventHandler<OnPlayerUpdateUIEventArgs> OnPlayerUpdateUI;
    public event EventHandler OnPlayerDied;

    public class OnPlayerUpdateUIEventArgs : EventArgs
    {
        public int score;
    }

    public static GameManager Instance { get; private set; }
    public PlayerController PlayerController { get; private set; }

    private PlayerController playerController;
    private int score = 0;

    [SerializeField] private AsteroidSpawner asteroidSpawner;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        playerController = FindObjectOfType<PlayerController>();
    }

    private void Start()
    {
        StartGame();
    }

    private void StartGame()
    {
        score = 0;
        OnPlayerUpdateUI?.Invoke(this, new OnPlayerUpdateUIEventArgs { score = this.score });
        if (PlayerController != null)
        {
            PlayerController.gameObject.SetActive(true);
            PlayerController.transform.position = Vector3.zero;
        }

        asteroidSpawner.SpawnAsteroids();
    }

    public void StartNewRound()
    {
        asteroidSpawner.SpawnAsteroids();
    }

    public void AddScore(int points)
    {
        score += points;
        OnPlayerUpdateUI?.Invoke(this, new OnPlayerUpdateUIEventArgs { score = this.score });
    }

    public void PlayerDied()
    {
        if (PlayerController != null) PlayerController.gameObject.SetActive(false);
        OnPlayerDied?.Invoke(this, EventArgs.Empty);
        StartCoroutine(RestartGameRoutine());
    }

    private IEnumerator RestartGameRoutine()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }
}
