namespace LoïcBoulanger2.Domain;

public class SavingAccount : Account
{
    public DateTime DateLastWithdraw { get; set; }

    public SavingAccount(string number, Person owner, double creditLine = 0)
        : base(number, owner, creditLine)
    {
    }
}