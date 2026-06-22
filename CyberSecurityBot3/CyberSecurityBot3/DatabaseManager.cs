using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// WPF Entity Framework Core 5 - SQLite by Learning with Rodo - https://youtu.be/Jwkxxbc7BSw?si=ByFVGQf7Z4vdebMo
// Reference: Andrew TroelSen and Phil Japikse Pro C# 10 with .NET 6
// Gemini, 2026 
namespace CyberSecurityBot3
{
    internal class DatabaseManager
    {
        // Adds task to database file 
        public bool AddTask(string title, string description, DateTime? reminderDate)
        {
            try
            {
                using (var context = new CDbContext())
                {
                    // This creates the database file automatically if the file doesn't exist 
                    context.Database.EnsureCreated();

                    var newTask = new UserTask
                    {
                        Title = title,
                        Description = description,
                        ReminderDate = reminderDate
                    };

                    context.UserTasks.Add(newTask);
                    context.SaveChanges(); // Saves changes to the .db file
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Displays tasks in the file 
        public List<string> GetAllTasks()
        {
            var tasksList = new List<string>();

            using (var context = new CDbContext())
            {
                context.Database.EnsureCreated();

                // Shows tasks that still need to be completed 
                var activeTasks = context.UserTasks
                                         .Where(t => t.IsCompleted == false)
                                         .ToList();

                foreach (var task in activeTasks)
                {
                    string reminder = task.ReminderDate.HasValue
                        ? task.ReminderDate.Value.ToString("yyyy-MM-dd HH:mm")
                        : "No reminder";

                    tasksList.Add($"[{task.TaskId}] {task.Title}: {task.Description} (Due: {reminder})");
                }
            }

            return tasksList;
        }

        // Updates the task status 
        public bool MarkTaskAsCompleted(int taskId)
        {
            using (var context = new CDbContext())
            {
                var task = context.UserTasks.Find(taskId);
                if (task != null)
                {
                    task.IsCompleted = true;
                    context.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        // Permanently removes a task from the database file
        public bool DeleteTask(int taskId)
        {
            //Used to properly handle errors without crashing the app
            try
            {
                using (var context = new CDbContext())
                {
                    // Looks for the task using its unique primary key
                    var task = context.UserTasks.Find(taskId);

                    if (task != null)
                    {
                        // Remove the row object from the collection
                        context.UserTasks.Remove(task);

                        // Commit changes to the local file
                        context.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                // Simple debug log tracking for the output stream
                Console.WriteLine("SQLite Engine Delete Error: " + ex.Message);
                return false;
            }
        }
    }
}
// WPF Entity Framework Core 5 - SQLite by Learning with Rodo - https://youtu.be/Jwkxxbc7BSw?si=ByFVGQf7Z4vdebMo
// Reference: Andrew TroelSen and Phil Japikse Pro C# 10 with .NET 6
// Gemini, 2026