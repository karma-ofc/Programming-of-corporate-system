// Убраны варнинги, защита от бесконечного цикла, улучшенный пользовательский интерфейс, вывод нескольких первых членов ряда
using System;

class Program
{
    // Функция для вычисления факториала
    static double Factorial(int n)
    {
        if (n < 0) 
            throw new ArgumentException("Факториал определен только для неотрицательных чисел");
        
        if (n == 0 || n == 1) 
            return 1;
        
        double result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }

    // Функция для вычисления n-го члена ряда Маклорена для e^x
    static double GetNthTerm(double x, int n)
    {
        if (n < 0)
            throw new ArgumentException("n должно быть неотрицательным числом");
        
        return Math.Pow(x, n) / Factorial(n);
    }

    // Функция для вычисления суммы ряда с заданной точностью
    static double CalculateSeries(double x, double epsilon)
    {
        double sum = 0;
        double term = 1; // Первый член ряда (n=0)
        int n = 0;
        
        // защита от бесконечного цикла
        const int maxIterations = 1000;
        
        while (Math.Abs(term) > epsilon && n < maxIterations)
        {
            sum += term;
            n++;
            term = Math.Pow(x, n) / Factorial(n);
        }
        
        if (n >= maxIterations)
            Console.WriteLine("Предупреждение: достигнуто максимальное количество итераций");
        
        return sum;
    }

    // Ф-ция безопасного ввода double
    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Ошибка ввода. Ввод не может быть пустым.");
                continue;
            }
            if (double.TryParse(input, out double result))
                return result;
            Console.WriteLine("Ошибка ввода. Пожалуйста, введите корректное число.");
        }
    }

    // Ф-ция безопасного ввода int
    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Ошибка ввода. Ввод не может быть пустым.");
                continue;
            }
            if (int.TryParse(input, out int result) && result >= 0)
                return result;
            Console.WriteLine("Ошибка ввода. Пожалуйста, введите целое неотрицательное число.");
        }
    }

    static void Main()
    {
        try
        {
            Console.WriteLine("Вычисление функции e^x с помощью ряда Маклорена");
            Console.WriteLine("==============================================");
            
            // Ввод x
            double x = ReadDouble("Введите x: ");
            
            // Ввод точности с проверкой
            double epsilon;
            do
            {
                epsilon = ReadDouble("Введите точность (e < 0.01): ");
                if (epsilon >= 0.01)
                    Console.WriteLine("Точность должна быть меньше 0.01. Попробуйте снова.");
            } while (epsilon >= 0.01);
            
            // Вычисление с заданной точностью
            double result = CalculateSeries(x, epsilon);
            double exactValue = Math.Exp(x);
            double error = Math.Abs(exactValue - result);
            
            Console.WriteLine($"\nРезультаты вычисления:");
            Console.WriteLine($"Значение функции с точностью {epsilon}: {result:F10}");
            Console.WriteLine($"Точное значение (Math.Exp): {exactValue:F10}");
            Console.WriteLine($"Погрешность: {error:E5}");
            
            // Вычисление n-го члена
            Console.WriteLine("\n" + new string('-', 40));
            int n = ReadInt("Введите номер члена ряда (n): ");
            double nthTerm = GetNthTerm(x, n);
            Console.WriteLine($"Значение {n}-го члена ряда: {nthTerm:E10}");
            
            // доп. ф-ция: несколько первых членов ряда
            Console.WriteLine("\nПервые 5 членов ряда:");
            for (int i = 0; i < 5; i++)
            {
                double term = GetNthTerm(x, i);
                Console.WriteLine($"  n={i}: {term:E10}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
        
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}