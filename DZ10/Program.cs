using System;

namespace DZ10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Упражнение 12.1: Переопределение операторов и методов ===\n");

            // Создаем два счета с одинаковыми данными для проверки ==, !=, Equals, GetHashCode
            var acc1 = new BankAccount("ACC-1001", BankAccountType.Savings, 10000m);
            var acc2 = new BankAccount("ACC-1001", BankAccountType.Savings, 10000m);
            var acc3 = new BankAccount("ACC-1002", BankAccountType.Checking, 5000m);

            Console.WriteLine("Счет 1: " + acc1);
            Console.WriteLine("Счет 2: " + acc2);
            Console.WriteLine("Счет 3: " + acc3);
            Console.WriteLine();

            // Проверка оператора ==
            Console.WriteLine($"acc1 == acc2: {acc1 == acc2}  (ожидается True)");
            Console.WriteLine($"acc1 == acc3: {acc1 == acc3}  (ожидается False)");
            Console.WriteLine();

            // Проверка оператора !=
            Console.WriteLine($"acc1 != acc2: {acc1 != acc2}  (ожидается False)");
            Console.WriteLine($"acc1 != acc3: {acc1 != acc3}  (ожидается True)");
            Console.WriteLine();

            // Проверка Equals
            Console.WriteLine($"acc1.Equals(acc2): {acc1.Equals(acc2)}  (ожидается True)");
            Console.WriteLine($"acc1.Equals(acc3): {acc1.Equals(acc3)}  (ожидается False)");
            Console.WriteLine();

            // Проверка GetHashCode
            Console.WriteLine($"Хеш-код acc1: {acc1.GetHashCode()}");
            Console.WriteLine($"Хеш-код acc2: {acc2.GetHashCode()}");
            Console.WriteLine($"Хеш-код acc3: {acc3.GetHashCode()}");
            Console.WriteLine($"Хеш-коды acc1 и acc2 равны: {acc1.GetHashCode() == acc2.GetHashCode()}  (ожидается True)");
            Console.WriteLine();

            // Демонстрация ToString
            Console.WriteLine("Вывод через ToString():");
            Console.WriteLine(acc1.ToString());
        }
    }
}