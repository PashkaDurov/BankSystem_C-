namespace BankSystem.Models
{
    public class BankAccount
    {
        public int AccountId { get; set; }
        public int ClientId { get; set; }
        public decimal Balance { get; set; }
        public string Valuta { get; set; } = "";
        public bool IsBlocked { get; set; }
    }
}