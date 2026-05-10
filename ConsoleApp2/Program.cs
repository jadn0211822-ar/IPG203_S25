class Program
{
    static void Main()
    {
        Bank bank = new Bank();

        var acc1 = new SavingsAccount("A1", "John", 1000);
        var acc2 = new CheckingAccount("A2", "Ali", 500);
        var acc3 = new InvestmentAccount("A3", "Sara", 2000);

        acc1.OnLowBalance += Logger.Log;

        bank.AddAccount(acc1);
        bank.AddAccount(acc2);
        bank.AddAccount(acc3);

        acc1.Withdraw(950); // triggers event

        bank.ShowAllBalances();
        bank.ApplyInterest();

        Console.WriteLine($"Total Accounts: {Bank.TotalAccounts}");
    }
}