using System;

class Minesweeper
{
    const int Size = 10;
    const int MinesCount = 10;

    static char[,] field = new char[Size, Size];
    static bool[,] revealed = new bool[Size, Size];

    static void Main()
    {
    }

    static void InitializeField()
    {
    }

    static void PlaceMines()
    {
        Random random = new Random();
        int placedMines = 0;

        while (placedMines < MinesCount)
        {
            int x = random.Next(Size);
            int y = random.Next(Size);

            if (field[x, y] != '*')
            {
                field[x, y] = '*';
                placedMines++;
            }
        }
    }

    static void CalculateNumbers()
    {
    }

    static void PrintField(bool showAll = false)
    {
    }

    static bool CheckWin()
    {
        return false;
    }
}