using System;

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

        public static bool operator ==(BankAccount left, BankAccount right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._accountNumber == right._accountNumber
                && left._accountType == right._accountType
                && left._balance == right._balance;
        }

        public static bool operator !=(BankAccount left, BankAccount right)
        {
            return !(left == right);
        }

        public override bool Equals(object obj)
        {
            if (obj is BankAccount other)
                return this == other;

            return false;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (_accountNumber != null ? _accountNumber.GetHashCode() : 0);
                hash = hash * 23 + _accountType.GetHashCode();
                hash = hash * 23 + _balance.GetHashCode();
                return hash;
            }
        }

        public override string ToString()
        {
            return $"Счет №{_accountNumber} | Тип: {_accountType} | Баланс: {_balance:C}";
        }
    }
}