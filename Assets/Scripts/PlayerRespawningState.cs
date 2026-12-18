using System.Collections;
using UnityEngine;

public class PlayerRespawningState : MonoBehaviour, IPlayerState
{
    public void Handle(PlayerController player)
    {
        player.transform.position = new Vector3(0f, -4.0f, 0f);
        player.CanMove = true;
        player.CanShoot = false;
        player.IsInvulnerable = true;
        player.SetColor(Color.cyan);
        GameManager.Instance?.UpdatePlayerState("Respawning");

        StopAllCoroutines();
        StartCoroutine(FinishRespawn(player));
    }

    private IEnumerator FinishRespawn(PlayerController player)
    {
        yield return new WaitForSeconds(1.5f);
        if (GameManager.Instance != null && !GameManager.Instance.IsGameOver)
        {
            player.EnterActiveState();
        }
    }
}