
using System;
namespace DZ10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Упр. 7.1 и ДЗ 11.1: Банковские счета ===\n");

            var manualAccount = new BankAccount("MANUAL-1", BankAccountType.Savings);
            manualAccount.FillData("MANUAL-1", BankAccountType.Savings, 12345m);
            Console.WriteLine("Ручное создание (упр. 7.1):");
            Console.WriteLine(manualAccount);
            Console.WriteLine();

            string acc1 = Creator.CreateBuild(BankAccountType.Checking);
            string acc2 = Creator.CreateBuild(BankAccountType.Deposit, 50000m);

            Console.WriteLine($"Создан счет 1: {acc1}");
            Console.WriteLine($"Создан счет 2: {acc2}");
            Console.WriteLine($"Всего объектов в хеш-таблице: {Creator.Count}\n");

            BankAccount account1 = Creator.GetAccount(acc1);
            BankAccount account2 = Creator.GetAccount(acc2);

            account1.Deposit(15000m);
            account2.Withdraw(10000m);

            Console.WriteLine("Информация о счетах:");
            Console.WriteLine(account1.GetAccountInfo());
            Console.WriteLine(account2.GetAccountInfo());
            Console.WriteLine();

            Console.WriteLine($"Удаляем счет {acc1}...");
            bool removed = Creator.RemoveAccount(acc1);
            Console.WriteLine(removed ? "Счет удален из хеш-таблицы." : "Ошибка удаления.");
            Console.WriteLine($"Осталось объектов: {Creator.Count}\n");

            Console.WriteLine("Оставшийся счет:");
            Console.WriteLine(Creator.GetAccount(acc2).GetAccountInfo());
        }
    }
}