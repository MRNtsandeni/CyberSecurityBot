using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

//WPF Entity Framework Core 5 - SQLite by Learning with Rodo - https://youtu.be/Jwkxxbc7BSw?si=ByFVGQf7Z4vdebMo
//Gemini, 2026 

namespace CyberSecurityBot3
{
    internal class CDbContext : DbContext
    {
        // Represents table inside the database file
        public DbSet<UserTask> UserTasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // This creates a file named 'Crush Database.db' inside the project folder automatically
            optionsBuilder.UseSqlite("Data Source=CrushDatabase.db");
        }
    }
}

//WPF Entity Framework Core 5 - SQLite by Learning with Rodo - https://youtu.be/Jwkxxbc7BSw?si=ByFVGQf7Z4vdebMo
// Reference: Andrew TroelSen and Phil Japikse Pro C# 10 with .NET 6
//Gemini, 2026 
