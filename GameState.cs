namespace W04_Blazor;

public class GameState
{
    public const int Rows = 6;
    public const int Columns = 7;

    public int[,] Board { get; private set; } = new int[Rows, Columns];
    public int PlayerTurn { get; private set; } = 1;
    public int CurrentTurn { get; private set; }
    public bool GameOver { get; private set; }

    public void ResetBoard()
    {
        Board = new int[Rows, Columns];
        PlayerTurn = 1;
        CurrentTurn = 0;
        GameOver = false;
    }

    public int PlayPiece(byte col)
    {
        if (GameOver)
        {
            throw new InvalidOperationException("The game is over. Reset the board to play again.");
        }

        if (col < 0 || col >= Columns)
        {
            throw new ArgumentException("Invalid column.");
        }

        for (int row = Rows - 1; row >= 0; row--)
        {
            if (Board[row, col] == 0)
            {
                Board[row, col] = PlayerTurn;
                CurrentTurn++;

                if (!GameOver)
                {
                    PlayerTurn = (PlayerTurn == 1) ? 2 : 1;
                }

                return row;
            }
        }

        throw new ArgumentException("This column is full.");
    }

    public bool IsColumnFull(int column) => Board[0, column] != 0;

    public WinState CheckForWin()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                int player = Board[row, col];
                if (player == 0)
                {
                    continue;
                }

                if (HasFourInARow(row, col, player))
                {
                    GameOver = true;
                    return player == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        if (IsBoardFull())
        {
            GameOver = true;
            return WinState.Tie;
        }

        return WinState.None;
    }

    private bool HasFourInARow(int row, int col, int player)
    {
        return CheckDirection(row, col, 1, 0, player)
            || CheckDirection(row, col, 0, 1, player)
            || CheckDirection(row, col, 1, 1, player)
            || CheckDirection(row, col, 1, -1, player);
    }

    private bool CheckDirection(int row, int col, int rowStep, int colStep, int player)
    {
        int count = 1;
        count += CountInDirection(row, col, rowStep, colStep, player);
        count += CountInDirection(row, col, -rowStep, -colStep, player);
        return count >= 4;
    }

    private int CountInDirection(int row, int col, int rowStep, int colStep, int player)
    {
        int count = 0;
        int nextRow = row + rowStep;
        int nextCol = col + colStep;

        while (nextRow >= 0 && nextRow < Rows && nextCol >= 0 && nextCol < Columns && Board[nextRow, nextCol] == player)
        {
            count++;
            nextRow += rowStep;
            nextCol += colStep;
        }

        return count;
    }

    private bool IsBoardFull()
    {
        for (int col = 0; col < Columns; col++)
        {
            if (Board[0, col] == 0)
            {
                return false;
            }
        }

        return true;
    }
}

public enum WinState
{
    None,
    Player1_Wins,
    Player2_Wins,
    Tie
}
