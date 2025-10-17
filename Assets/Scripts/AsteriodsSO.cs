using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AsteroidSize
{
    Small,
    Medium,
    Large
}

[CreateAssetMenu(menuName = "Create AsteroidSO", fileName = "AsteriodSO", order = 0)]
public class AsteriodsSO : ScriptableObject
{
    public AsteroidSize asteroidSize = AsteroidSize.Small;
    public float asteroidMinSpeed = 0.1f;
    public float asteroidMaxSpeed = 2f;
    public float asteroidMinRotation = 10f;
    public float asteroidMaxRotation= 50f;

    public int asteroidScorePoints = 50;
}
