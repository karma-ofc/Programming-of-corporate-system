// улучшения: убраны варнинги, полная ф-нальность (подсчет количества напитков, рсчет общего заработка, автоматическое завершение при недостатке ингредиентов и подробный отчет), улучшенный интерфейс, безопасный ввод
using System;

class CoffeeMachine
{
    // Основные параметры напитков
    private const int AMERICANO_WATER = 300;  // мл воды для американо
    private const int LATTE_WATER = 30;       // мл воды для латте
    private const int LATTE_MILK = 270;       // мл молока для латте
    
    private const int AMERICANO_PRICE = 150;  // цена американо
    private const int LATTE_PRICE = 170;      // цена латте
    
    private int water;           // текущий запас воды
    private int milk;            // текущий запас молока
    private int americanoCount;  // количество приготовленных американо
    private int latteCount;      // количество приготовленных латте
    private int totalRevenue;    // общий заработок

    public void Start()
    {
        Console.WriteLine("=== КОФЕЙНЫЙ АППАРАТ ===");
        
        // Запрашиваем начальный запас ингредиентов
        water = ReadPositiveInteger("Введите количество воды (мл): ");
        milk = ReadPositiveInteger("Введите количество молока (мл): ");
        
        Console.WriteLine("\nАппарат готов к работе!");
        ShowRemainingResources();
        
        // Основной цикл обслуживания
        while (CanMakeAnyDrink())
        {
            ProcessOrder();
        }
        
        // Вывод отчета при завершении работы
        GenerateReport();
    }

    private int ReadPositiveInteger(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            
            if (int.TryParse(input, out int result) && result >= 0)
            {
                return result;
            }
            Console.WriteLine("Ошибка: введите целое неотрицательное число");
        }
    }

    private bool CanMakeAnyDrink()
    {
        bool canMakeAmericano = water >= AMERICANO_WATER;
        bool canMakeLatte = water >= LATTE_WATER && milk >= LATTE_MILK;
        
        return canMakeAmericano || canMakeLatte;
    }

    private void ProcessOrder()
    {
        Console.WriteLine("\n=== НОВЫЙ ЗАКАЗ ===");
        Console.WriteLine("Выберите напиток:");
        Console.WriteLine("1 - Американо (" + AMERICANO_PRICE + " руб.)");
        Console.WriteLine("2 - Латте (" + LATTE_PRICE + " руб.)");
        Console.WriteLine("0 - Завершить работу");
        
        int choice = ReadIntegerInRange("Ваш выбор: ", 0, 2);
        
        switch (choice)
        {
            case 1:
                MakeAmericano();
                break;
            case 2:
                MakeLatte();
                break;
            case 0:
                GenerateReport();
                Environment.Exit(0);
                break;
        }
    }

    private int ReadIntegerInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            
            if (int.TryParse(input, out int result) && result >= min && result <= max)
            {
                return result;
            }
            Console.WriteLine($"Ошибка: введите число от {min} до {max}");
        }
    }

    private void MakeAmericano()
    {
        if (water >= AMERICANO_WATER)
        {
            water -= AMERICANO_WATER;
            americanoCount++;
            totalRevenue += AMERICANO_PRICE;
            
            Console.WriteLine($"\nВаш Американо готов! Стоимость: {AMERICANO_PRICE} руб.");
            ShowRemainingResources();
        }
        else
        {
            Console.WriteLine("\nНе хватает воды для приготовления Американо");
        }
    }

    private void MakeLatte()
    {
        if (water < LATTE_WATER)
        {
            Console.WriteLine("\nНе хватает воды для приготовления Латте");
        }
        else if (milk < LATTE_MILK)
        {
            Console.WriteLine("\nНе хватает молока для приготовления Латте");
        }
        else
        {
            water -= LATTE_WATER;
            milk -= LATTE_MILK;
            latteCount++;
            totalRevenue += LATTE_PRICE;
            
            Console.WriteLine($"\nВаш Латте готов! Стоимость: {LATTE_PRICE} руб.");
            ShowRemainingResources();
        }
    }

    private void ShowRemainingResources()
    {
        Console.WriteLine($"Остаток воды: {water} мл");
        Console.WriteLine($"Остаток молока: {milk} мл");
        Console.WriteLine($"Текущая выручка: {totalRevenue} руб.");
    }

    private void GenerateReport()
    {
        Console.WriteLine("\n=== ОТЧЕТ О РАБОТЕ ===");
        Console.WriteLine("Ингредиенты подошли к концу");
        Console.WriteLine($"Остаток воды: {water} мл");
        Console.WriteLine($"Остаток молока: {milk} мл");
        Console.WriteLine($"Приготовлено Американо: {americanoCount} шт.");
        Console.WriteLine($"Приготовлено Латте: {latteCount} шт.");
        Console.WriteLine($"Общий заработок: {totalRevenue} руб.");
        Console.WriteLine("\nСпасибо за использование кофейного аппарата!");
    }

    static void Main()
    {
        try
        {
            CoffeeMachine machine = new CoffeeMachine();
            machine.Start();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
        }
        
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}