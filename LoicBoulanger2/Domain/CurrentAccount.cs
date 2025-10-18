namespace LoïcBoulanger2.Domain;

public class CurrentAccount(string Number, double Balance, Person Owner) : Account
{ // --- Propriétés publiques ---
    public double CreditLine { get; set; }           // Découvert autorisé
 

    // --- Constructeur ---
   
    CreditLine = creditLine; }

    

    // --- Méthode pour retirer de l'argent ---
    public void overide Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Le montant du retrait doit être positif.");
            return;
        }

        if (Balance - amount < -CreditLine)
        {
               Console.WriteLine("Fonds insuffisants. Retrait refusé.");
            return;
        }

        Balance -= amount;
        Console.WriteLine($"Retrait de {amount:C} effectué. Nouveau solde : {Balance:C}");
    }
}