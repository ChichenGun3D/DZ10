using System;

namespace DZ10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Домашнее задание 12.1: Комплексные числа ===\n");

            while (true)
            {
                Complex z1 = Complex.ReadFromConsole("z1");
                Complex z2 = Complex.ReadFromConsole("z2");

                Console.WriteLine($"\nВы ввели:");
                Console.WriteLine($"  z1 = {z1}");
                Console.WriteLine($"  z2 = {z2}\n");

                Console.WriteLine("Результаты операций:");
                Console.WriteLine($"  z1 + z2 = {z1 + z2}");
                Console.WriteLine($"  z1 - z2 = {z1 - z2}");
                Console.WriteLine($"  z1 * z2 = {z1 * z2}");

                Console.WriteLine("\nПроверка на равенство:");
                Console.WriteLine($"  z1 == z2 (оператор): {z1 == z2}");
                Console.WriteLine($"  z1 != z2 (оператор): {z1 != z2}");
                Console.WriteLine($"  z1.Equals(z2):       {z1.Equals(z2)}");

                Console.WriteLine("\nНажмите Enter, чтобы проверить ещё раз, или введите 'q' для выхода:");
                string choice = Console.ReadLine();
                if (choice != null && choice.Trim().ToLower() == "q")
                    break;

                Console.WriteLine();
            }
        }
    }
}