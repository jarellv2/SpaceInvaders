using UnityEngine;

public class PlayerActiveState : MonoBehaviour, IPlayerState
{
    public void Handle(PlayerController player)
    {
        player.CanMove = true;
        player.CanShoot = true;
        player.IsInvulnerable = false;
        player.SetColor(Color.green);
        GameManager.Instance?.UpdatePlayerState("Active");
    }
}