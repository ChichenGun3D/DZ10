using System;
using DZ10.Factories;
using DZ10.Interfaces;
using DZ10.Methods;

namespace DZ10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== DZ10: Фабрика банковских счетов ===\n");

            BankAccountFactory factory = new BankAccountFactory();

            string acc1 = factory.CreateAccount("Иванов И.И.", "Депозитный");
            string acc2 = factory.CreateAccount("Петрова А.С.", "Премиум", 50000m);

            Console.WriteLine($"Создан счет 1: {acc1}");
            Console.WriteLine($"Создан счет 2: {acc2}");
            Console.WriteLine($"Всего счетов в хеш-таблице: {factory.AccountsCount}\n");

            IBankAccount account1 = factory.GetAccount(acc1);
            account1.Deposit(15000m);

            IBankAccount account2 = factory.GetAccount(acc2);
            account2.Withdraw(10000m);

            Console.WriteLine("Информация о счетах:");
            Console.WriteLine(account1.GetAccountInfo());
            Console.WriteLine(account2.GetAccountInfo());
            Console.WriteLine();

            Console.WriteLine($"Закрываем счет {acc1}...");
            bool closed = factory.CloseAccount(acc1);
            Console.WriteLine(closed ? "Счет закрыт и удален из хеш-таблицы." : "Ошибка закрытия.");
            Console.WriteLine($"Осталось счетов: {factory.AccountsCount}\n");

            Console.WriteLine("Оставшийся счет:");
            Console.WriteLine(factory.GetAccount(acc2).GetAccountInfo());
        }
    }
}