using System;

public readonly struct HexCoord : IEquatable<HexCoord>
{
    public readonly int Q, R;
    public int S => -Q - R;

    public HexCoord(int q, int r) { Q = q; R = r; }

    public bool Equals(HexCoord o) => Q == o.Q && R == o.R;
    public override bool Equals(object obj) => obj is HexCoord o && Equals(o);
    public override int GetHashCode() => HashCode.Combine(Q, R);
    public override string ToString() => $"({Q},{R})";
}