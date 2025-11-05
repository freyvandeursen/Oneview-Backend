using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Model;

namespace DataAccess.Context
{
    internal class DBData : DbContext
    {
        internal DBData()
        {
            bool created = Database.EnsureCreated();
            Console.WriteLine($"Database created: {created}");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
<<<<<<< HEAD
            string server = "localhost";
=======
            string server = "oneview-db";
            //string server = "mssql.local";
>>>>>>> e9d4ec6d995f1f661d9a8d0ac5e7829016a3337d
            string database = "OneView";
            string user = "OneViewApp";
            string password = "LiC8ri7NVyQj8kifxuwJ";
            string connectionString = $"Server={server};Database={database};User Id={user};Password={password};Encrypt=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(connectionString);
            optionsBuilder.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DataAccess.Model.DBVersion>(entity =>
            {
                entity.ToTable("Versions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.VersionNo).IsRequired();
                entity.Property(e => e.IssueID).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ReleaseDate).IsRequired();

                entity.HasIndex(e => e.VersionNo).IsUnique(); // To avoid duplicate versions
            });

            modelBuilder.Entity<DBVersion>().HasData(
                new DBVersion
                {
                    Id = 1,
                    VersionNo = 0,
                    IssueID = "#39",
                    ReleaseDate = DateTime.Now
                });
        }

        public DbSet<DataAccess.Model.DBVersion> Versions { get; set; }
        public DbSet<DataAccess.Model.Customer> Customers { get; set; }
    }
}
