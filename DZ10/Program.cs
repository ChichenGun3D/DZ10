using System;
using BankLibrary;

namespace BankTestApp
{
    class Program
    {
        static void Main(string[] args)
        {
            AccountFactory factory = new AccountFactory();

            string acc1 = factory.CreateAccount();
            string acc2 = factory.CreateAccount(5000m);

            Console.WriteLine($"Создан счет 1: {acc1}");
            Console.WriteLine($"Создан счет 2: {acc2}");

            factory.PrintAllAccounts();

            factory.CloseAccount(acc1);

            factory.PrintAllAccounts();

            Console.ReadLine();
        }
    }
}