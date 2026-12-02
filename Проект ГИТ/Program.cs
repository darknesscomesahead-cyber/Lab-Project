
using System;
using System.Collections.Generic;

class QueueItem<TValue>
{
    public TValue Value { get; set; }
    public QueueItem<TValue> Next { get; set; }

    public QueueItem(TValue value)
    {
        Value = value;
    }
}

class LinkedQueue<TValue>
{
    public QueueItem<TValue> Head { get; set; }
    public QueueItem<TValue> Tail { get; set; }

    private int count = 0;
    private QueueItem<TValue> lastSpecial;

    public void Enqueue(TValue value)
    {
        var item = new QueueItem<TValue>(value);

        if (Head == null)
        {
            Head = Tail = item;
        }
        else
        {
            Tail.Next = item;
            Tail = item;
        }

        count++;
    }

    public TValue Dequeue()
    {
        if (Head == null)
            throw new InvalidOperationException("Ошибка: очередь пуста");

        var removed = Head;
        var result = removed.Value;

        if (lastSpecial == removed)
            lastSpecial = null;

        Head = Head.Next;
        count--;

        if (Head == null)
        {
            Tail = null;
            lastSpecial = null;
        }

        return result;
    }

    public TValue Peek()
    {
        if (Head == null)
            throw new InvalidOperationException("Ошибка: очередь пуста");

        return Head.Value;
    }

    public void EnqueueSpecial(TValue value)
    {
        var specialItem = new QueueItem<TValue>(value);

        if (count <= 2)
        {
            if (Head == null)
            {
                Head = Tail = specialItem;
            }
            else
            {
                Tail.Next = specialItem;
                Tail = specialItem;
            }
        }
        else if (lastSpecial == null)
        {
            specialItem.Next = Head.Next.Next;
            Head.Next.Next = specialItem;
        }
        else
        {
            specialItem.Next = lastSpecial.Next;
            lastSpecial.Next = specialItem;
        }

        if (specialItem.Next == null)
            Tail = specialItem;

        count++;
        lastSpecial = specialItem;
    }

    public IEnumerable<TValue> GetItems()
    {
        var current = Head;

        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }
}

class Program
{
    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("Выберите тип узла очереди:");
            Console.WriteLine("1 - int");
            Console.WriteLine("2 - string");
            Console.WriteLine("3 - double");

            var s = Console.ReadLine();

            switch (s)
            {
                case "1":
                    RunQueue(new LinkedQueue<int>());
                    return;

                case "2":
                    RunQueue(new LinkedQueue<string>());
                    return;

                case "3":
                    RunQueue(new LinkedQueue<double>());
                    return;

                default:
                    Console.WriteLine("Ошибка: Введите 1, 2 или 3");
                    break;
            }
        }
    }

    static void RunQueue<TValue>(LinkedQueue<TValue> qu)
    {
        PrintMenu();

        while (true)
        {
            Console.WriteLine();
            var key = Console.ReadKey();
            Console.WriteLine();
            TValue value;

            switch (key.Key)
            {
                case ConsoleKey.F1:
                    Console.WriteLine("Выход из программы.");
                    return;

                case ConsoleKey.F2:
                    Console.Write("Введите элемент для добавления: ");
                    string input = Console.ReadLine();

                    value = (TValue)Convert.ChangeType(input, typeof(TValue));
                    qu.Enqueue(value);
                       

                    break;

                case ConsoleKey.F3:
                    Console.Write("Введите специальный элемент: ");
                    input = Console.ReadLine();

                    value = (TValue)Convert.ChangeType(input, typeof(TValue));
                    qu.EnqueueSpecial(value);
                        

                    break;

                case ConsoleKey.F4:
                    Console.WriteLine("Содержимое очереди:");

                    bool isEmpty = true;

                    foreach (TValue item in qu.GetItems())
                    {
                        Console.WriteLine(item);
                        isEmpty = false;
                    }

                    if (isEmpty)
                        Console.WriteLine("Очередь пуста.");

                    break;

                default:
                    Console.WriteLine(
                        "Неизвестная клавиша. Доступны: F1, F2, F3, F4.");
                    PrintMenu();
                    break;
            }
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine("Меню:");
        Console.WriteLine("  F1 — конец");
        Console.WriteLine("  F2 — добавить элемент");
        Console.WriteLine("  F3 — добавить специальный элемент");
        Console.WriteLine("  F4 — распечатать очередь");
    }
}
