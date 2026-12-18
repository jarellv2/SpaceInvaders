using UnityEngine;

public class WaveManager : Singleton<WaveManager>
{
    public int CurrentWave { get; private set; } = 1;
    public int HighScore { get; private set; } = 0;

    public float baseFormationSpeed = 1.2f;
    public float baseEnemyFireInterval = 1.5f;

    public void NextWave()
    {
        CurrentWave++;
    }

    public void ResetWaves()
    {
        CurrentWave = 1;
    }

    public void UpdateHighScore(int score)
    {
        if (score > HighScore)
        {
            HighScore = score;
        }
    }

    public float GetEnemyFireInterval()
    {
        return Mathf.Max(0.45f, baseEnemyFireInterval - (CurrentWave - 1) * 0.15f);
    }

    public float GetFormationSpeed(int aliveCount, int totalCount)
    {
        return PluginManager.Instance.GetFormationSpeed(baseFormationSpeed, CurrentWave, aliveCount, totalCount);
    }
}