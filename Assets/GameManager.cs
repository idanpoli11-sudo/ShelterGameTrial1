using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Settings")]
    public float gameDuration = 60f;
    public float timeBetweenDifficultySpikes = 15f; // כל כמה שניות הקושי עולה?
    
    // המשתנה הזה יגיד לכולם פי כמה להיות מהירים
    public float difficultyMultiplier = 1f; 

    public float TimeRemaining { get; private set; }
    
    public static event Action OnGameOver;
    public static event Action OnGameWon;

    private bool isGameActive = false;
    private float nextDifficultyTime;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        TimeRemaining = gameDuration;
        nextDifficultyTime = gameDuration - timeBetweenDifficultySpikes;
        isGameActive = true;
    }

    private void Update()
    {
        if (!isGameActive) return;

        TimeRemaining -= Time.deltaTime;

        // בדיקה: האם הגיע הזמן להעלות את רמת הקושי?
        if (TimeRemaining <= nextDifficultyTime && TimeRemaining > 0)
        {
            difficultyMultiplier += 0.3f; // מעלה את המהירות ב-30%
            nextDifficultyTime -= timeBetweenDifficultySpikes;
            Debug.Log("Difficulty Increased! Multiplier is now: " + difficultyMultiplier);
        }

        if (TimeRemaining <= 0)
        {
            TimeRemaining = 0;
            isGameActive = false;
            OnGameWon?.Invoke();
        }
    }
}