
using System;

class Minesweeper
{
    const int Size = 10;
    const int MinesCount = 10;

    static char[,] field = new char[Size, Size];
    static bool[,] revealed = new bool[Size, Size];

    static Random random = new Random();

    static void Main()
    {
        InitializeField();
        PlaceMines();
        CalculateNumbers();

        int opened = 0;

        while (true)
        {
            Console.Clear();
            PrintField();

            Console.WriteLine("\nВведите координаты клетки:");

            Console.Write("Строка: ");

            if (!int.TryParse(Console.ReadLine(), out int row))
            {
                Console.WriteLine("Ошибка! Введите целое число.");
                Console.ReadKey();
                continue;
            }

            Console.Write("Столбец: ");

            if (!int.TryParse(Console.ReadLine(), out int col))
            {
                Console.WriteLine("Ошибка! Введите целое число.");
                Console.ReadKey();
                continue;
            }

            row--;
            col--;

            if (row < 0 || row >= Size || col < 0 || col >= Size)
            {
                Console.WriteLine("Неверные координаты!");
                Console.ReadKey();
                continue;
            }

            if (revealed[row, col])
            {
                Console.WriteLine("Эта клетка уже открыта!");
                Console.ReadKey();
                continue;
            }

            revealed[row, col] = true;

            if (field[row, col] == '*')
            {
                Console.Clear();
                PrintField(true);
                Console.WriteLine("\nВы проиграли! Вы попали на мину.");
                break;
            }

            opened++;

            if (opened == Size * Size - MinesCount)
            {
                Console.Clear();
                PrintField(true);
                Console.WriteLine("\nПоздравляем! Вы выиграли!");
                break;
            }
        }

        Console.ReadKey();
    }

    static void InitializeField()
    {
        for (int i = 0; i < Size; i++)
            for (int j = 0; j < Size; j++)
                field[i, j] = '0';
    }

    static void PlaceMines()
    {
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
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                if (field[i, j] == '*')
                    continue;

                int count = 0;

                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        int x = i + dx;
                        int y = j + dy;

                        if (x >= 0 && x < Size &&
                            y >= 0 && y < Size &&
                            field[x, y] == '*')
                        {
                            count++;
                        }
                    }
                }

                field[i, j] = (char)('0' + count);
            }
        }
    }

    static void PrintField(bool showAll = false)
    {
        Console.Write("   ");

        for (int j = 0; j < Size; j++)
            Console.Write($"{j + 1,3}");

        Console.WriteLine();

        for (int i = 0; i < Size; i++)
        {
            Console.Write($"{i + 1,3}");

            for (int j = 0; j < Size; j++)
            {
                if (revealed[i, j] || showAll)
                    Console.Write($"{field[i, j],3}");
                else
                    Console.Write("  #");
            }

            Console.WriteLine();
        }
    }
}
