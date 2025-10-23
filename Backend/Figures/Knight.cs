using System.Collections.Generic;

namespace Backend.Figures;

public class Knight : Figure
{
    public Knight(char color)
    {
        Sign = 'H';
        Color = color;
        MoveStrategy = MoveStrategy.Custom;
    }

    public override Figure Clone()
    {
        return new Knight(Color);
    }

    public override IEnumerable<Position> GetPossibleMoveVectors()
    {
        yield return new Position() { X = 2, Y = 1 };
        yield return new Position() { X = 2, Y = -1 };
        yield return new Position() { X = -2, Y = 1 };
        yield return new Position() { X = -2, Y = -1 };
        yield return new Position() { X = 1, Y = 2 };
        yield return new Position() { X = -1, Y = 2 };
        yield return new Position() { X = 1, Y = -2 };
        yield return new Position() { X = -1, Y = -2 };
    }
}