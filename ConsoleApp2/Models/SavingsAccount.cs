public class SavingsAccount : BankAccount
{
    public SavingsAccount(string id, string name, decimal balance)
        : base(id, name, balance) { }

    public override decimal CalculateInterest()
    {
        return Balance * 0.05m;
    }
}