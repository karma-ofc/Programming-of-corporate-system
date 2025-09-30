// улучшения: убраны варнинги, улучшен пользовательский интерфейс, улучшена система ответов, пр-ка на противоречия, обработка ошибок
using System;

class NumberGuesser
{
    static void Main()
    {
        Console.WriteLine("Загадайте число от 0 до 63. Я попробую его угадать.");
        Console.WriteLine("Отвечайте '1' (да) или '0' (нет) на мои вопросы.");
        Console.WriteLine("==================================================");

        try
        {
            int guessedNumber = GuessNumber();
            Console.WriteLine($"\nЯ думаю, что вы загадали число: {guessedNumber}");
            Console.WriteLine("Я угадал? (нажмите любую клавишу для выхода)");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
    }

    static int GuessNumber()
    {
        int result = 0;
        int lower = 0;
        int upper = 63;
        int questionCount = 0;

        // Проверяем каждый бит (от старшего к младшему)
        int[] bitMasks = { 32, 16, 8, 4, 2, 1 };

        foreach (int mask in bitMasks)
        {
            questionCount++;
            int currentGuess = lower + mask;
            
            Console.Write($"Вопрос {questionCount}: Ваше число больше или равно {currentGuess}? (1 - да, 0 - нет): ");
            
            string? answer = Console.ReadLine();
            bool isYes = GetAnswer(answer);

            if (isYes)
            {
                result |= mask; // Устанавливаем соответствующий бит
                lower = currentGuess;
                Console.WriteLine($"   → Число должно быть в диапазоне [{lower}, {upper}]");
            }
            else
            {
                upper = currentGuess - 1;
                Console.WriteLine($"   → Число должно быть в диапазоне [{lower}, {upper}]");
            }

            // Пр-ка на противоречивые ответы
            if (lower > upper)
            {
                Console.WriteLine("Вы дали противоречивые ответы! Давайте начнем заново.");
                return -1;
            }
        }

        Console.WriteLine($"\nПотребовалось вопросов: {questionCount}");
        return result;
    }

    static bool GetAnswer(string? input)
    {
        while (true)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("Пожалуйста, введите ответ (1 - да, 0 - нет): ");
                input = Console.ReadLine();
                continue;
            }

            input = input.Trim();
            
            if (input == "1" || input.ToLower() == "да" || input.ToLower() == "y" || input.ToLower() == "yes")
                return true;
            if (input == "0" || input.ToLower() == "нет" || input.ToLower() == "n" || input.ToLower() == "no")
                return false;

            Console.Write("Неверный ввод. Пожалуйста, введите 1 (да) или 0 (нет): ");
            input = Console.ReadLine();
        }
    }
}