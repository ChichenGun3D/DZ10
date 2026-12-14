using System.Collections;

namespace DZ10.Bank
{
    public class BankAccountFactory
    {
        private readonly Hashtable _accounts = new Hashtable();
        private int _counter = 1000;

        private string GenerateAccountNumber()
        {
            _counter++;
            return $"ACC-{_counter}";
        }

        public string CreateAccount(string ownerName, string accountType = "Стандартный")
        {
            string accountNumber = GenerateAccountNumber();
            var account = new BankAccount(accountNumber, ownerName, accountType);
            _accounts.Add(accountNumber, account);
            return accountNumber;
        }

        public string CreateAccount(string ownerName, string accountType, decimal initialBalance)
        {
            AccountRules.ValidateInitialBalance(initialBalance);

            string accountNumber = GenerateAccountNumber();
            var account = new BankAccount(accountNumber, ownerName, accountType, initialBalance);
            _accounts.Add(accountNumber, account);
            return accountNumber;
        }

        public IBankAccount GetAccount(string accountNumber)
        {
            if (string.IsNullOrEmpty(accountNumber) || !_accounts.ContainsKey(accountNumber))
                return null;

            return (IBankAccount)_accounts[accountNumber];
        }

        public bool CloseAccount(string accountNumber)
        {
            if (string.IsNullOrEmpty(accountNumber) || !_accounts.ContainsKey(accountNumber))
                return false;

            _accounts.Remove(accountNumber);
            return true;
        }

        public int AccountsCount => _accounts.Count;
    }
}