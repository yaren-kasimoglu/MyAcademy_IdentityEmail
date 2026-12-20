namespace MyAcademy_IdentityEmail.Models
{
    public class DashboardViewModel
    {
        public string FullName { get; set; } = string.Empty;

        public int InboxCount { get; set; }
        public int UnreadCount { get; set; }
        public int SentCount { get; set; }
        public int DraftCount { get; set; }
        public int StarredCount { get; set; }
        public int TrashCount { get; set; }

        // Son 7 gün grafiği
        public List<string> DayLabels { get; set; } = new();
        public List<int> ReceivedPerDay { get; set; } = new();
        public List<int> SentPerDay { get; set; } = new();

        // Etiket grafiği
        public List<string> CategoryNames { get; set; } = new();
        public List<int> CategoryCounts { get; set; } = new();
    }
}