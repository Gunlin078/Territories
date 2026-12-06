
public class TurnEndPhase : IState
{
    private readonly GameModel _model;
    private readonly StateMachine _fsm;
    private readonly IEventBus _bus;
    public IState NextStart { get; set; }

    public TurnEndPhase(GameModel model, StateMachine fsm, IEventBus bus)
    { _model = model; _fsm = fsm; _bus = bus; }

    public void Enter()
    {
        _bus.Publish(new TurnEndedEvent(_model.CurrentPlayer));
        _model.CurrentPlayerIndex =
            (_model.CurrentPlayerIndex + 1) % _model.Players.Count;
        _fsm.ChangeState(NextStart);
    }
    public void Exit() { }
}