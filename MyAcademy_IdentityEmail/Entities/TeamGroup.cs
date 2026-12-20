namespace MyAcademy_IdentityEmail.Entities
{
    public class TeamGroup
    {
        public int TeamGroupId { get; set; }
        public string Name { get; set; } = string.Empty;

        public string OwnerId { get; set; } = string.Empty;
        public AppUser Owner { get; set; } = null!;

        public string MemberEmails { get; set; } = string.Empty;
    }
}