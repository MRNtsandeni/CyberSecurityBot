using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberSecurityBot3
{
    internal class ChatBotLogic
    {
        //--Memory Recall & Introduction State--
        public string UserName { get; set; } = "Dude/Dudette";
        public bool HasIntroduced { get; set; } = false;
        public string FavTopic { get; set; } = "";
        private string lastTopic = "";

        // Tracking what step of the task  creation the user is currently completing
        public enum TaskState { Idle, AwaitingDetails, AwaitingReminderChoice, AwaitingDaysCount }
        public TaskState CurrentTaskState { get; set; } = TaskState.Idle;

        // Temporary storage properties to hold data during multi-turn chats
        public string TempTaskTitle { get; set; } = string.Empty;
        public string TempTaskDescription { get; set; } = string.Empty;
        public DateTime? TempReminderDate { get; set; } = null;

        // Quiz mode state 
        public bool IsInQuizMode { get; set; } = false;
        public int CurrentQuestionIndex { get; set; } = 0;
        public int Score { get; set; } = 0;
        private List<QuizQuestions> quizQuestions = new List<QuizQuestions>();
        // -=============

        // tracking list to find out what it did for the user
        private List<string> actionSummaryHistory = new List<string>();

        // Tracks pagination for the 5-10 log rubric requirement
        private int currentLogViewOffset = 0;

        private Dictionary<string, List<string>> conversationData;
        private List<string> lingoResponses = new List<string>
        {
            "Oh, I didn't know you were chill like that!",
            "Whoa, you're speaking my language now, dude!",
            "Righteous! You've got the surfer spirit."
        };

        // Allowsvisual  controls to post events to the central rolling action history
        public void ExternalLogAction(string actionDescription)
        {
            actionSummaryHistory.Add(actionDescription);
        }

        private Random rng = new Random();

        //Tips used when user asks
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

            // Initialize the 11 mixed quiz questions
            InitializeQuizQuestions();
        }

        //Quiz or mini game questions
        private void InitializeQuizQuestions()
        {
            quizQuestions = new List<QuizQuestions>
            {
                new QuizQuestions {
                    QuestionText = "What should you do if you receive an email asking for your password?",
                    Options = new List<string> { "A) Reply with your password", "B) Delete the email", "C) Report the email as phishing", "D) Ignore it" },
                    CorrectAnswer = "C",
                    Explanation = "Correct! Reporting phishing emails helps security teams spot patterns and block future scams."
                },
                new QuizQuestions {
                    QuestionText = "True or False: Using the same strong password across all your systems is perfectly safe.",
                    CorrectAnswer = "False",
                    Explanation = "No way, dude! If one account gets breached, hackers will use automated tools to try those same details everywhere."
                },
                new QuizQuestions {
                    QuestionText = "A stranger calls claiming to be IT support and needs your login token to patch a critical glitch. What is this?",
                    Options = new List<string> { "A) Ransomware", "B) Social Engineering/Vishing", "C) Patch Management", "D) DDoS Attack" },
                    CorrectAnswer = "B",
                    Explanation = "Exactly! Social engineering relies on tricking people into giving up gate credentials voluntarily."
                },
                new QuizQuestions {
                    QuestionText = "True or False: The 'https://' padlock on a browser window means the website's content is 100% safe and trustworthy.",
                    CorrectAnswer = "False",
                    Explanation = "Padlocks only mean the connection is encrypted, dude. Scammers can easily setup encryption on malicious domains too!"
                },
                new QuizQuestions {
                    QuestionText = "What is the best defense layer against unauthorized access to accounts if your password gets leaked?",
                    Options = new List<string> { "A) Multi-Factor Authentication (MFA)", "B) Changing the desktop wallpaper", "C) Turning down screen brightness", "D) Using public guest networks" },
                    CorrectAnswer = "A",
                    Explanation = "Right on! MFA adds a necessary secondary verification code checkpoint that blocks remote attacks."
                },
                new QuizQuestions {
                    QuestionText = "True or False: Urgent threats like 'Your bank account will be closed in 1 hour!' are classic signs of phishing.",
                    CorrectAnswer = "True",
                    Explanation = "Spot on! Attackers use artificial urgency to cause panic so you make quick mistakes."
                },
                new QuizQuestions {
                    QuestionText = "What is it called when an unauthorized person physically follows an employee through a secure doorway?",
                    Options = new List<string> { "A) Tailgating", "B) Phishing", "C) Whaling", "D) Smishing" },
                    CorrectAnswer = "A",
                    Explanation = "Correct! Tailgating is a physical security breach where people bypass entry badge systems."
                },
                new QuizQuestions {
                    QuestionText = "You are working at a coffee shop on a public, open Wi-Fi network. What should you enable to secure your connection traffic?",
                    Options = new List<string> { "A) Airplane Mode", "B) A Virtual Private Network (VPN)", "C) Disk Defragmenter", "D) Blue Light Filter" },
                    CorrectAnswer = "B",
                    Explanation = "Righteous! A VPN creates an encrypted tunnel that shields your data from local data sniffers."
                },
                new QuizQuestions {
                    QuestionText = "Which of the following makes for the most secure password setup?",
                    Options = new List<string> { "A) 'password123'", "B) Your date of birth", "C) A long, unpredictable passphrase mixing letters, numbers, and symbols", "D) Your favorite color" },
                    CorrectAnswer = "C",
                    Explanation = "Tubular! Long passphrases exponentially increase the difficulty for brute-force hacking scripts."
                },
                new QuizQuestions {
                    QuestionText = "True or False: Ransomware is a type of malicious software that encrypts your files and holds them hostage for payment.",
                    CorrectAnswer = "True",
                    Explanation = "Correct. Ransomware locks up critical systems until an encryption key is processed."
                },
                new QuizQuestions {
                    QuestionText = "True or False: 'Shoulder Surfing' refers to looking over someone's shoulder to steal credentials, PINs, or data.",
                    CorrectAnswer = "True",
                    Explanation = "Absolutely! Physical observation is an easy low-tech way to copy down sensitive inputs in public spaces."
                }
            };
        }

        public string GetResponse(string input)
        {
            string lowInput = input.ToLower();

            // Mini game quiz state engine or brain
            if (IsInQuizMode)
            {
                string cleanAnswer = input.Trim().ToUpper();
                QuizQuestions currentQ = quizQuestions[CurrentQuestionIndex];
                string feedback = "";

                bool isCorrect = cleanAnswer == currentQ.CorrectAnswer.ToUpper();
                if (isCorrect)
                {
                    Score++;
                    feedback = $"[CORRECT] 🏄‍ {currentQ.Explanation}";
                }
                else
                {
                    feedback = $"[INCORRECT] 🚨 Bummer! The correct answer was {currentQ.CorrectAnswer}.\n{currentQ.Explanation}";
                }

                CurrentQuestionIndex++;

                if (CurrentQuestionIndex >= quizQuestions.Count)
                {
                    IsInQuizMode = false;
                    int finalScore = Score;

                    Score = 0;
                    CurrentQuestionIndex = 0;

                    string rankMessage = finalScore >= 9
                        ? "Great job! You’re a cybersecurity pro!"
                        : "It's okay, you need to more pratice learing how to surf the waves! \n Try again when you're ready";

                    // Simplified Activity Log Statement
                    actionSummaryHistory.Add($"Finished the quiz with a score of {finalScore}/{quizQuestions.Count}.");

                    return $"{feedback}\n\n================================\n🏁 **QUIZ COMPLETE!**🏁\nYour Final Score: **{finalScore} / {quizQuestions.Count}**\nFeedback: *{rankMessage}*\n================================";
                }

                return $"{feedback}\n\n{GetQuestionString(CurrentQuestionIndex)}";
            }

            if (lowInput.Contains("play quiz") || lowInput.Contains("start quiz") || lowInput.Contains("quiz game") || lowInput.Contains("quiz me") || lowInput.Contains("test me"))
            {
                IsInQuizMode = true;
                CurrentQuestionIndex = 0;
                Score = 0;
                // Simplified Activity Log Statement
                actionSummaryHistory.Add("Started a new cybersecurity quiz.");
                return $"Righteous! Let's kick off the Cybersecurity Quiz Mini-Game. I'll test you on {quizQuestions.Count} questions. Type your answer to lock it in!\n\n{GetQuestionString(0)}";
            }
            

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
                return "Alright dude, how about a reminder, so I can remind you?";
            }

            //Answer for if the user wants a reminder 
            if (CurrentTaskState == TaskState.AwaitingReminderChoice)
            {
                if (lowInput.Contains("yes") || lowInput.Contains("yeah") || lowInput.Contains("sure"))
                {
                    CurrentTaskState = TaskState.AwaitingDaysCount;
                    return "Ok cool! How many days from now should I alert you? (e.g., '3 days from now' or just type the number '3')";
                }
                else
                {
                    // If the user says no task will save without a reminder 
                    CurrentTaskState = TaskState.Idle;
                    TempReminderDate = null;
                    // Simplified Activity Log Statement
                    actionSummaryHistory.Add($"Saved the task '{TempTaskTitle}' with no reminder.");
                    return "SAVE_TASK_SIGNAL_NO_DATE";
                }
            }

            // User specify the time frame
            if (CurrentTaskState == TaskState.AwaitingDaysCount)
            {
                int days = 1; // Default choice

                // Takes digits or number of days from user inputs
                string digits = new string(input.Where(char.IsDigit).ToArray());
                if (!string.IsNullOrEmpty(digits) && int.TryParse(digits, out int parsedDays))
                {
                    days = parsedDays;
                }

                TempReminderDate = DateTime.Now.AddDays(days);
                CurrentTaskState = TaskState.Idle;

                // Simplified Activity Log Statement
                actionSummaryHistory.Add($"Saved the task '{TempTaskTitle}' with a reminder for {days} days from now.");
                return "SAVE_TASK_SIGNAL_WITH_DATE";
            }


            // --- Finding natural language variations use string manippulation 
            if (lowInput.StartsWith("remind me to "))
            {
                string extractedText = System.Text.RegularExpressions.Regex.Replace(input, @"^remind me to ", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();

                if (extractedText.ToLower().EndsWith(" tomorrow."))
                {
                    extractedText = extractedText.Substring(0, extractedText.Length - 10).Trim();
                }
                else if (extractedText.ToLower().EndsWith(" tomorrow"))
                {
                    extractedText = extractedText.Substring(0, extractedText.Length - 9).Trim();
                }

                TempTaskTitle = extractedText;
                TempTaskDescription = "Extracted automatically via NLP syntax identification routing.";
                TempReminderDate = DateTime.Now.AddDays(1);

                // Simplified Activity Log Statement
                actionSummaryHistory.Add($"Set a quick reminder for '{TempTaskTitle}' tomorrow.");
                return $"Reminder set for '{TempTaskTitle}' on tomorrow's date.";
            }

            // Direct Task Generation Pattern matching "add a task to [task detail]"
            if (lowInput.StartsWith("add a task to ") || lowInput.StartsWith("add task to ") || lowInput.StartsWith("create task to ") || lowInput.StartsWith("add task"))
            {
                string extractedText = input;

                if (lowInput.StartsWith("add a task to "))
                    extractedText = System.Text.RegularExpressions.Regex.Replace(extractedText, @"^add a task to ", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                else if (lowInput.StartsWith("add task to "))
                    extractedText = System.Text.RegularExpressions.Regex.Replace(extractedText, @"^add task to ", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                else if (lowInput.StartsWith("create task to "))
                    extractedText = System.Text.RegularExpressions.Regex.Replace(extractedText, @"^create task to ", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                extractedText = extractedText.Trim();

                if (extractedText.EndsWith("."))
                {
                    extractedText = extractedText.TrimEnd('.');
                }

                if (extractedText.ToLower().Contains("two - factor"))
                {
                    extractedText = extractedText.Replace("two - factor", "two-factor");
                }

                TempTaskTitle = extractedText;
                TempTaskDescription = "Extracted automatically via NLP syntax identification routing.";

                // Simplified Activity Log Statement
                actionSummaryHistory.Add($"Created a new task for '{TempTaskTitle}'.");
                CurrentTaskState = TaskState.AwaitingReminderChoice;
                return $"Task added: '{TempTaskTitle}' Would you like to set a reminder for this task?";
            }

            // Tracking action history 
            if (lowInput.Contains("what have you done for me") || lowInput.Contains("recent actions") || lowInput.Contains("summary of actions") || lowInput.Contains("history") || lowInput.Contains("show activity log") || lowInput.Contains("show log") || (lowInput.Contains("show more") && currentLogViewOffset > 0))
            {
                if (actionSummaryHistory.Count == 0)
                {
                    return "I haven't performed any database actions during this session loop yet. ";
                }

                // Reset offset if they are asking fresh and not saying "show more"
                if (!lowInput.Contains("show more"))
                {
                    currentLogViewOffset = 0;
                }

                int itemsPerPage = 5;
                int totalItems = actionSummaryHistory.Count;

                // shows only 5 to 10 rows of data or activity 
                string summary = $"--- 📝 SYSTEM ACTIVITY LOG (Showing {currentLogViewOffset + 1} to {Math.Min(currentLogViewOffset + itemsPerPage, totalItems)} of {totalItems}) ---\n";

                for (int i = currentLogViewOffset; i < currentLogViewOffset + itemsPerPage && i < totalItems; i++)
                {
                    summary += $"\n[{i + 1}] {actionSummaryHistory[i]}";
                }

                currentLogViewOffset += itemsPerPage;

                // Check if there are more items remaining to show
                if (currentLogViewOffset < totalItems)
                {
                    summary += "\n\n🤙 There's more in the pipeline! Type *'show more'* if you want to more.";
                }
                else
                {
                    summary += "\n\n🏁 That's everything logged for this run, dude!";
                    currentLogViewOffset = 0; // Reset pagination engine loop
                }

                return summary;
            }
            // -------------------------------------------------------------------------------------------------

            //Trigger to add task
            if (lowInput.Contains("add a task") || lowInput.Contains("create a task") || (lowInput.Contains("add task") || lowInput.Contains("new task")))
            {
                CurrentTaskState = TaskState.AwaitingDetails;
                return "Sure! What do you want to do? Format it like: 'Title - Description' so I can register it cleanly.";
            }

            // Making conversation sound more natural
            if (lowInput.Contains("tell me more") || lowInput.Contains("another tip"))
            {
                // Simplified Activity Log Statement
                actionSummaryHistory.Add("Asked for an extra security tip.");
                if (lastTopic == "password") return "Ok Cool, here's more: " + GetRandomTip("password");
                if (lastTopic == "phishing") return "Looks like we're catching the wave! Here's more: " + GetRandomTip("phishing");
                return "What do you want more tips on? Security, Passwords or phishing?";
            }

            if (lowInput.Contains("what is my favourite topic") || lowInput.Contains("what do i like") || lowInput.Contains("what's my favourite topic"))
            {
                if (string.IsNullOrEmpty(FavTopic))
                    return "You haven't told me what you're into yet! Is it passwords or phishing?";

                return $"You told me you're interested in {FavTopic}, dude! It's a crucial part of staying safe.";
            }

            if (lowInput.Contains("your name") || lowInput.Contains("nemo"))
            {
                return "The cool totally tubular dude that made me got my rad name from 'Finding Nemo'. " +
                       "Crush the turtle being the name of his favourite character in that movie!";
            }

            if (lowInput.Contains("who are you") || lowInput.Contains("what do you do"))
            {
                return "I'm C.R.U.S.H your cyber security " +
                       "and I'm here to help keep you safe in the digital space! " +
                       "Stoked to meet you!";
            }

            if (lowInput.Contains("what do you like") || lowInput.Contains("what are you into"))
            {
                return "I'm totally into surfing the waves of the internet" +
                       "and keeping you safe!" + "Thanks for asking :) ";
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

            return "Whoa dude, that wave is a bit messy. Can you rephrase? Try asking about my 'name', 'passwords', or say 'start quiz'.";
        }

        private string GetQuestionString(int index)
        {
            QuizQuestions questions = quizQuestions[index];
            string formattedStr = $"🔹 **QUESTION {index + 1} of {quizQuestions.Count}:**\n{questions.QuestionText}\n";

            if (questions.IsMultipleChoice)
            {
                foreach (string option in questions.Options)
                {
                    formattedStr += $"\n{option}";
                }
            }
            else
            {
                formattedStr += "\n *Type 'True' or 'False'*";
            }

            return formattedStr;
        }

        private string GetRandomTip(string key)
        {
            return conversationData[key][rng.Next(conversationData[key].Count)];
        }
    }
}


//C# WPF Tutorial #9 - MessageBox by Kampa Plays - https://youtu.be/VZ2cp8mBgvs?si=C493VnUGVlt-DdPN
//C# Tutorial Text-Based Adventure Ep5: Slow-Print Text Animation by EnderUnknown, 2020 - https://youtu.be/BnExQ7JaY1c?si=zatHkpHU_lLiW8sP
//WPF Entity Framework Core 5 - SQLite by Learning with Rodo - https://youtu.be/Jwkxxbc7BSw?si=ByFVGQf7Z4vdebMo
//Gemini, 2026 
// Andrew TroelSen and Phil Japikse Pro C# 10 with .NET 6
// Mark Ciampa CompTIA Security+ Guide to Network Security Fundamentals. 8th ed. Boston: Cengage Learning.