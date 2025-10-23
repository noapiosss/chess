using System.Collections.Generic;

namespace Backend.Figures;

public abstract class Figure
{
    public char Sign { get; set; }
    public char Color { get; set; }
    public char OpositColor => Color == 'W' ? 'B' : 'W';
    public MoveStrategy MoveStrategy { get; set; }

    protected bool _hasMoved = false;

    public void Move()
    {
        _hasMoved = true;
    }

    public abstract IEnumerable<Position> GetPossibleMoveVectors();
    public abstract Figure Clone();
}

public enum MoveStrategy
{
    Vector,
    Custom
}

public struct Position
{
    public int X { get; set; }
    public int Y { get; set; }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}