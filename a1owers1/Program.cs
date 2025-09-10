using System;

namespace ainura
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Программа для проверки матрицы на симметричность относительно главной диагонали");
            Console.Write("Введите размерность квадратной матрицы n: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Ошибка: размерность должна быть положительным целым числом.");
                return;
            }

            double[,] matrix = new double[n, n];
            Random rand = new Random();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = Math.Round(rand.NextDouble() * 20 - 10, 2);
                }
            }

            Console.WriteLine($"\nСгенерированная матрица {n}x{n}:");
            PrintMatrix(matrix, n);

            bool isSymmetric = IsSymmetric(matrix, n);

            Console.WriteLine($"\nМатрица {(isSymmetric ? "является" : "не является")} симметричной относительно главной диагонали.");
        }

        static bool IsSymmetric(double[,] matrix, int n)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++) 
                {
                    if (Math.Abs(matrix[i, j] - matrix[j, i]) > 1e-10)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        static void PrintMatrix(double[,] matrix, int n)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{matrix[i, j],10:F2} ");
                }
                Console.WriteLine();
            }
        }
    }
}