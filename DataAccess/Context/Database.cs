using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Model;
using Microsoft.Extensions.Configuration;

namespace DataAccess.Context
{
    internal class Database : DbContext
    {
        private readonly IConfiguration _configuration;
        public DbSet<DBVersion> Versions { get; set; }
        public DbSet<Customer> Customers { get; set; }

        public Database(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString);
            optionsBuilder.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<DBVersion>(entity =>
            {
                entity.ToTable("Versions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.VersionNo).IsRequired();
                entity.Property(e => e.IssueID).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ReleaseDate).IsRequired();

                entity.HasIndex(e => e.VersionNo).IsUnique(); // To avoid duplicate versions
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CustomerId).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Address).IsRequired();
            });

        }
    }
}
