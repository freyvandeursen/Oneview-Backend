using DataAccess.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Context
{
    internal class Database : DbContext
    {
        private readonly IConfiguration? _configuration;
        public DbSet<DBVersion> Versions { get; set; }
        public DbSet<Customer> Customers { get; set; }

        public Database(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Database(DbContextOptions<Database> options)
            : base(options)
        {
            _configuration = null;
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured && _configuration != null)
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
                optionsBuilder.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
            }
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