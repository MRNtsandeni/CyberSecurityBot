using System;
using System.Collections.Generic;

namespace CyberSecurityBot3
{
    // Reference: Andrew TroelSen and Phil Japikse Pro C# 10 with .NET 6
    // Gemini, 2026

    internal class ChatBotLogic
    {
        //--Memory Recall & Introduction State--
        public string UserName { get; set; } = "Dude/Dudette";
        public bool HasIntroduced { get; set; } = false;
        public string FavTopic { get; set; } = "";
        private string lastTopic = "";

        // ================= NEW CONVERSATIONAL TASK STATES =================
        // Tracks what step of task creation the user is currently completing
        public enum TaskState { Idle, AwaitingDetails, AwaitingReminderChoice, AwaitingDaysCount }
        public TaskState CurrentTaskState { get; set; } = TaskState.Idle;

        // Temporary storage properties to hold data during multi-turn chats
        public string TempTaskTitle { get; set; } = string.Empty;
        public string TempTaskDescription { get; set; } = string.Empty;
        public DateTime? TempReminderDate { get; set; } = null;
        // ==================================================================

        private Dictionary<string, List<string>> conversationData;
        private List<string> lingoResponses = new List<string>
        {
            "Oh, I didn't know you were chill like that!",
            "Whoa, you're speaking my language now, dude!",
            "Righteous! You've got the surfer spirit."
        };

        private Random rng = new Random();

        public ChatBotLogic()
        {
            conversationData = new Dictionary<string, List<string>>
            {
                { "phishing", new List<string> {
                    "Check the sender's email address for typos like 'g00gle.com' instead of 'google.com'.",
                    "Never click 'Unsubscribe' in a suspicious email; it just tells scammers your email is active.",
                    "Banks will never ask for your PIN or password via email. Stay righteous!",
                    "Hover your mouse over links to see the real destination before clicking."
                }},
                { "password", new List<string> {
                    "Use 8+ characters, numbers, and symbols. Make it as complex as a triple backflip!",
                    "Treat your password like a surfboard—don't let others ride it!",
                    "Use a different password for every site. Don't let one wipeout sink your whole fleet.",
                    "Passwords are like toothbrushes: pick a good one and don't share it with anyone.",
                    "Use a VPN on public Wi-Fi.",
                    "Always check for the padlock icon and HTTPS on url link or search bar.",
                    "Make sure to stay away from fishy sites."
                }}
            };
        }

