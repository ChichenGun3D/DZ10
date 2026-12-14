namespace DZ10
{
    public interface IBankAccount
    {
        string AccountNumber { get; }
        BankAccountType AccountType { get; }
        decimal Balance { get; }
    }

    public enum BankAccountType
    {
        Checking,   // Расчетный
        Savings,    // Сберегательный
        Deposit,    // Депозитный
        Credit      // Кредитный
    }
}