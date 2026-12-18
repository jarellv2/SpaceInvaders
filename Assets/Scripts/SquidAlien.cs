using UnityEngine;

public class SquidAlien : Alien
{
    private void Awake()
    {
        basePoints = 30;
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