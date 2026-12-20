using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyAcademy_IdentityEmail.Entities;

namespace MyAcademy_IdentityEmail.Context
{
    public class EmailContext:IdentityDbContext<AppUser>
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-R5ABFFE\\SQLEXPRESS;Database=IdentityEmailDbNight;integrated security=true;trust server certificate=true");
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Gönderen silinirse mesajları otomatik silinmesin
            builder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Mesaj silinirse alıcı satırları da silinsin
            builder.Entity<MessageRecipient>()
                .HasOne(r => r.Message)
                .WithMany(m => m.Recipients)
                .HasForeignKey(r => r.MessageId)
                .OnDelete(DeleteBehavior.Cascade);

            // Alıcı kullanıcı silinirse otomatik silme olmasın
            builder.Entity<MessageRecipient>()
                .HasOne(r => r.Receiver)
                .WithMany()
                .HasForeignKey(r => r.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Etiket silinirse mesaj kalsın, sadece etiketi boşalsın
            builder.Entity<Message>()
                .HasOne(m => m.Category)
                .WithMany(c => c.Messages)
                .HasForeignKey(m => m.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "İş" },
                new Category { CategoryId = 2, CategoryName = "Kişisel" },
                new Category { CategoryId = 3, CategoryName = "Eğitim" },
                new Category { CategoryId = 4, CategoryName = "Önemli" },
                new Category { CategoryId = 5, CategoryName = "Finans" },
                new Category { CategoryId = 6, CategoryName = "Sosyal" }
            );
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageRecipient> MessageRecipients { get; set; }
        public DbSet<TeamGroup> TeamGroups { get; set; }
    }
}
