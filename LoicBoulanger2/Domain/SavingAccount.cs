namespace LoïcBoulanger2.Domain;

public class SavingAccount(string Number, double Balance, Person Owner) : Account 
{
    // --- Propriétés publiques ---
    
    public DateTime DateLastWithdraw {get; set;} 
    
    
}