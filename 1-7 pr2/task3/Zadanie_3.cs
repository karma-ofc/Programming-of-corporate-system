// улучшения: убраны варнинги (int.TryParse()), валидация ввода, обработка отриц. чисел, улучшенный вывод, доп. функциональность (форматирование дроби, показ целого числа если знам = 1, показ смешанного числа для неправильных дробей)
using System;

class Program
{
    static void Main()
    {
        try
        {
            // безопасный парсинг
            Console.Write("Введите числитель M: ");
            if (!int.TryParse(Console.ReadLine(), out int m))
            {
                Console.WriteLine("Ошибка: введите целое число для числителя");
                return;
            }

            Console.Write("Введите знаменатель N: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n == 0)
            {
                Console.WriteLine("Ошибка: введите целое число для знаменателя, отличное от нуля");
                return;
            }

            // Обработка отрицательных чисел
            if (n < 0)
            {
                m = -m;
                n = -n;
            }

            // Находим НОД (берем абсолютные значения)
            int gcd = FindGCD(Math.Abs(m), Math.Abs(n));

            // Сокращаем дробь
            int numerator = m / gcd;
            int denominator = n / gcd;

            // Выводим результат с различными форматами
            Console.WriteLine($"Несократимая дробь: {FormatFraction(numerator, denominator)}");

            // доп. информация
            if (denominator == 1)
            {
                Console.WriteLine($"Целое число: {numerator}");
            }
            else if (Math.Abs(numerator) > denominator)
            {
                int wholePart = numerator / denominator;
                int remainder = Math.Abs(numerator % denominator);
                Console.WriteLine($"Смешанное число: {wholePart} {remainder}/{denominator}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
    }

    // Метод для нахождения НОД (алгоритм Евклида)
    static int FindGCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    // Метод для форматирования дроби
    static string FormatFraction(int numerator, int denominator)
    {
        if (denominator == 1)
            return numerator.ToString();
        
        return $"{numerator}/{denominator}";
    }
}