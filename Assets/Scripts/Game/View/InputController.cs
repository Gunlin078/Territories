using UnityEngine;

public class InputController : MonoBehaviour
{
    private GameModel _model;
    private TurnManager _turnManager;
    private HexGridView _gridView;

    public void Initialize(GameModel model, TurnManager turnManager, HexGridView gridView)
    {
        _model = model;
        _turnManager = turnManager;
        _gridView = gridView;
        
        // СЮДА ПОЗЖЕ: логика кликов мышью и raycast'а по гексам
    }
}