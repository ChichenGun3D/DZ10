using System;
using System.Collections;

namespace BankFactoryApp
{
    public class BankAccount
    {
        public string AccountNumber { get; private set; }
        public decimal Balance { get; private set; }

        internal BankAccount(string accountNumber)
        {
            AccountNumber = accountNumber;
            Balance = 0;
        }

        internal BankAccount(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public override string ToString()
        {
            return $"Счет: {AccountNumber}, Баланс: {Balance}";
        }
    }
   
    public class AccountFactory
    {
        private Hashtable _accounts = new Hashtable();
        private int _nextAccountId = 1000;

        public string CreateAccount()
        {
            string newNumber = _nextAccountId.ToString();
            _nextAccountId++;

            BankAccount newAccount = new BankAccount(newNumber);
            _accounts.Add(newNumber, newAccount);

            return newNumber;
        }

        public string CreateAccount(decimal initialBalance)
        {
            string newNumber = _nextAccountId.ToString();
            _nextAccountId++;

            BankAccount newAccount = new BankAccount(newNumber, initialBalance);
            _accounts.Add(newNumber, newAccount);

            return newNumber;
        }

        public void CloseAccount(string accountNumber)
        {
            if (_accounts.ContainsKey(accountNumber))
            {
                _accounts.Remove(accountNumber);
                Console.WriteLine($"Счет {accountNumber} успешно закрыт.");
            }
            else
            {
                Console.WriteLine($"Счет с номером {accountNumber} не найден.");
            }
        }

        public void PrintAllAccounts()
        {
            Console.WriteLine("--- Список всех счетов ---");
            foreach (DictionaryEntry entry in _accounts)
            {
                Console.WriteLine(entry.Value);
            }
            Console.WriteLine("--------------------------");
        }
    }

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
        }
    }
}