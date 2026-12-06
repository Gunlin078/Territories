using UnityEngine;

public class GameHudView : MonoBehaviour
{
    private GameModel _model;
    private TurnManager _turnManager;
    private IEventBus _bus;

    public void Initialize(GameModel model, TurnManager turnManager, IEventBus bus)
    {
        _model = model;
        _turnManager = turnManager;
        _bus = bus;

        // СЮДА ПОЗЖЕ: подписка на события (TurnStartedEvent и т.д.) для обновления текста на экране
    }
}