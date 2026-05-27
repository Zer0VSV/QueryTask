using Microsoft.EntityFrameworkCore;
using QueryTask.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QueryTask.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MyDatabase;Trusted_Connection=True;TrustServerCertificate=True;");
        }

    }
}

