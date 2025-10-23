using System.Collections.Generic;

namespace Backend.Figures;

public class King : Figure
{
    public King(char color)
    {
        Sign = 'K';
        Color = color;
        MoveStrategy = MoveStrategy.Custom;
    }

    public override Figure Clone()
    {
        return new King(Color);
    }

    public override IEnumerable<Position> GetPossibleMoveVectors()
    {
        yield return new Position() { X = -1, Y = -1 };
        yield return new Position() { X = 1, Y = 1 };
        yield return new Position() { X = 1, Y = -1 };
        yield return new Position() { X = -1, Y = 1 };

        yield return new Position() { X = 0, Y = 1 };
        yield return new Position() { X = 0, Y = -1 };
        yield return new Position() { X = 1, Y = 0 };
        yield return new Position() { X = -1, Y = 0 };
    }
}