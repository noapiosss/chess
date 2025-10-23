using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

using Server.Figures;

namespace Server;

public class ChessGame
{
    public const int Size = 8;
    public Figure[][] Board { get; set; }
    public bool IsWhiteTurn { get; set; } = true;
    public Figure SelectedFigure { get; set; }
    public Position? SelectedFigurePosition { get; set; }
    public char Turn { get; set; } = 'W';
    public (Figure, char) PreviousTurn { get; set; } = (null, ' ');
    private bool _isListening = true;

    public ChessGame()
    {
        Board = new Figure[Size][];
        for (int i = 0; i < Size; i++)
        {
            Board[i] = new Figure[Size];
        }

        Board[0][0] = new Rook('B');
        Board[1][0] = new Knight('B');
        Board[2][0] = new Bishop('B');
        Board[3][0] = new Queen('B');
        Board[4][0] = new King('B');
        Board[5][0] = new Bishop('B');
        Board[6][0] = new Knight('B');
        Board[7][0] = new Rook('B');

        for (int i = 0; i < Size; i++)
        {
            Board[i][1] = new Pawn('B');
            Board[i][6] = new Pawn('W');
        }

        Board[0][7] = new Rook('W');
        Board[1][7] = new Knight('W');
        Board[2][7] = new Bishop('W');
        Board[3][7] = new Queen('W');
        Board[4][7] = new King('W');
        Board[5][7] = new Bishop('W');
        Board[6][7] = new Knight('W');
        Board[7][7] = new Rook('W');
    }

