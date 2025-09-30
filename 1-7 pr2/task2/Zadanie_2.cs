// улучшения: убраны варнинги, убраны массивы (по заданию), дополнительный информационный вывод, безопасный парсинг через int.TryParse()
using System;

class Program
{
    static void Main()
    {
        // Получаем номер билета от пользователя
        Console.Write("Введите шестизначный номер билета: ");
        string? ticketInput = Console.ReadLine();

        // Проверяем корректность ввода
        if (string.IsNullOrEmpty(ticketInput) || ticketInput.Length != 6 || !IsNumber(ticketInput))
        {
            Console.WriteLine("Ошибка: введите корректный шестизначный номер");
            return;
        }

        // Преобразуем строку в число
        if (!int.TryParse(ticketInput, out int ticketNumber))
        {
            Console.WriteLine("Ошибка: введите корректный шестизначный номер");
            return;
        }
        // извлечение отдельных цифр без использования массивов
        int digit1 = ticketNumber / 100000;
        int digit2 = (ticketNumber / 10000) % 10;
        int digit3 = (ticketNumber / 1000) % 10;
        int digit4 = (ticketNumber / 100) % 10;
        int digit5 = (ticketNumber / 10) % 10;
        int digit6 = ticketNumber % 10;

        // Вычисляем суммы
        int sumFirst = digit1 + digit2 + digit3;
        int sumLast = digit4 + digit5 + digit6;

        // Выводим результат
        if (sumFirst == sumLast)
        {
            Console.WriteLine("Билет счастливый!");
        }
        else
        {
            Console.WriteLine("Билет обычный.");
        }

        // Доп. информация
        Console.WriteLine($"Первые три цифры: {digit1}{digit2}{digit3}, сумма: {sumFirst}");
        Console.WriteLine($"Последние три цифры: {digit4}{digit5}{digit6}, сумма: {sumLast}");
    }

    // Вспомогательный метод для проверки, является ли строка числом
    static bool IsNumber(string str)
    {
        if (string.IsNullOrEmpty(str))
            return false;

        foreach (char c in str)
        {
            if (c < '0' || c > '9')
                return false;
        }
        return true;
    }
}