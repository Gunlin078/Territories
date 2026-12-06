using UnityEngine;

public class Player
{
    public int Id { get; }
    public Color Color { get; }
    public int ActionPoints { get; private set; }

    public Player(int id, Color color) { Id = id; Color = color; }

    public void ResetActionPoints(int max) => ActionPoints = max;
    public void Spend(int n) => ActionPoints -= n;
}