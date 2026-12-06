using UnityEngine;

// --- События Хода ---
public readonly struct TurnStartedEvent
{
    public readonly Player Player;
    public TurnStartedEvent(Player player) => Player = player;
}

public readonly struct TurnEndedEvent
{
    public readonly Player Player;
    public TurnEndedEvent(Player player) => Player = player;
}

public readonly struct PlayerActionPhaseStartedEvent
{
    public readonly Player Player;
    public PlayerActionPhaseStartedEvent(Player player) => Player = player;
}