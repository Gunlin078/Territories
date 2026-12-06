using System.Collections.Generic;

public class HexGrid
{
    public int Count => _cells.Count;
    private readonly Dictionary<HexCoord, HexCell> _cells = new();

    public IEnumerable<HexCell> Cells => _cells.Values;
    public HexCell Get(HexCoord c) => _cells.TryGetValue(c, out var cell) ? cell : null;

    public HexCell Create(HexCoord c)
    {
        if (_cells.ContainsKey(c)) return _cells[c];
        var cell = new HexCell(c);
        _cells[c] = cell;
        return cell;
    }
}