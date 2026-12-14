namespace DZ10
{
    public class BankAccount : IBankAccount
    {
        private string _accountNumber;
        private decimal _balance;
        private BankAccountType _accountType;

        public string AccountNumber => _accountNumber;
        public decimal Balance => _balance;
        public BankAccountType AccountType => _accountType;

        internal void SetBalance(decimal newBalance)
        {
            _balance = newBalance;
        }
        internal BankAccount(string accountNumber, BankAccountType accountType)
        {
            _accountNumber = accountNumber;
            _accountType = accountType;
            _balance = 0m;
        }

        internal BankAccount(string accountNumber, BankAccountType accountType, decimal initialBalance)
        {
            _accountNumber = accountNumber;
            _accountType = accountType;
            _balance = initialBalance;
        }

        public void FillData(string accountNumber, BankAccountType accountType, decimal balance)
        {
            _accountNumber = accountNumber;
            _accountType = accountType;
            _balance = balance;
        }

        public override string ToString()
        {
            return $"Счет №{_accountNumber} | Тип: {_accountType} | Баланс: {_balance:C}";
        }
    }
}