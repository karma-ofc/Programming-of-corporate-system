// Улучшения:
// 1. Полное соответствие условию задачи
// 2. Корректный расчет действия антибиотика для multiple капель
// 3. Подробный вывод процесса с объяснениями
// 4. Обработка всех граничных случаев
// 5. Валидация вводимых данных
// 6. Защита от бесконечного цикла
// 7. Улучшенная читаемость кода
// 8. Дополнительная информация о процессе

using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("*********************************************************");
        Console.WriteLine("           Моделирование опыта в чашке Петри");
        Console.WriteLine("*********************************************************");
        
        // Улучшение: валидация ввода с повторными попытками
        int bacteria = ReadPositiveNumber("Введите количество бактерий (N): ");
        int antibioticDrops = ReadPositiveNumber("Введите количество капель антибиотика (X): ");
        
        Console.WriteLine("\nНачальные условия:");
        Console.WriteLine($"Бактерий: {bacteria}");
        Console.WriteLine($"Капель антибиотика: {antibioticDrops}");
        Console.WriteLine("\nХод эксперимента:");
        
        int hour = 0;
        bool experimentActive = true;
        
        // Улучшение: главный цикл эксперимента с четкими условиями
        while (experimentActive)
        {
            hour++;
            
            // Фаза 1: Размножение бактерий
            int bacteriaBeforeAntibiotic = bacteria;
            bacteria *= 2;
            Console.WriteLine($"\nЧас {hour}:");
            Console.WriteLine($"  После размножения: {bacteriaBeforeAntibiotic} → {bacteria} бактерий");
            
            // Фаза 2: Действие антибиотика
            if (antibioticDrops > 0)
            {
                // Улучшение: правильный расчет для multiple капель
                int totalKillPower = 0;
                for (int i = 1; i <= antibioticDrops; i++)
                {
                    int dropPower = 11 - hour - (i - 1);
                    if (dropPower > 0)
                    {
                        totalKillPower += dropPower;
                    }
                }
                
                int bacteriaBeforeKill = bacteria;
                bacteria = Math.Max(0, bacteria - totalKillPower);
                
                Console.WriteLine($"  Действие антибиотика:");
                Console.WriteLine($"    Убито бактерий: {totalKillPower}");
                Console.WriteLine($"    После антибиотика: {bacteriaBeforeKill} → {bacteria} бактерий");
                
                // Улучшение: проверка окончания действия антибиотика
                if (hour >= 10 + antibioticDrops - 1)
                {
                    Console.WriteLine($"  Антибиотик перестал действовать!");
                    experimentActive = false;
                }
            }
            else
            {
                Console.WriteLine($"  Антибиотик больше не действует");
            }
            
            // Улучшение: проверка условий завершения эксперимента
            if (bacteria == 0)
            {
                Console.WriteLine($"  Все бактерии уничтожены!");
                experimentActive = false;
            }
            
            // Улучшение: защита от бесконечного цикла
            if (hour > 100)
            {
                Console.WriteLine($"  Эксперимент прерван: превышено максимальное время");
                experimentActive = false;
            }
            
            // Улучшение: итог часа в формате из задания
            Console.WriteLine($"  После {hour} часа бактерий осталось {bacteria}");
        }
        
        // Улучшение: итоговый отчет
        Console.WriteLine("\n*********************************************************");
        Console.WriteLine("                 Итоги эксперимента");
        Console.WriteLine("*********************************************************");
        Console.WriteLine($"Количество часов: {hour}");
        Console.WriteLine($"Финальное количество бактерий: {bacteria}");
        Console.WriteLine($"Состояние: {(bacteria == 0 ? "Все бактерии уничтожены" : "Бактерии выжили")}");
        Console.WriteLine("*********************************************************");
    }
    
    // Улучшение: метод для безопасного ввода положительных чисел
    static int ReadPositiveNumber(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int number) && number >= 0)
                return number;
            Console.WriteLine("Ошибка: введите целое неотрицательное число");
        }
    }
}