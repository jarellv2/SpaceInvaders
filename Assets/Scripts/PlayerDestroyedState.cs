using System.Collections;
using UnityEngine;

public class PlayerDestroyedState : MonoBehaviour, IPlayerState
{
    public void Handle(PlayerController player)
    {
        player.CanMove = false;
        player.CanShoot = false;
        player.IsInvulnerable = true;
        player.SetColor(Color.red);
        GameManager.Instance?.UpdatePlayerState("Destroyed");
        GameManager.Instance?.LoseLife();

        StopAllCoroutines();
        if (GameManager.Instance != null && !GameManager.Instance.IsGameOver)
        {
            StartCoroutine(WaitBeforeRespawn(player));
        }
    }

    private IEnumerator WaitBeforeRespawn(PlayerController player)
    {
        yield return new WaitForSeconds(1.0f);
        if (GameManager.Instance != null && !GameManager.Instance.IsGameOver)
        {
            player.EnterRespawningState();
        }
    }
}