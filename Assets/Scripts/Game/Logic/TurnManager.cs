
public class TurnManager
{
    private readonly GameModel _model;
    private readonly StateMachine _fsm = new();
    public IState CurrentPhase => _fsm.Current;

    private readonly TurnStartPhase _start;
    private readonly PlayerActionPhase _action;
    private readonly TurnEndPhase _end;

    public TurnManager(GameModel model, IEventBus bus)
    {
        _model = model;
        _start  = new TurnStartPhase(model, _fsm, bus);
        _action = new PlayerActionPhase(model, _fsm, bus);
        _end    = new TurnEndPhase(model, _fsm, bus);

        _start.Next = _action;
        _action.Next = _end;
        _end.NextStart = _start;
    }

    public void Begin() => _fsm.ChangeState(_start);

    // Вызывается извне (UI/ввод), когда игрок закончил действия
    public void EndCurrentTurn() => _fsm.ChangeState(_end);
}