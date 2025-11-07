// using Microsoft.EntityFrameworkCore;
// using PhoneBookApp.Models;

// namespace PhoneBookApp.Data
// {
//     public class ApplicationDbContext : DbContext
//     {
//         public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
//         {
//         }

//         public DbSet<Contact> Contacts { get; set; }
//         public DbSet<ContactImage> ContactImages { get; set; }

//         protected override void OnModelCreating(ModelBuilder modelBuilder)
//         {
//             // ایجاد ایندکس یونیک برای شماره همراه
//             modelBuilder.Entity<Contact>()
//                 .HasIndex(c => c.Mobile)
//                 .IsUnique();

//             // رابطه یک به یک بین Contact و ContactImage
//             modelBuilder.Entity<Contact>()
//                 .HasOne(c => c.Image)
//                 .WithOne(ci => ci.Contact)
//                 .HasForeignKey<ContactImage>(ci => ci.ContactId);

//             base.OnModelCreating(modelBuilder);
//         }
//     }
// }

using Microsoft.EntityFrameworkCore;
using PhoneBookApp.Models;

namespace PhoneBookApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactImage> ContactImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ایجاد ایندکس یونیک برای شماره همراه
            modelBuilder.Entity<Contact>()
                .HasIndex(c => c.Mobile)
                .IsUnique();

            // رابطه یک به یک بین Contact و ContactImage
            modelBuilder.Entity<Contact>()
                .HasOne(c => c.Image)
                .WithOne(ci => ci.Contact)
                .HasForeignKey<ContactImage>(ci => ci.ContactId);

            // پیکربندی خاص SQLite برای ستون‌های BLOB
            modelBuilder.Entity<ContactImage>()
                .Property(ci => ci.ImageData)
                .HasColumnType("BLOB");

            base.OnModelCreating(modelBuilder);
        }
    }
}