
public class PlayerActionPhase : IState
{
    private readonly GameModel _model;
    private readonly StateMachine _fsm;
    private readonly IEventBus _bus;
    public IState Next { get; set; }

    public PlayerActionPhase(GameModel model, StateMachine fsm, IEventBus bus)
    { _model = model; _fsm = fsm; _bus = bus; }

    public void Enter()
    {
        _bus.Publish(new PlayerActionPhaseStartedEvent(_model.CurrentPlayer));
        // Игрок сам вызывает модель/команды и потом TurnManager.EndCurrentTurn()
    }
    public void Exit() { }
}