namespace BookManagement.Models
{
    public class HistoryLog
    {
        public int Id { get; set; }

        public string Action { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
