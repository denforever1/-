using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Привет! Эта программа проверяет, делится ли число на 3 и на 7.");
        Console.Write("Пожалуйста, введите число: ");

        string userInput = Console.ReadLine(); // Получаем то, что ввел пользователь

        try
        {
            // Пробуем превратить текст в число
            int number = int.Parse(userInput);

            // Проверяем, делится ли на 3
            int remainderBy3 = number % 3; // Остаток от деления на 3
            bool isDivisibleBy3 = (remainderBy3 == 0); // Если остаток 0, значит делится

            // Проверяем, делится ли на 7
            int remainderBy7 = number % 7; // Остаток от деления на 7
            bool isDivisibleBy7 = (remainderBy7 == 0); // Если остаток 0, значит делится

            Console.WriteLine("Результат проверки:");
            Console.WriteLine($"Вы ввели число: {number}");

            if (isDivisibleBy3)
            {
                Console.WriteLine("Делится на 3");
            }
            else
            {
                Console.WriteLine("Не делится на 3");
            }

            if (isDivisibleBy7)
            {
                Console.WriteLine("Делится на 7");
            }
            else
            {
                Console.WriteLine("Не делится на 7");
            }

            // Проверяем оба условия вместе
            if (isDivisibleBy3 && isDivisibleBy7)
            {
                Console.WriteLine("Отлично! Число делится и на 3, и на 7!");
            }
            else
            {
                Console.WriteLine("Число НЕ делится одновременно и на 3, и на 7");
            }
        }
        catch (FormatException)
        {
            // Эта ошибка возникает, если ввели не число
            Console.WriteLine("Ошибка! Вы ввели не число.");
            Console.WriteLine("Пожалуйста, запустите программу еще раз и введите число (например: 21, 42, 100).");
        }
        catch (Exception);


        Console.WriteLine("Нажмите любую клавишу, чтобы выйти...");
        Console.ReadKey();
    }
}