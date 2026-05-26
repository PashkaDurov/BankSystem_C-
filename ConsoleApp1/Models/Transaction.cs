namespace BankSystem.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int AccountId { get; set; }
        public string Tip { get; set; } = "";
        public decimal Summa { get; set; }
        public DateTime Data { get; set; }
        public string Opisanie { get; set; } = "";
    }
}