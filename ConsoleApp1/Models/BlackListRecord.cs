namespace BankSystem.Models
{
    public class BlackListRecord
    {
        public int RecordId { get; set; }
        public int ClientId { get; set; }
        public string Prichina { get; set; } = "";
        public DateTime DataBlokirovki { get; set; }
    }
}