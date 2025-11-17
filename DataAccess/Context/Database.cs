using DataAccess.Model;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context {
    internal class Database : DbContext {
        public DbSet<DBVersion> Versions { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        public Database(DbContextOptions<Database> options) : base(options) {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {

            modelBuilder.Entity<DBVersion>(entity => {
                entity.ToTable("Versions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.VersionNo).IsRequired();
                entity.Property(e => e.IssueID).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ReleaseDate).IsRequired();

                entity.HasIndex(e => e.VersionNo).IsUnique(); // To avoid duplicate versions
            });

            modelBuilder.Entity<Customer>(entity => {
                entity.ToTable("Customers");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CustomerId).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Address).IsRequired();
            });

            modelBuilder.Entity<Contact>(entity => {
                entity.ToTable("Contacts");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CustomerId).IsRequired();
                entity.Property(e => e.Name).IsRequired();
            });

        }
    }
}