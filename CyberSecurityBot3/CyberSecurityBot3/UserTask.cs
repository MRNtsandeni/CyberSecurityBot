using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;


//WPF Entity Framework Core 5 - SQLite by Learning with Rodo - https://youtu.be/Jwkxxbc7BSw?si=ByFVGQf7Z4vdebMo
//Gemini, 2026 

namespace CyberSecurityBot3
{
    internal class UserTask
    {
        [Key] // Primary Key (TaskId)
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; } = false;


    }
}

//WPF Entity Framework Core 5 - SQLite by Learning with Rodo - https://youtu.be/Jwkxxbc7BSw?si=ByFVGQf7Z4vdebMo
//Gemini, 2026 
