using System;
using System.Collections.Generic;

namespace Backend.Figures;

public class Pawn : Figure
{
    public readonly int Direction;

    public Pawn(char color)
    {
        Sign = 'P';
        Color = color;
        MoveStrategy = MoveStrategy.Custom;

        Direction = color == 'W' ? -1 : 1;
    }

    public override Figure Clone()
    {
        return new Pawn(Color);
    }

    public override IEnumerable<Position> GetPossibleMoveVectors()
    {
        yield return new Position() { X = 0, Y = Direction };

        if (!_hasMoved)
        {
            yield return new Position() { X = 0, Y = 2 * Direction };
        }
    }

    public IEnumerable<Position> GetPossibleAttactVectors()
    {
        yield return new Position() { X = 1, Y = Direction };
        yield return new Position() { X = -1, Y = Direction };
    }
}