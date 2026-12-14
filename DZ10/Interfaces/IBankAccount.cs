namespace DZ10.Interfaces
{
    public interface IBankAccount
    {
        string AccountNumber { get; }
        decimal Balance { get; }
        string OwnerName { get; }
        string AccountType { get; }
    }
}