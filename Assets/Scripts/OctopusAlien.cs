using UnityEngine;

public class OctopusAlien : Alien
{
    private void Awake()
    {
        basePoints = 10;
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