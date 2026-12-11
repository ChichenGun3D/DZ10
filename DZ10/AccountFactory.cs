using System;
using System.Collections;

namespace BankLibrary
{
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
}