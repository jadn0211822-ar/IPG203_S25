public static class Validation
{
    public static bool IsValidAmount(decimal amount)
    {
        return amount > 0;
    }

    public static bool IsValidName(string name)
    {
        return !string.IsNullOrWhiteSpace(name);
    }
}