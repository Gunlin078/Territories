
public class TurnStartPhase : IState
{
    private readonly GameModel _model;
    private readonly StateMachine _fsm;
    private readonly IEventBus _bus;
    public IState Next { get; set; }

    public TurnStartPhase(GameModel model, StateMachine fsm, IEventBus bus)
    { _model = model; _fsm = fsm; _bus = bus; }

    public void Enter()
    {
        _model.CurrentPlayer.ResetActionPoints(GameModel.MaxActionPointsPerTurn);
        _bus.Publish(new TurnStartedEvent(_model.CurrentPlayer));
        _fsm.ChangeState(Next);
    }
    public void Exit() { }
}