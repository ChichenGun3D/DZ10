using DZ10.Interfaces;

namespace DZ10.BankAccounts
{
    public class BankAccount : IBankAccount
    {
        public string AccountNumber { get; }
        public decimal Balance { get; internal set; }
        public string OwnerName { get; }
        public string AccountType { get; }
        internal BankAccount(string accountNumber, string ownerName, string accountType)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            AccountType = accountType;
            Balance = 0m;
        }
        internal BankAccount(string accountNumber, string ownerName, string accountType, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            AccountType = accountType;
            Balance = initialBalance;
        }

        public override string ToString()
        {
            return $"Счет №{AccountNumber} | Владелец: {OwnerName} | Тип: {AccountType} | Баланс: {Balance:C}";
        }
    }
}
