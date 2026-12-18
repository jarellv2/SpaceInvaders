public interface IPlayerState
{
    void Handle(PlayerController player);
}

public class PlayerStateContext
{
    public IPlayerState CurrentState { get; private set; }
    private readonly PlayerController _player;

    public PlayerStateContext(PlayerController player)
    {
        _player = player;
    }

    public void Transition(IPlayerState newState)
    {
        CurrentState = newState;
        CurrentState.Handle(_player);
    }
}