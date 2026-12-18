using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Subject
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; } = 0;
    public int Lives { get; private set; } = 3;
    public bool IsGameOver { get; private set; } = false;
    public string PlayerStateName { get; private set; } = "Active";
    public string LastEvent { get; private set; } = "Init";

    public int CurrentWave => WaveManager.Instance != null ? WaveManager.Instance.CurrentWave : 1;
    public int HighScore => WaveManager.Instance != null ? WaveManager.Instance.HighScore : Score;
    public bool IsDllActive => PluginManager.Instance != null && PluginManager.Instance.IsDllActive;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.timeScale = 1f;
    }

    public void OnAlienDestroyed(int basePoints)
    {
        if (IsGameOver) return;

        int wave = WaveManager.Instance.CurrentWave;
        int awardedPoints = PluginManager.Instance.GetWaveScore(basePoints, wave);
        Score += awardedPoints;
        WaveManager.Instance.UpdateHighScore(Score);

        LastEvent = "AlienDestroyed";
        NotifyObservers();
    }

    public void OnWaveCleared()
    {
        LastEvent = "WaveCleared";
        NotifyObservers();
    }

    public void LoseLife()
    {
        if (IsGameOver) return;

        Lives--;
        if (Lives <= 0)
        {
            Lives = 0;
            IsGameOver = true;
            Time.timeScale = 0f;
        }

        LastEvent = "PlayerHit";
        NotifyObservers();
    }

    public void TriggerGameOver()
    {
        Lives = 0;
        IsGameOver = true;
        Time.timeScale = 0f;
        LastEvent = "GameOver";
        NotifyObservers();
    }

    public void UpdatePlayerState(string stateName)
    {
        PlayerStateName = stateName;
        LastEvent = "StateChanged";
        NotifyObservers();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.ResetWaves();
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}