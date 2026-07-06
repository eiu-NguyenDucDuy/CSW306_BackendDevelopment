namespace BookManagement.Models
{
    public class Message
    {
        public int Id { get; set; }

        public int SenderId { get; set; }

        public int? ReceiverId { get; set; }

        public string? RoomName { get; set; }

        public string MessageBody { get; set; }

        public byte MessageType { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