        public string GetResponse(string input)
        {
            string lowInput = input.ToLower();

            // ================= CONVERSATIONAL TASK STATE ENGINE =================

            // STEP 1 FALLBACK: User just type "yes" or random things while out of context
            if (CurrentTaskState == TaskState.AwaitingDetails)
            {
                if (input.Contains("-"))
                {
                    string[] parts = input.Split(new char[] { '-' }, 2);
                    TempTaskTitle = parts[0].Trim();
                    TempTaskDescription = parts[1].Trim();
                }
                else
                {
                    TempTaskTitle = input;
                    TempTaskDescription = "Added via conversational shell tracking.";
                }

                CurrentTaskState = TaskState.AwaitingReminderChoice;
                return "Do you want to add a reminder for this task, dude?";
            }

            // STEP 2: User answers whether they want a specific due date reminder
            if (CurrentTaskState == TaskState.AwaitingReminderChoice)
            {
                if (lowInput.Contains("yes") || lowInput.Contains("yeah") || lowInput.Contains("sure"))
                {
                    CurrentTaskState = TaskState.AwaitingDaysCount;
                    return "Radical! How many days from now should I alert you? (e.g., '3 days from now' or just type the number '3')";
                }
                else
                {
                    // User says no, signal MainWindow to save immediately with no date
                    CurrentTaskState = TaskState.Idle;
                    TempReminderDate = null;
                    return "SAVE_TASK_SIGNAL_NO_DATE";
                }
            }

            // STEP 3: User specifies the timeframe window configuration
            if (CurrentTaskState == TaskState.AwaitingDaysCount)
            {
                int days = 1; // Fallback default

                // Extract digits cleanly from user phrase inputs
                string digits = new string(input.Where(char.IsDigit).ToArray());
                if (!string.IsNullOrEmpty(digits) && int.TryParse(digits, out int parsedDays))
                {
                    days = parsedDays;
                }

                TempReminderDate = DateTime.Now.AddDays(days);
                CurrentTaskState = TaskState.Idle;

                return "SAVE_TASK_SIGNAL_WITH_DATE";
            }

            // TRIGGER: Initial declaration interception to start the interactive workflow loop
            if (lowInput.Contains("add a task") || lowInput.Contains("create a task") || lowInput.Contains("new task"))
            {
                CurrentTaskState = TaskState.AwaitingDetails;
                return "Sure! What do you want to do? Format it like: 'Title - Description' so I can register it cleanly.";
            }

 

            // Standard Conversational Routing Rules
            if (lowInput.Contains("tell me more") || lowInput.Contains("another tip"))
            {
                if (lastTopic == "password") return "Ok Cool, here's more: " + GetRandomTip("password");
                if (lastTopic == "phishing") return "Looks like we're catching the wave! Here's more: " + GetRandomTip("phishing");
                return "What do you want more tips on? Security, Passwords or phishing?";
            }

            if (lowInput.Contains("what is my favorite topic") || lowInput.Contains("what do i like"))
            {
                if (string.IsNullOrEmpty(FavTopic))
                    return "You haven't told me what you're into yet! Is it passwords or phishing?";

                return $"You told me you're interested in {FavTopic}, dude! It's a crucial part of staying safe.";
            }

            if (lowInput.Contains("your name") || lowInput.Contains("nemo"))
            {
                return "The cool totally tubular dude that made me got my rad name from Nemo. " +
                       "Crush is the name of his favourite character in that movie!";
            }

            if (lowInput.Contains("privacy") || lowInput.Contains("security") || lowInput.Contains("password"))
            {
                lastTopic = "password";
                if (string.IsNullOrEmpty(FavTopic)) FavTopic = "passwords";
                return $"Righteous! Here's a security tip: {GetRandomTip("password")}";
            }

            if (lowInput.Contains("phishing") || lowInput.Contains("scam") || lowInput.Contains("email"))
            {
                lastTopic = "phishing";
                if (string.IsNullOrEmpty(FavTopic)) FavTopic = "phishing";
                return $"Gnarly threat! {GetRandomTip("phishing")}";
            }

            if (lowInput.Contains("scared") || lowInput.Contains("worried") || lowInput.Contains("hacked"))
            {
                return $"Take a deep breath, {UserName}. The digital riptide can be scary, but I'm your lifeguard. Ready to help when needed.";
            }

            if (lowInput.Contains("thanks") || lowInput.Contains("thank you") || lowInput.Contains("ok, thanks"))
            {
                return $"Anytime, {UserName}. I've got your back .";
            }

            if (lowInput.Contains("gnarly") || lowInput.Contains("tubular") || lowInput.Contains("radical") || lowInput.Contains("shred"))
            {
                return lingoResponses[rng.Next(lingoResponses.Count)];
            }

            if (lowInput == "exit" || lowInput == "peace dude" || lowInput == "peace" || lowInput == "bye" || lowInput == "later" || lowInput == "later man" || lowInput == "quit")
            {
                return "EXIT_SIGNAL";
            }

            return "Whoa dude, that wave is a bit messy. Can you rephrase? Try asking about my 'name', 'passwords', or say 'add a task'.";
        }

        private string GetRandomTip(string key)
        {
            return conversationData[key][rng.Next(conversationData[key].Count)];
        }
    }
}

// Reference: Andrew TroelSen and Phil Japikse Pro C# 10 with .NET 6
// Gemini, 2026