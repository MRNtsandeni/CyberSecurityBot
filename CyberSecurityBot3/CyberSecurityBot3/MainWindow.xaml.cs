using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;



namespace CyberSecurityBot3
{
    public partial class MainWindow : Window
    {
        // Links page items to main form elements matching your original code variables
        private DatabaseManager db = new DatabaseManager();
        private ChatBotLogic brain = new ChatBotLogic();
        private Audio audio = new Audio();
        private Logo logo = new Logo();

        public MainWindow()
        {
            InitializeComponent();

            // Fires off database initialization list parameters immediately
            LoadTasksFromDatabase();

            // Runs your exact Form_Load setup sequences
            ExecuteFormLoadSequence();
        }

        private async void ExecuteFormLoadSequence()
        {
            // Using voice greeting from audio 
            audio.PlayGreeting();

            //Adding specific colours used in part 1 $ 2
            AppendToChat(logo.GetLogoString(), (Color)ColorConverter.ConvertFromString("#8A2BE2")); // BlueViolet

            //Using and starting loading animation 
            await ShowLoadingAnimation();

            // Greeting prompt for name before starting with the program 
            AppendToChat("\n[C.R.U.S.H]: System is live! What's your name, dude/dudette?", Colors.Cyan);
        }

        //C# Tutorial Text-Based Adventure Ep5: Slow-Print Text Animation by EnderUnknown, 2020 - https://youtu.be/BnExQ7JaY1c?si=zatHkpHU_lLiW8sP
        private async Task ShowLoadingAnimation()
        {

            AppendToChat("[SYSTEM]: Initializing protocols...", Colors.Cyan);

            // 2. Create the container layout for our single, live-updating loading bubble
            Grid containerGrid = new Grid() { HorizontalAlignment = HorizontalAlignment.Stretch };

            Border bubbleBorder = new Border()
            {
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 10, 14, 10),
                MaxWidth = 600,
                Margin = new Thickness(0, 4, 0, 4),
                HorizontalAlignment = HorizontalAlignment.Left,
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#141414")) //Bot colour bubble
            };

            TextBlock loadingTextBlock = new TextBlock()
            {
                Text = "",
                FontSize = 13,
                FontFamily = new FontFamily("Consolas"),
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8A2BE2")) // BlueViolet
            };

            bubbleBorder.Child = loadingTextBlock;
            containerGrid.Children.Add(bubbleBorder);

            // Add this single bubble row to the chat stream before starting the loop 
            ChatListBox.Items.Add(containerGrid);
            ChatListBox.ScrollIntoView(containerGrid);


            string loadingBar = "";
            for (int i = 0; i < 10; i++)
            {
                loadingBar += "█";

                // Actual animation taking place
                loadingTextBlock.Text = loadingBar;

                await Task.Delay(150); //Timing interval 
            }

            //Loading complete 
            AppendToChat(" [COMPLETE]", Colors.LimeGreen);
        }

        private void HandleMessageSending()
        {
            if (string.IsNullOrWhiteSpace(UserInputTextBox.Text)) return;

            string input = UserInputTextBox.Text.Trim();
            AppendToChat("You: " + input, Colors.White, true);
            UserInputTextBox.Clear();

            // Intros
            if (!brain.HasIntroduced)
            {
                if (input.Any(char.IsDigit))
                {
                    AppendToChat("C.R.U.S.H: That's a gnarly name, but no actually what's your actual name, dude?", Colors.Yellow);
                    return;
                }

                brain.UserName = input;
                brain.HasIntroduced = true;
                AppendToChat($"C.R.U.S.H: Gnarly to meet you, {brain.UserName}! Systems are live. What's on your mind?", Colors.Cyan);
                return;
            }

            // Fetching the output statement directly from the chat logic
            string response = brain.GetResponse(input);

            // Saving data after confirmation from user 
            if (response == "SAVE_TASK_SIGNAL_WITH_DATE" || response == "SAVE_TASK_SIGNAL_NO_DATE")
            {
                // Call our database save method using the variables safely stored in the brain's properties
                bool isSuccess = db.AddTask(brain.TempTaskTitle, brain.TempTaskDescription, brain.TempReminderDate);

                if (isSuccess)
                {
                    string dueInfo = brain.TempReminderDate.HasValue
                        ? $"set for {brain.TempReminderDate.Value.ToString("yyyy-MM-dd")}"
                        : "with no reminder date";

                    AppendToChat($"[SYSTEM]: Righteous! Task '{brain.TempTaskTitle}' registered securely {dueInfo}.", Colors.LimeGreen);

                    // Loading tasks saved on database 
                    LoadTasksFromDatabase();
                }
                else
                {
                    AppendToChat("[SYSTEM ERROR]: Failed to commit task row entry into local repository.", Colors.Yellow);
                }
                return;
            }

            // exit sequence 
            if (response == "EXIT_SIGNAL")
            {
                AppendToChat($"[C.R.U.S.H]: Peace out, {brain.UserName}! Stay radical out there.", (Color)ColorConverter.ConvertFromString("#8A2BE2"));

                var exitTimer = new System.Windows.Threading.DispatcherTimer();
                exitTimer.Interval = TimeSpan.FromSeconds(2);
                exitTimer.Tick += (s, args) =>
                {
                    exitTimer.Stop();
                    Application.Current.Shutdown();
                };
                exitTimer.Start();
            }
            else
            {
                // Output typical conversational strings
                AppendToChat("C.R.U.S.H: " + response, Colors.Cyan);
            }
        }


