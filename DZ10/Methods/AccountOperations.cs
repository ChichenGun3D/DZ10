using System;
using DZ10.Interfaces;

namespace DZ10.Methods
{
    public static class AccountOperations
    {
        public static void Deposit(this IBankAccount account, decimal amount)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            AccountValidator.ValidateAmount(amount, "Пополнение");

            if (account is BankAccounts.BankAccount bankAccount)
            {
                bankAccount.Balance += amount;
            }
            else
            {
                throw new NotSupportedException("Неподдерживаемый тип счета.");
            }
        }

        public static void Withdraw(this IBankAccount account, decimal amount)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            AccountValidator.ValidateWithdraw(amount, account.Balance);

            if (account is BankAccounts.BankAccount bankAccount)
            {
                bankAccount.Balance -= amount;
            }
            else
            {
                throw new NotSupportedException("Неподдерживаемый тип счета.");
            }
        }

        // Вывод информации о счете
        public static string GetAccountInfo(this IBankAccount account)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            return $"Счет №{account.AccountNumber} | Владелец: {account.OwnerName} | Тип: {account.AccountType} | Баланс: {account.Balance:C}";
        }
    }
}
