using System.Runtime.InteropServices;
using UnityEngine;

public class PluginManager : Singleton<PluginManager>
{
    [DllImport("SpaceInvadersPlugin")]
    private static extern int CalculateWaveScore(int basePoints, int waveNumber);

    [DllImport("SpaceInvadersPlugin")]
    private static extern float CalculateFormationSpeed(float baseSpeed, int waveNumber, int aliveCount, int totalCount);

    public bool IsDllActive { get; private set; } = false;

    public int GetWaveScore(int basePoints, int waveNumber)
    {
        try
        {
            int result = CalculateWaveScore(basePoints, waveNumber);
            IsDllActive = true;
            return result;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("DLL score fallback: " + e.Message);
            IsDllActive = false;
            return basePoints * Mathf.Max(1, waveNumber);
        }
    }

    public float GetFormationSpeed(float baseSpeed, int waveNumber, int aliveCount, int totalCount)
    {
        try
        {
            float result = CalculateFormationSpeed(baseSpeed, waveNumber, aliveCount, totalCount);
            IsDllActive = true;
            return result;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("DLL speed fallback: " + e.Message);
            IsDllActive = false;
            float progress = totalCount > 0 ? 1f - ((float)aliveCount / totalCount) : 0f;
            return baseSpeed + (waveNumber - 1) * 0.4f + (progress * 2.5f);
        }
    }
}