        // Standardized message appending block supporting explicit styling arrays
        private void AppendToChat(string text, Color color, bool isUser = false)
        {
            Grid containerGrid = new Grid() { HorizontalAlignment = HorizontalAlignment.Stretch };

            Border bubbleBorder = new Border()
            {
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 10, 14, 10),
                MaxWidth = 600,
                Margin = new Thickness(0, 4, 0, 4)
            };

            TextBlock messageText = new TextBlock()
            {
                Text = text,
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Consolas"), // Enforces correct monospace string tracking for logos
                Foreground = new SolidColorBrush(color)  // Direct paint mapping matching your explicit arguments
            };

            bubbleBorder.Child = messageText;

            // Direct alignment logic matching user properties vs bot properties
            if (isUser)
            {
                bubbleBorder.HorizontalAlignment = HorizontalAlignment.Right;
                bubbleBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1F1F1F"));
            }
            else
            {
                bubbleBorder.HorizontalAlignment = HorizontalAlignment.Left;
                bubbleBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#141414"));
            }

            containerGrid.Children.Add(bubbleBorder);
            ChatListBox.Items.Add(containerGrid);
            ChatListBox.ScrollIntoView(containerGrid);
        }

        private void LoadTasksFromDatabase()
        {
            TasksListBox.Items.Clear();
            try
            {
                var tasks = db.GetAllTasks();
                foreach (var task in tasks)
                {
                    TasksListBox.Items.Add(task);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Connection Error: " + ex.Message, "System Alert", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Event tiggers 
        private void SendButton_Click(object sender, RoutedEventArgs e) => HandleMessageSending();

        private void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) HandleMessageSending();
        }

        private void CompleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            // Checking if task has been selected by user 
            if (TasksListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an active reminder from the list first ", "System Alert", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                // Geting string value from the row 
                string selectedItem = TasksListBox.SelectedItem.ToString();

                // Parse out the auto-incremented primary ID enclosed in the brackets
                if (selectedItem.StartsWith("["))
                {
                    int closingBracket = selectedItem.IndexOf("]");
                    if (closingBracket > 1)
                    {
                        string idString = selectedItem.Substring(1, closingBracket - 1);

                        if (int.TryParse(idString, out int taskId))
                        {
                            // Executing crud fucntion for update or marking
                            bool isSuccess = db.MarkTaskAsCompleted(taskId);

                            if (isSuccess)
                            {
                                // System output and feedback 
                                AppendToChat($"[SYSTEM]: Task ID {taskId} has been successfully completed and archived.", Colors.LimeGreen);

                                //Refresh the sidebar layout for real time update
                                LoadTasksFromDatabase();
                            }
                            else
                            {
                                MessageBox.Show("Could not find that task record inside the database file.", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while closing this task row: {ex.Message}", "System Exception", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an active task to delete.", "System Alert", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string selectedItem = TasksListBox.SelectedItem.ToString();
            if (selectedItem.StartsWith("["))
            {
                int closingBracket = selectedItem.IndexOf("]");
                if (closingBracket > 1)
                {
                    string idString = selectedItem.Substring(1, closingBracket - 1);
                    if (int.TryParse(idString, out int taskId))
                    {
                        MessageBoxResult result = MessageBox.Show($"Are you sure you want to permanently delete Task ID {taskId} from the local file?",
                                                                  "Confirm Deletion", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                        if (result == MessageBoxResult.Yes)
                        {
                            // Call your local SQLite deletion method
                            bool isSuccess = db.DeleteTask(taskId);

                            if (isSuccess)
                            {
                                brain.ExternalLogAction($"Permanently purged Task ID {taskId} from local storage execution.");
                                AppendToChat($"[SYSTEM]: Task ID {taskId} has been permanently dropped.", Colors.Red);
                                LoadTasksFromDatabase();
                            }
                        }
                    }
                }
            }
        }
    }
}



//C# WPF Tutorial #9 - MessageBox by Kampa Plays - https://youtu.be/VZ2cp8mBgvs?si=C493VnUGVlt-DdPN
//C# Tutorial Text-Based Adventure Ep5: Slow-Print Text Animation by EnderUnknown, 2020 - https://youtu.be/BnExQ7JaY1c?si=zatHkpHU_lLiW8sP
//WPF Entity Framework Core 5 - SQLite by Learning with Rodo - https://youtu.be/Jwkxxbc7BSw?si=ByFVGQf7Z4vdebMo
//Gemini, 2026 
// Andrew TroelSen and Phil Japikse Pro C# 10 with .NET 6