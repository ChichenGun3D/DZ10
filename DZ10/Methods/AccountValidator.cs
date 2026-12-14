using System;

namespace DZ10.Methods
{
    public static class AccountValidator
    {
        public static void ValidateAmount(decimal amount, string operationName)
        {
            if (amount <= 0)
                throw new ArgumentException($"Сумма операции '{operationName}' должна быть больше нуля.", nameof(amount));
        }

        public static void ValidateWithdraw(decimal amount, decimal currentBalance)
        {
            ValidateAmount(amount, "Снятие");
            if (amount > currentBalance)
                throw new InvalidOperationException("Недостаточно средств на счете.");
        }

        public static void ValidateInitialBalance(decimal initialBalance)
        {
            if (initialBalance < 0)
                throw new ArgumentException("Начальный баланс не может быть отрицательным.", nameof(initialBalance));
        }
    }
}