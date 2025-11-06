using System;

namespace lab7alg
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Вычисление бесконечных сумм===");
            Console.WriteLine("Функция:");
            Console.WriteLine("y(x) = { 1 - 2x³, если x > 3.5");
            Console.WriteLine("√cos(2x - 1) , если 0 ≤ x ≤ 3.5");
            Console.WriteLine("e^(-cos(2x)) , если x < 0");
            Console.WriteLine();
            Console.WriteLine("Вычисляем на отрезке [-0.5; 4.5] с шагом 0.5:");

            Console.WriteLine("\n{0,-8} | {1,-10}", "x", "y(x)");
            Console.WriteLine(new string('-', 25));

            double start = -0.5;
            double end = 4.5;
            double step = 0.5;

            for (double x = start; x <= end; x += step)
            {
                double y;

                if (x > 3.5)
                {
                    y = 1 - 2 * Math.Pow(x, 3);
                }
                else if (x >= 0 && x <= 3.5)
                {
                    double cosValue = Math.Cos(2 * x - 1);
                    if (cosValue < 0)
                    {
                        y = double.NaN;
                    }
                    else
                    {
                        y = Math.Sqrt(cosValue);
                    }
                }
                else
                {
                    y = Math.Exp(-Math.Cos(2 * x));
                }

                Console.WriteLine("{0,-8:F1} | {1,-10:F6}", x, y);
            }

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}