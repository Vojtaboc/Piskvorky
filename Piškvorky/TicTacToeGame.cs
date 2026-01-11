using System;

namespace Piškvorky
{
    public enum Player
    {
        None = 0,
        X = 1,
        O = 2
    }

    public sealed class TicTacToeGame
    {
        public const int MinBoardSize = 3;
        public const int MaxBoardSize = 25;

        public const int MinWinLength = 3;
        public const int MaxWinLength = 5;

        public int BoardSize { get; }
        public int WinLength { get; }

        public Player CurrentPlayer { get; private set; } = Player.X;                         
        public Player Winner { get; private set; } = Player.None;

        public bool IsGameOver => Winner != Player.None || IsDraw;

        private readonly Player[,] _board;

        public TicTacToeGame(int boardSize, int winLength)                                   // Zahajuje novou hru, vytvoření gridu a gamemodu
        {
            if (boardSize < MinBoardSize || boardSize > MaxBoardSize)
                throw new ArgumentOutOfRangeException(nameof(boardSize),
                    $"velikost musí být mezi {MinBoardSize} a {MaxBoardSize}.");

            if (winLength < MinWinLength || winLength > MaxWinLength)
                throw new ArgumentOutOfRangeException(nameof(winLength),
                    $"Výhra musí být mezi {MinWinLength} a {MaxWinLength}.");

            if (boardSize < winLength)
                throw new ArgumentException("Velikost herní plochy musí být minimálně velká jako délka výhry.");
            
            BoardSize = boardSize;
            WinLength = winLength;

            _board = new Player[boardSize, boardSize];
        }

        public bool IsDraw                                                         // kontrola remízy      
        {
            get
            {
                if (Winner != Player.None)
                    return false;

                for (int row = 0; row < BoardSize; row++)
                    for (int col = 0; col < BoardSize; col++)
                        if (_board[row, col] == Player.None)
                            return false;

                return true;
            }
        }

        public Player GetCell(int row, int col) => _board[row, col];

        
        public bool TryMakeMove(int row, int col)                                   // Kontrola tahu.
        {
            if (IsGameOver)
                return false;

            if (_board[row, col] != Player.None)
                return false;

            _board[row, col] = CurrentPlayer;

            if (HasWinFromMove(row, col, CurrentPlayer))
                Winner = CurrentPlayer;

            if (Winner == Player.None)
                CurrentPlayer = CurrentPlayer == Player.X ? Player.O : Player.X;

            return true;
        }

        private bool HasWinFromMove(int row, int col, Player player)                // Kontrola výhry ve 4 směrech
        {
            
            int[] rowSteps = { 0, 1, 1, 1 };
            int[] colSteps = { 1, 0, 1, -1 };

            for (int d = 0; d < rowSteps.Length; d++)
            {
                int inRow = 1;

                inRow += CountInDirection(row, col, rowSteps[d], colSteps[d], player);
                inRow += CountInDirection(row, col, -rowSteps[d], -colSteps[d], player);

                if (inRow >= WinLength)
                    return true;
            }

            return false;
        }

        private int CountInDirection(int startRow, int startCol, int stepRow, int stepCol, Player player)           // Kolik symbolů X/O je v řadě 
                                                                                                                    // row = řádek,  Col = Sloupec
        {
            int count = 0;
            int row = startRow + stepRow;
            int col = startCol + stepCol;

            while (row >= 0 && row < BoardSize &&
                   col >= 0 && col < BoardSize &&
                   _board[row, col] == player)
            {
                count++;
                row += stepRow;
                col += stepCol;
            }

            return count;
        }
    }
}

