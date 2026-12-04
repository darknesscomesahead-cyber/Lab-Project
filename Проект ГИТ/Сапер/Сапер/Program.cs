
using System;

class Minesweeper
{
    // Размер игрового поля и количество мин
    const int fieldSize = 10;
    const int MinesCount = 10;

    // Массив для хранения содержимого клеток
    static char[,] field = new char[fieldSize, fieldSize];

    // Массив для хранения состояния открытых клеток
    static bool[,] revealed = new bool[fieldSize, fieldSize];

    // Генератор случайных чисел
    static Random random = new Random();

    static void Main()
    {
        // Подготовка игрового поля
        InitializeField();
        PlaceMines();
        CalculateNumbers();

        // Количество открытых безопасных клеток
        int opened = 0;

        // Основной игровой цикл
        while (true)
        {
            Console.Clear();
            PrintField();

            Console.WriteLine("\nВведите координаты клетки:");

            // Ввод номера строки
            Console.Write("Строка: ");

            if (!int.TryParse(Console.ReadLine(), out int row))
            {
                Console.WriteLine("Ошибка! Введите целое число.");
                Console.ReadKey();
                continue;
            }

            // Ввод номера столбца
            Console.Write("Столбец: ");

            if (!int.TryParse(Console.ReadLine(), out int col))
            {
                Console.WriteLine("Ошибка! Введите целое число.");
                Console.ReadKey();
                continue;
            }

            // Перевод координат в индексы массива
            row--;
            col--;

            // Проверка выхода координат за границы поля
            if (row < 0 || row >= fieldSize || col < 0 || col >= fieldSize)
            {
                Console.WriteLine("Неверные координаты!");
                Console.ReadKey();
                continue;
            }

            // Проверка, не открыта ли клетка ранее
            if (revealed[row, col])
            {
                Console.WriteLine("Эта клетка уже открыта!");
                Console.ReadKey();
                continue;
            }

            // Открытие выбранной клетки
            revealed[row, col] = true;

            // Проверка наличия мины
            if (field[row, col] == '*')
            {
                Console.Clear();
                PrintField(true);
                Console.WriteLine("\nВы проиграли! Вы попали на мину.");
                break;
            }

            // Увеличение количества открытых клеток
            opened++;

            // Проверка условия победы
            if (opened == fieldSize * fieldSize - MinesCount)
            {
                Console.Clear();
                PrintField(true);
                Console.WriteLine("\nПоздравляем! Вы выиграли!");
                break;
            }
        }

        Console.ReadKey();
    }

    // Заполнение игрового поля пустыми клетками
    static void InitializeField()
    {
        for (int i = 0; i < fieldSize; i++)
            for (int j = 0; j < fieldSize; j++)
                field[i, j] = '0';
    }

    // Случайное размещение мин на игровом поле
    static void PlaceMines()
    {
        int placedMines = 0;

        // Продолжаем размещение, пока не установим все мины
        while (placedMines < MinesCount)
        {
            int x = random.Next(fieldSize);
            int y = random.Next(fieldSize);

            // Проверяем, свободна ли выбранная клетка
            if (field[x, y] != '*')
            {
                field[x, y] = '*';
                placedMines++;
            }
        }
    }

    // Подсчёт количества мин вокруг каждой клетки
    static void CalculateNumbers()
    {
        for (int i = 0; i < fieldSize; i++)
        {
            for (int j = 0; j < fieldSize; j++)
            {
                // Пропускаем клетки с минами
                if (field[i, j] == '*')
                    continue;

                int count = 0;

                // Проверяем восемь соседних клеток
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        int x = i + dx;
                        int y = j + dy;

                        // Проверяем границы поля и наличие мины
                        if (x >= 0 && x < fieldSize &&
                            y >= 0 && y < fieldSize &&
                            field[x, y] == '*')
                        {
                            count++;
                        }
                    }
                }

                // Преобразуем количество мин в символ
                field[i, j] = (char)('0' + count);
            }
        }
    }

    // Вывод игрового поля в консоль
    // showAllField позволяет показать все клетки, включая мины
    static void PrintField(bool showAllField = false)
    {
        // Вывод номеров столбцов
        Console.Write("   ");

        for (int j = 0; j < fieldSize; j++)
            Console.Write($"{j + 1,3}");

        Console.WriteLine();

        // Вывод содержимого игрового поля
        for (int i = 0; i < fieldSize; i++)
        {
            Console.Write($"{i + 1,3}");

            for (int j = 0; j < fieldSize; j++)
            {
                // Показываем открытую клетку или всё поле
                if (revealed[i, j] || showAllField)
                    Console.Write($"{field[i, j],3}");
                else
                    Console.Write("  #");
            }

            Console.WriteLine();
        }
    }
}
