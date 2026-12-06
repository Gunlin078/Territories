
public class HexCell
{
    public HexCoord Coord { get; }
    public Player Owner { get; set; }         // null = ничей
    public Unit Unit { get; set; }            // максимум одно
    public Building Building { get; set; }    // максимум одно

    public bool IsEmpty => Unit == null && Building == null;

    public HexCell(HexCoord coord) { Coord = coord; }
}