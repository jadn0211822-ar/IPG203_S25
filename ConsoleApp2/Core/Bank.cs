public class Bank
{
    private List<BankAccount> accounts = new List<BankAccount>();

    public static int TotalAccounts { get; private set; }

    public void AddAccount(BankAccount account)
    {
        accounts.Add(account);
        TotalAccounts++;
    }

    public void ShowAllBalances()
    {
        foreach (var acc in accounts)
        {
            Console.WriteLine($"{acc.OwnerName} -> {acc.GetBalance()}");
        }
    }

    public void ApplyInterest()
    {
        foreach (var acc in accounts)
        {
            Console.WriteLine($"Interest: {acc.CalculateInterest()}");
        }
    }
}