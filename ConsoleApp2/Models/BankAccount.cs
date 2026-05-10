public abstract class BankAccount : IAccount
{
    private readonly string _id;
    private string _ownerName;
    private decimal _balance;

    public string Id => _id;

    public string OwnerName
    {
        get => _ownerName;
        set => _ownerName = value;
    }

    public decimal Balance
    {
        get => _balance;
        protected set => _balance = value;
    }

    public delegate void TransactionHandler(string message);
    public event TransactionHandler OnLowBalance;

    protected BankAccount(string id, string ownerName, decimal balance)
    {
        _id = id;
        _ownerName = ownerName;
        _balance = balance;
    }

    public virtual void Deposit(decimal amount)
    {
        if (!Validation.IsValidAmount(amount)) return;
        Balance += amount;
    }

    public virtual void Withdraw(decimal amount)
    {
        if (!Validation.IsValidAmount(amount)) return;

        if (Balance - amount < 100)
        {
            OnLowBalance?.Invoke("Low balance warning!");
        }

        Balance -= amount;
    }

    public decimal GetBalance() => Balance;

    public abstract decimal CalculateInterest();
}