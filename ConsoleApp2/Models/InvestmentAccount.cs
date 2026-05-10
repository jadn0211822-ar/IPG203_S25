public class InvestmentAccount : BankAccount
{
    public InvestmentAccount(string id, string name, decimal balance)
        : base(id, name, balance) { }

    public override decimal CalculateInterest()
    {
        return Balance * 0.1m;
    }
}