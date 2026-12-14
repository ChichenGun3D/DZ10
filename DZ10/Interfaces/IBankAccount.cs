namespace DZ10
{
    public interface IBankAccount
    {
        string AccountNumber { get; }
        decimal Balance { get; }
        BankAccountType AccountType { get; }
    }
}