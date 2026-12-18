using UnityEngine;

public abstract class Alien : MonoBehaviour
{
    public int basePoints = 10;
    public bool IsAlive { get; protected set; } = true;

    public abstract void OnDestroyed();
}