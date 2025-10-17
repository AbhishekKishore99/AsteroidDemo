using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class MainGameUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text gameOverText;
    private void Start()
    {
        GameManager.Instance.OnPlayerUpdateUI += Instance_OnPlayerUpdateUI;
        GameManager.Instance.OnPlayerDied += Instance_OnPlayerDied;
    }

    private void Instance_OnPlayerDied(object sender, System.EventArgs e)
    {
        gameOverText.gameObject.SetActive(true);
    }

    private void Instance_OnPlayerUpdateUI(object sender, GameManager.OnPlayerUpdateUIEventArgs e)
    {
       UpdateScoreUI(e.score);
    }

    private void UpdateScoreUI(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + score;
        }
    }
}
