namespace BankSystem.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Imya { get; set; } = "";
        public string Familiya { get; set; } = "";
        public string Pasport { get; set; } = "";
        public string Telefon { get; set; } = "";
        public bool IsBlocked { get; set; }
    }
}