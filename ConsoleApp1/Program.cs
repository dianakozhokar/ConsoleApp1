using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введіть число (день):");
            int number1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введіть число (місяць):");
            int number2 = int.Parse(Console.ReadLine());
            if (number1 >= 1 && number1 <= 31 && number2 >= 1 && number2 <= 12)
                Console.WriteLine("Це може бути днем і місяцем.");
            else
                Console.WriteLine("Це не може бути днем і місяцем.");

            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Введіть дійсне число:");
            double number = double.Parse(Console.ReadLine());
            int firstTwoDigits = (int)((number * 100) % 100);
            int firstDigit = firstTwoDigits / 10;
            int secondDigit = firstTwoDigits % 10;
            Console.WriteLine($"{firstDigit} + {secondDigit} = {firstDigit + secondDigit}");

            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Введіть годину (0–23):");
            int h = int.Parse(Console.ReadLine());
            if (h >= 5 && h < 12)
                Console.WriteLine("Доброго ранку!");
            else if (h >= 12 && h < 18)
                Console.WriteLine("Добрий день!");
            else if (h >= 18 && h < 22)
                Console.WriteLine("Добрий вечір!");
            else
                Console.WriteLine("Доброї ночі!");

            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Введіть три числа:");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            int max = Math.Max(a, Math.Max(b, c));
            int min = Math.Min(a, Math.Min(b, c));
            Console.WriteLine($"Максимум = {max}, Мінімум = {min}");

            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Введіть довжину прямокутника:");
            double length = double.Parse(Console.ReadLine());
            Console.WriteLine("Введіть ширину прямокутника:");
            double width = double.Parse(Console.ReadLine());
            double area = length * width;
            Console.WriteLine($"Площа прямокутника = {area}");

            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Введіть число:");
            int n = int.Parse(Console.ReadLine());
            if (n % 2 == 0)
                Console.WriteLine("Число парне");
            else
                Console.WriteLine("Число непарне");

            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Введіть температуру у Цельсіях:");
            double celsius = double.Parse(Console.ReadLine());
            double fahrenheit = celsius * 9 / 5 + 32;
            Console.WriteLine($"{celsius}°C = {fahrenheit}°F");

            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Введіть n:");
            int nn = int.Parse(Console.ReadLine());
            int sum = nn * (nn + 1) / 2;
            Console.WriteLine($"Сума перших {nn} натуральних чисел = {sum}");
        }
    }

}
