using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField] private HexGridView hexGridView;
    [SerializeField] private GameHudView hudView;
    [SerializeField] private InputController inputController;

    private GameModel _model;
    private TurnManager _turnManager;
    private IEventBus _bus;

    private void Start()
    {
        _bus = Services.Get<IEventBus>();

        _model = new GameModel();
        CreateTestMap(_model);

        _turnManager = new TurnManager(_model, _bus);

        hexGridView.Initialize(_model.Grid);
        inputController.Initialize(_model, _turnManager, hexGridView);
        hudView.Initialize(_model, _turnManager, _bus);

        _turnManager.Begin();
    }

    private void OnDestroy()
    {
        // отписки от шины, если что-то подписывалось снаружи
    }

    private void CreateTestMap(GameModel model)
    {
        var p1 = new Player(0, Color.red);
        var p2 = new Player(1, Color.blue);
        model.Players.Add(p1);
        model.Players.Add(p2);

        for (int q = -3; q <= 3; q++)
        for (int r = -3; r <= 3; r++)
            model.Grid.Create(new HexCoord(q, r));
    }
}