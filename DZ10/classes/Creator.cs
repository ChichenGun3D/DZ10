
using System.Collections;

namespace DZ10
{
    public class Creator
    {
        private static readonly Hashtable _storage = new Hashtable();
        private static int _counter = 1000;

        private Creator() { }

        private static string GenerateNumber()
        {
            _counter++;
            return $"ACC-{_counter}";
        }

        public static string CreateBuild(BankAccountType accountType)
        {
            string number = GenerateNumber();
            var account = new BankAccount(number, accountType);
            _storage.Add(number, account);
            return number;
        }

        public static string CreateBuild(BankAccountType accountType, decimal initialBalance)
        {
            AccountRules.ValidateInitialBalance(initialBalance);

            string number = GenerateNumber();
            var account = new BankAccount(number, accountType, initialBalance);
            _storage.Add(number, account);
            return number;
        }

        public static BankAccount GetAccount(string accountNumber)
        {
            if (string.IsNullOrEmpty(accountNumber) || !_storage.ContainsKey(accountNumber))
                return null;

            return (BankAccount)_storage[accountNumber];
        }

        public static bool RemoveAccount(string accountNumber)
        {
            if (string.IsNullOrEmpty(accountNumber) || !_storage.ContainsKey(accountNumber))
                return false;

            _storage.Remove(accountNumber);
            return true;
        }

        public static int Count => _storage.Count;
    }
}
