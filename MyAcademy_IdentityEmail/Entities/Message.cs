namespace MyAcademy_IdentityEmail.Entities
{
    public class Message
    {
        public int MessageId { get; set; }

        public string SenderId { get; set; } = string.Empty;
        public AppUser Sender { get; set; } = null!;

        public string Subject { get; set; } = string.Empty;
        public string MessageDetail { get; set; } = string.Empty;
        public DateTime SendDate { get; set; }

        public bool IsDraft { get; set; }
        public bool IsDeletedBySender { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public List<MessageRecipient> Recipients { get; set; } = new();
    }
}