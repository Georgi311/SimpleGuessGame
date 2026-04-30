using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
// 1. Генериране на случайно число
Random random = new Random();
int secretNumber = random.Next(1, 101); // Число между 1 и 100
int userGuess = 0;
int attempts = 0;

Console.WriteLine("=== Добре дошъл в играта ПОЗНАЙ ЧИСЛОТО! ===");
Console.WriteLine("Намислил съм си число между 1 и 100. Можеш ли да го познаеш?");

// 2. Основен цикъл на играта
while (userGuess != secretNumber)
{
    Console.Write("Въведи твоето предположение: ");
    string input = Console.ReadLine();

    // Проверка дали входът е валидно число
    if (!int.TryParse(input, out userGuess))
    {
        Console.WriteLine("Моля, въведи валидно цяло число!");
        continue;
    }

    attempts++;

    // 3. Логика за проверка (ВЪТРЕ в цикъла)
    if (userGuess < secretNumber)
    {
        Console.WriteLine("Нагоре! ↑");
    }
    else if (userGuess > secretNumber)
    {
        Console.WriteLine("Надолу! ↓");
    }
    else
    {
        Console.WriteLine($"\nБРАВО! Позна от {attempts} опита.");
    }
}
Console.WriteLine("Натисни произволен клавиш за изход...");
Console.ReadKey();