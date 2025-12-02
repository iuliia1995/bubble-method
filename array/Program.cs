using System;

class Program
{
    static void Main()
    {
        Console.Write("введите количество строк ");
        int rows = int.Parse(Console.ReadLine());

        Console.Write("введите количество столбцов ");
        int cols = int.Parse(Console.ReadLine());

        double[,] array = new double[rows, cols];
        Random random = new Random();

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                array[i, j] = random.NextDouble() * 100;
            }
        }

        Console.WriteLine("\nисходный массив");
        PrintArray(array);

        double[,] arrayForBubble = (double[,])array.Clone();

        Console.WriteLine("\nсортировка каждой строки методом пузырька - ");
        long totalSwaps = 0;
        long totalNoOps = 0;

        for (int i = 0; i < rows; i++)
        {
            long swaps, noOps;
            BubbleSortRow(arrayForBubble, i, out swaps, out noOps);
            totalSwaps += swaps;
            totalNoOps += noOps;
        }

        Console.WriteLine($"\nотсортированный массив (пузырёк по строкам)");
        PrintArray(arrayForBubble);

        Console.WriteLine($"\nстатистика пузырьковой сортировки");
        Console.WriteLine($"фактических (swap) {totalSwaps}");
        Console.WriteLine($"бездействий (сравнение без перестановки) {totalNoOps}");
        Console.WriteLine($"всего сравнений {totalSwaps + totalNoOps}");

        Console.WriteLine("\nприменяем Array.Sort и Array.Reverse к исходным строкам");

        for (int i = 0; i < rows; i++)
        {
            double[] row = new double[cols];
            for (int j = 0; j < cols; j++)
                row[j] = array[i, j];

            Array.Sort(row);
            Console.Write($"\nстрока {i + 1} после Sort   ");
            PrintRow(row);

            Array.Reverse(row);
            Console.Write($"строка {i + 1} после Reverse ");
            PrintRow(row);
        }

        Console.ReadLine();
    }

    static void BubbleSortRow(double[,] arr, int rowIndex, out long swaps, out long noOps)
    {
        swaps = 0;
        noOps = 0;
        int n = arr.GetLength(1);

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (arr[rowIndex, j] > arr[rowIndex, j + 1])
                {
                    double temp = arr[rowIndex, j];
                    arr[rowIndex, j] = arr[rowIndex, j + 1];
                    arr[rowIndex, j + 1] = temp;
                    swaps++;
                }
                else
                {
                    noOps++; // сравнили, но ничего не поменяли
                }
            }
        }
    }

    static void PrintArray(double[,] arr)
    {
        int rows = arr.GetLength(0);
        int cols = arr.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{arr[i, j]:F2}\t");
            }
            Console.WriteLine();
        }
    }

    static void PrintRow(double[] row)
    {
        foreach (var val in row)
            Console.Write($"{val:F2}    ");
        Console.WriteLine();
    }
}