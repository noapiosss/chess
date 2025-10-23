using System.Collections.Generic;

namespace Backend.Figures;

public class Rook : Figure
{
    public Rook(char color)
    {
        Sign = 'R';
        Color = color;
        MoveStrategy = MoveStrategy.Vector;
    }

    public override Figure Clone()
    {
        return new Rook(Color);
    }

    public override IEnumerable<Position> GetPossibleMoveVectors()
    {
        yield return new Position() { X = 1, Y = 0 };
        yield return new Position() { X = -1, Y = 0 };
        yield return new Position() { X = 0, Y = +1 };
        yield return new Position() { X = 0, Y = -1 };
    }
}