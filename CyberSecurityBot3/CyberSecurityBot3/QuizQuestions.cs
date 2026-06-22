using System;
using System.Collections.Generic;
using System.Text;

//WPF Entity Framework Core 5 - SQLite by Learning with Rodo - https://youtu.be/Jwkxxbc7BSw?si=ByFVGQf7Z4vdebMo
//Gemini, 2026 

namespace CyberSecurityBot3
{
    internal class QuizQuestions
    {
        public string QuestionText { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new List<string>(); // Empty for True/False
        public string CorrectAnswer { get; set; } = string.Empty; // "A", "B", "C", "D" or "True", "False"
        public string Explanation { get; set; } = string.Empty;
        public bool IsMultipleChoice => Options != null && Options.Count > 0;
    }
}
