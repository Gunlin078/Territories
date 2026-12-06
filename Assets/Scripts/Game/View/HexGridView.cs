using UnityEngine;

public class HexGridView : MonoBehaviour
{
    private HexGrid _grid;

    public void Initialize(HexGrid grid)
    {
        _grid = grid;
        Debug.Log($"[HexGridView] Инициализирован с {grid.Count} клетками.");
        
        // СЮДА ПОЗЖЕ: логика создания визуальных клеток (HexCellView)
    }
}