namespace MyAcademy_IdentityEmail.Entities
{
    public enum RecipientType
    {
        To = 0,
        Cc = 1
    }

    public class MessageRecipient
    {
        public int MessageRecipientId { get; set; }

        public int MessageId { get; set; }
        public Message Message { get; set; } = null!;

        public string ReceiverId { get; set; } = string.Empty;
        public AppUser Receiver { get; set; } = null!;

        public RecipientType Type { get; set; } = RecipientType.To;

        public bool IsRead { get; set; }
        public DateTime? ReadDate { get; set; }
        public bool IsStarred { get; set; }
        public bool IsDeleted { get; set; }
    }
}