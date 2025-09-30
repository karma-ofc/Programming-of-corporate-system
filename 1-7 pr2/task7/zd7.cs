// Улучшения.
// Устранение предупреждений компилятора
// Безопасность от исключений
// Улучшенный интерфейс
// Улучшенная структура методов
// Обработка граничных случаев
// Вывод размера модуля с защитой
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("*********************************************************");
        Console.WriteLine("Колонизация Марса - Расчет максимальной толщины защиты");
        Console.WriteLine("*********************************************************");
        
        // Ввод данных согласно примеру
        Console.Write("Введите n: ");
        string? input = Console.ReadLine();
        int n = int.Parse(input ?? "0");
        
        Console.Write("Введите a: ");
        input = Console.ReadLine();
        int a = int.Parse(input ?? "0");
        
        Console.Write("Введите b: ");
        input = Console.ReadLine();
        int b = int.Parse(input ?? "0");
        
        Console.Write("Введите w: ");
        input = Console.ReadLine();
        int w = int.Parse(input ?? "0");
        
        Console.Write("Введите h: ");
        input = Console.ReadLine();
        int h = int.Parse(input ?? "0");
        
        // Вычисление максимальной толщины защиты
        int maxD = CalculateMaxProtection(n, a, b, w, h);
        
        // Вывод результата с размером модуля
        if (maxD == -1)
        {
            Console.WriteLine("Ответ: невозможно разместить модули");
        }
        else
        {
            Console.WriteLine($"Ответ d = {maxD}");
            Console.WriteLine($"Размер модуля с защитой: {a + 2 * maxD} x {b + 2 * maxD} м");
        }
    }

    static int CalculateMaxProtection(int n, int a, int b, int w, int h)
    {
        // Проверяем возможность размещения без защиты
        if (!CanPlaceModules(n, a, b, w, h, 0))
            return -1;

        // Бинарный поиск максимальной толщины
        int left = 0;
        int right = Math.Min(w, h);
        int result = 0;

        while (left <= right)
        {
            int mid = (left + right) / 2;
            
            if (CanPlaceModules(n, a, b, w, h, mid))
            {
                result = mid;
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return result;
    }

    static bool CanPlaceModules(int n, int a, int b, int w, int h, int d)
    {
        // Размеры модуля с защитой
        int aWithD = a + 2 * d;
        int bWithD = b + 2 * d;

        // Проверяем оба варианта ориентации
        int modules1 = CalculateMaxModules(w, h, aWithD, bWithD);
        int modules2 = CalculateMaxModules(w, h, bWithD, aWithD);
        
        return modules1 >= n || modules2 >= n;
    }

    static int CalculateMaxModules(int fieldWidth, int fieldHeight, int moduleWidth, int moduleHeight)
    {
        if (moduleWidth > fieldWidth || moduleHeight > fieldHeight)
            return 0;
            
        int maxWidth = fieldWidth / moduleWidth;
        int maxHeight = fieldHeight / moduleHeight;
        
        return maxWidth * maxHeight;
    }
}