using CyberSecurity_Bot_2;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CyberSecurityBot3
{
    public partial class MainWindow : Window
    {
        private DatabaseManager db = new DatabaseManager();
        private ChatBotLogic brain = new ChatBotLogic();

        // Instantiaing your newly updated helper modules
        private Logo botLogo = new Logo();
        private Audio botAudio = new Audio();

        public MainWindow()
        {
            InitializeComponent();
            LoadTasksFromDatabase();
            InitializeBotWelcome();
        }

        private void InitializeBotWelcome()
        {
            // 1. Fetch and render your custom ASCII art inside a Left bubble
            string logoArt = botLogo.GetLogoString();
            AppendBubbleMessage(logoArt, false);

            // 2. Welcome text greeting
            AppendBubbleMessage("C.R.U.S.H: Hello! Welcome back to the Cybersecurity Assistant.", false);

            // 3. Play the greeting stream seamlessly via resource tracking
            botAudio.PlayGreeting();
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
                MessageBox.Show("Database Connection Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void HandleMessageSending()
        {
            string input = UserInputTextBox.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            // 1. Render User input bubble on the RIGHT
            AppendBubbleMessage($"You: {input}", true);
            UserInputTextBox.Clear();

            // 2. Fetch processed response string from the bot brain
            string response = brain.GetResponse(input);

            // 3. Intercept the exit signal securely to shut down the application windows runtime
            if (response == "EXIT_SIGNAL")
            {
                AppendBubbleMessage("C.R.U.S.H: Catch ya on the flip side, dude! Dropping connection...", false);

                // Give the user a brief moment to read the exit bubble before shutting down the process
                var timer = new System.Windows.Threading.DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(1.5);
                timer.Tick += (s, e) => {
                    timer.Stop();
                    Application.Current.Shutdown();
                };
                timer.Start();
                return;
            }

            // 4. Render standard response bubble on the LEFT
            AppendBubbleMessage($"C.R.U.S.H: {response}", false);

            // Dynamic Task Sync Interceptor
            if (input.ToLower().Contains("task") || input.ToLower().Contains("reminder"))
            {
                LoadTasksFromDatabase();
            }
        }

        private void AppendBubbleMessage(string text, bool isUser)
        {
            Grid containerGrid = new Grid() { HorizontalAlignment = HorizontalAlignment.Stretch };

            Border bubbleBorder = new Border()
            {
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 10, 14, 10),
                MaxWidth = 550,
                Margin = new Thickness(0, 2, 0, 2)
            };

            TextBlock messageText = new TextBlock()
            {
                Text = text,
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Consolas") // Retains your technical layout style
            };

            bubbleBorder.Child = messageText;

            if (isUser)
            {
                bubbleBorder.HorizontalAlignment = HorizontalAlignment.Right;
                bubbleBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1F1F1F"));
                messageText.Foreground = Brushes.Cyan;
            }
            else
            {
                bubbleBorder.HorizontalAlignment = HorizontalAlignment.Left;
                bubbleBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#141414"));
                messageText.Foreground = Brushes.LimeGreen;
            }

            containerGrid.Children.Add(bubbleBorder);
            ChatListBox.Items.Add(containerGrid);
            ChatListBox.ScrollIntoView(containerGrid);
        }

        private void SendButton_Click(object sender, RoutedEventArgs e) => HandleMessageSending();

        private void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) HandleMessageSending();
        }

        private void CompleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListBox.SelectedItem != null)
            {
                string selectedItem = TasksListBox.SelectedItem.ToString();
                if (selectedItem.StartsWith("["))
                {
                    int closingBracket = selectedItem.IndexOf("]");
                    string idStr = selectedItem.Substring(1, closingBracket - 1);
                    if (int.TryParse(idStr, out int taskId))
                    {
                        db.MarkTaskAsCompleted(taskId);
                        LoadTasksFromDatabase();
                    }
                }
            }
        }
    }
}