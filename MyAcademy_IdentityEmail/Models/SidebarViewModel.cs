using MyAcademy_IdentityEmail.Entities;

namespace MyAcademy_IdentityEmail.Models
{
    public class SidebarViewModel
    {
        public int UnreadCount { get; set; }
        public int DraftCount { get; set; }
        public int StarredCount { get; set; }
        public List<Category> Categories { get; set; } = new();
    }
}