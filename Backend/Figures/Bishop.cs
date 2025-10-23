using System.Collections.Generic;

namespace Backend.Figures;

public class Bishop : Figure
{
    public Bishop(char color)
    {
        Sign = 'B';
        Color = color;
        MoveStrategy = MoveStrategy.Vector;
    }

    public override Figure Clone()
    {
        return new Bishop(Color);
    }

    public override IEnumerable<Position> GetPossibleMoveVectors()
    {
        yield return new Position() { X = 1, Y = 1 };
        yield return new Position() { X = 1, Y = -1 };
        yield return new Position() { X = -1, Y = 1 };
        yield return new Position() { X = -1, Y = -1 };
    }
}