    public void StartGame()
    {
        var listener = new TcpListener(IPAddress.Any, 9000);
        listener.Start();
        Console.WriteLine("Waiting for connection...");

        var client = listener.AcceptTcpClient();
        Console.WriteLine("Client connected!");
        var stream = client.GetStream();

        Console.Clear();
        ResetBackground();

        while (true)
        {
            while (_isListening)
            {
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string opnentMove = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                Board[opnentMove[2] - '0'][opnentMove[3] - '0'] = Board[opnentMove[0] - '0'][opnentMove[1] - '0'];
                Board[opnentMove[0] - '0'][opnentMove[1] - '0'] = null;

                Draw(opnentMove[2] - '0', opnentMove[3] - '0');
                Draw(opnentMove[0] - '0', opnentMove[1] - '0');

                Turn = Turn == 'W' ? 'B' : 'W';

                _isListening = false;
            }

            Console.Title = IsCheck(Board, Turn) ? "Check" : "Game";
            if (IsCheckmate(Board, Turn))
            {
                Console.Title = $"{Turn} is lose";
                Console.ReadKey();
                Environment.Exit(0);
            }

            var (left, top) = Console.GetCursorPosition();

            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.UpArrow:

                    if (top > 0)
                    {
                        Console.SetCursorPosition(left, top - 1);
                    }
                    break;

                case ConsoleKey.DownArrow:

                    if (top < Size - 1)
                    {
                        Console.SetCursorPosition(left, top + 1);
                    }
                    break;

                case ConsoleKey.LeftArrow:

                    if (left > 0)
                    {
                        Console.SetCursorPosition(left - 1, top);
                    }
                    break;

                case ConsoleKey.RightArrow:

                    if (left < Size - 1)
                    {
                        Console.SetCursorPosition(left + 1, top);
                    }
                    break;

                case ConsoleKey.Enter:

                    if (SelectedFigure is null && Board[left][top] is not null && Board[left][top].Color == Turn)
                    {
                        SelectedFigure = Board[left][top];
                        SelectedFigurePosition = new() { X = left, Y = top };

                        var posibleMoves = GetPossibleMoves(Board, left, top, PreviousTurn);

                        if (IsCheck(Board, Turn))
                        {
                            var filteredPossibleMoves = new List<Position>();

                            foreach (var move in posibleMoves)
                            {
                                var nextBoard = GetCopyOfBoard();
                                nextBoard[move.X][move.Y] = nextBoard[SelectedFigurePosition.Value.X][SelectedFigurePosition.Value.Y];
                                nextBoard[SelectedFigurePosition.Value.X][SelectedFigurePosition.Value.Y] = null;

                                if (!IsCheck(nextBoard, Turn))
                                {
                                    filteredPossibleMoves.Add(move);
                                }
                            }

                            posibleMoves = filteredPossibleMoves;
                        }

                        if (!posibleMoves.Any())
                        {
                            SelectedFigure = null;
                            SelectedFigurePosition = null;
                            break;
                        }

                        foreach (var move in posibleMoves)
                        {
                            Draw(move.X, move.Y, ConsoleColor.Red);
                        }
                    }
                    else if (SelectedFigure is not null)
                    {
                        var posibleMoves = GetPossibleMoves(Board, SelectedFigurePosition.Value.X, SelectedFigurePosition.Value.Y, PreviousTurn);

                        if (IsCheck(Board, Turn))
                        {
                            var filteredPossibleMoves = new List<Position>();

                            foreach (var move in posibleMoves)
                            {
                                var nextBoard = GetCopyOfBoard();
                                nextBoard[move.X][move.Y] = nextBoard[SelectedFigurePosition.Value.X][SelectedFigurePosition.Value.Y];
                                nextBoard[SelectedFigurePosition.Value.X][SelectedFigurePosition.Value.Y] = null;

                                if (!IsCheck(nextBoard, Turn))
                                {
                                    filteredPossibleMoves.Add(move);
                                }
                            }

                            posibleMoves = filteredPossibleMoves;
                        }

                        if (left == SelectedFigurePosition.Value.X && top == SelectedFigurePosition.Value.Y)
                        {
                            SelectedFigure = null;
                            SelectedFigurePosition = null;
                            ResetBackground();
                        }
                        else if (posibleMoves.Any(p => p.X == left && p.Y == top))
                        {
                            SelectedFigure.Move();

                            if (SelectedFigure is Pawn &&
                                (SelectedFigure.Color == 'W' && top == 0 ||
                                 SelectedFigure.Color == 'B' && top == Size - 1))
                            {
                                SelectedFigure = new Queen(SelectedFigure.Color);
                            }

                            Board[left][top] = SelectedFigure;
                            Draw(left, top);

                            Board[SelectedFigurePosition.Value.X][SelectedFigurePosition.Value.Y] = null;
                            Draw(SelectedFigurePosition.Value.X, SelectedFigurePosition.Value.Y);

                            string myMove = $"{SelectedFigurePosition.Value.X}{SelectedFigurePosition.Value.Y}{left}{top}";

                            PreviousTurn = (SelectedFigure, Turn);
                            SelectedFigure = null;
                            SelectedFigurePosition = null;
                            Turn = Turn == 'W' ? 'B' : 'W';
                            ResetBackground();


                            byte[] data = Encoding.UTF8.GetBytes(myMove);
                            stream.Write(data, 0, data.Length);
                            _isListening = true;
                        }
                    }


                    Console.SetCursorPosition(left, top);

                    break;

                case ConsoleKey.Escape:
                    return;
            }
        }
    }

    private static IEnumerable<Position> GetPossibleMoves(Figure[][] board, int x, int y, (Figure, char) previousTurn = default)
    {
        var figure = board[x][y];

        if (figure.MoveStrategy == MoveStrategy.Vector)
        {
            foreach (var direction in figure.GetPossibleMoveVectors())
            {
                for (int i = 1; IsInside(board, x + i * direction.X, y + i * direction.Y); ++i)
                {
                    if (board[x + i * direction.X][y + i * direction.Y]?.Color == figure.Color)
                    {
                        break;
                    }

                    yield return new Position() { X = x + i * direction.X, Y = y + i * direction.Y };

                    if (board[x + i * direction.X][y + i * direction.Y]?.Color == figure.OpositColor)
                    {
                        break;
                    }
                }
            }
        }
        else if (figure.MoveStrategy == MoveStrategy.Custom)
        {
            if (figure is Pawn pawn)
            {
                foreach (var position in figure.GetPossibleMoveVectors())
                {
                    int dx = x + position.X;
                    int dy = y + position.Y;

                    if (IsInside(board, dx, dy) && board[dx][dy] is null)
                    {
                        yield return new Position() { X = dx, Y = dy };
                    }
                }

                foreach (var position in pawn.GetPossibleAttactVectors())
                {
                    int dx = x + position.X;
                    int dy = y + position.Y;

                    if (IsInside(board, dx, dy) && board[dx][dy]?.Color == figure.OpositColor)
                    {
                        yield return new Position() { X = dx, Y = dy };
                    }
                }
            }
            else
            {
                foreach (var position in figure.GetPossibleMoveVectors())
                {
                    int dx = x + position.X;
                    int dy = y + position.Y;

                    if (IsInside(board, dx, dy) && board[dx][dy]?.Color != figure.Color)
                    {
                        yield return new Position() { X = dx, Y = dy };
                    }
                }
            }
        }
    }

    private static bool IsCheck(Figure[][] board, char turn)
    {
        var kingPosition = GetKingPosition(board, turn);
        var enemyColor = turn == 'W' ? 'B' : 'W';
        var enemyPossibleMoves = new List<Position>();

        for (int i = 0; i < Size; ++i)
        {
            for (int j = 0; j < Size; ++j)
            {
                if (board[i][j]?.Color == enemyColor)
                {
                    enemyPossibleMoves.AddRange(GetPossibleMoves(board, i, j));
                }
            }
        }

        return enemyPossibleMoves.Any(m => m.X == kingPosition.X && m.Y == kingPosition.Y);
    }

    private bool IsCheckmate(Figure[][] board, char turn)
    {
        var allPlayerFigurePosition = new List<Position>();
        for (int i = 0; i < Size; ++i)
        {
            for (int j = 0; j < Size; ++j)
            {
                if (board[i][j]?.Color == turn)
                {
                    allPlayerFigurePosition.Add(new Position() { X = i, Y = j });
                }
            }
        }

        foreach (var figurePosition in allPlayerFigurePosition)
        {
            var possibleFigureMoves = GetPossibleMoves(board, figurePosition.X, figurePosition.Y);

            foreach (var posibleMove in possibleFigureMoves)
            {
                var nextBoard = GetCopyOfBoard();
                nextBoard[posibleMove.X][posibleMove.Y] = nextBoard[figurePosition.X][figurePosition.Y];
                nextBoard[figurePosition.X][figurePosition.Y] = null;

                if (!IsCheck(nextBoard, Turn))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static Position GetKingPosition(Figure[][] board, char color)
    {
        for (int i = 0; i < Size; ++i)
        {
            for (int j = 0; j < Size; ++j)
            {
                if (board[i][j] is King && board[i][j].Color == color)
                {
                    return new Position() { X = i, Y = j };
                }
            }
        }

        return new Position() { X = 0, Y = 0 };
    }

    private Figure[][] GetCopyOfBoard()
    {
        var copy = new Figure[Size][];
        for (int i = 0; i < Size; ++i)
        {
            copy[i] = new Figure[Size];
            for (int j = 0; j < Size; ++j)
            {
                copy[i][j] = Board[i][j]?.Clone();
            }
        }

        return copy;
    }

    private static bool IsInside(Figure[][] board, int x, int y)
    {
        return x >= 0 && x < board.Length && y >= 0 && y < board.Length;
    }

    private void Draw(int x, int y, ConsoleColor? fgColor = null)
    {
        var figure = Board[x][y];

        Console.SetCursorPosition(x, y);
        Console.BackgroundColor = fgColor.HasValue
            ? fgColor.Value
            : (x + y) % 2 == 0 ? ConsoleColor.Gray : ConsoleColor.DarkYellow;

        if (figure is null)
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Write(' ');
            return;
        }


        Console.ForegroundColor = figure.Color == 'W' ? ConsoleColor.White : ConsoleColor.Black;
        Console.Write(figure.Sign);
    }

    private void ResetBackground()
    {
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                Console.BackgroundColor = (i + j) % 2 == 0 ? ConsoleColor.Gray : ConsoleColor.DarkYellow;
                Console.SetCursorPosition(i, j);
                if (Board[i][j] is null)
                {
                    Console.Write(' ');
                    continue;
                }

                Console.ForegroundColor = Board[i][j].Color == 'W' ? ConsoleColor.White : ConsoleColor.Black;
                Console.WriteLine(Board[i][j].Sign);
            }
        }
    }
}