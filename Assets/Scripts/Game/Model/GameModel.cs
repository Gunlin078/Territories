using System.Collections.Generic;

public class GameModel
{
    public HexGrid Grid { get; } = new();
    public List<Player> Players { get; } = new();
    public int CurrentPlayerIndex { get; set; }
    public Player CurrentPlayer => Players[CurrentPlayerIndex];

    public const int MaxActionPointsPerTurn = 3;
}