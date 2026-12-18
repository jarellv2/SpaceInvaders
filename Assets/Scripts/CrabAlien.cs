using UnityEngine;

public class CrabAlien : Alien
{
    private void Awake()
    {
        basePoints = 20;
    }

    public override void OnDestroyed()
    {
        if (!IsAlive) return;
        IsAlive = false;
        gameObject.SetActive(false);
        GameManager.Instance?.OnAlienDestroyed(basePoints);
        Destroy(gameObject);
    }
}