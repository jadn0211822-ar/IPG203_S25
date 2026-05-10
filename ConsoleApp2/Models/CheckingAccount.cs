public class CheckingAccount : BankAccount
{
    public CheckingAccount(string id, string name, decimal balance)
        : base(id, name, balance) { }

    public override decimal CalculateInterest()
    {
        return Balance * 0.01m;
    }
}