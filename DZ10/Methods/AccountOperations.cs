using System;

namespace DZ10
{
    public static class AccountOperations
    {
        public static void Deposit(this IBankAccount account, decimal amount)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            AccountRules.ValidateAmount(amount, "Пополнение");

            if (account is BankAccount bankAccount)
                bankAccount.SetBalance(bankAccount.Balance + amount);
            else
                throw new NotSupportedException("Неподдерживаемый тип счета.");
        }

        public static void Withdraw(this IBankAccount account, decimal amount)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            AccountRules.ValidateWithdraw(amount, account.Balance);

            if (account is BankAccount bankAccount)
                bankAccount.SetBalance(bankAccount.Balance - amount);
            else
                throw new NotSupportedException("Неподдерживаемый тип счета.");
        }

        public static string GetAccountInfo(this IBankAccount account)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            return $"Счет №{account.AccountNumber} | Тип: {account.AccountType} | Баланс: {account.Balance:C}";
        }
    }
}