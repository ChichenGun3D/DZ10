namespace DZ10.Bank
{
    public interface IBankAccount
    {
        string AccountNumber { get; }
        decimal Balance { get; }
        string OwnerName { get; }
        string AccountType { get; }
    }
}
