using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurity_Bot_2
{
    // Reference: Andrew TroelSen and Phil Japikse Pro C# 10 with .NET 6
    //Gemini,2026

    internal class ChatBotLogic
    {
        //--Memory Recall--
        //taking user's name 
        public string UserName { get; set; } = "Dude/Dudette";
        //tracking if the user is already known
        public bool HasIntroduced { get; set; } = false;

        //favourite topic or question
        public string FavTopic { get; set; } = "";

        //Used to help with handling follow up questions
        private string lastTopic = "";

        //--Random Responses or random advice
        //Used to make the conversation feel more natural
        private Dictionary<string, List<string>> conversationData;

        //Random responses for lore
        private List<string> lingoResponses = new List<string>
        {
            "Oh, I didn't know you were chill like that!",
            "Whoa, you're speaking my language now, dude!",
            "Righteous! You've got the surfer spirit."
        };

        private Random rng = new Random();

        public ChatBotLogic()
        {
            // Initializing the organized data structures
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
                    "Use a VPN on public Wi-Fi",
                    "Always check for the padlock icon and HTTPS on url link or search bar. ",
                    "Make sure to stay away from fishy sites"
                }}
            };
        }

        //Answers based on the input then chooses which vibe to give or flow of convo to go with 
        public string GetResponse(string input)
        {
            string lowInput = input.ToLower();

            //Handling follow up question
            if (lowInput.Contains("tell me more") || lowInput.Contains("another tip"))
            {
                if (lastTopic == "password") return " Ok Cool, here's more: " + GetRandomTip("password");
                if (lastTopic == "phishing") return "Looks like we're catching the wave! Here's more: " + GetRandomTip("phishing");
                return "What do you want more tips on? Security, Passwords or phishing?";
            }

            //Handling favourite topic
            if (lowInput.Contains("what is my favorite topic") || lowInput.Contains("what do i like"))
            {
                if (string.IsNullOrEmpty(FavTopic))
                    return "You haven't told me what you're into yet! Is it passwords or phishing?";

                return $"You told me you're interested in {FavTopic}, dude! It's a crucial part of staying safe.";
            }

            //Lore response - easter egg 
            if (lowInput.Contains("your name") || lowInput.Contains("nemo"))
            {
                return "The cool totally tubular dude that made me got my rad name from Nemo. " +
                       "Crush is the name of his favourite character in that movie!";
            }

            //Keyword recognition - security topics
            if (lowInput.Contains("privacy") || lowInput.Contains("security") || lowInput.Contains("password"))
            {
                lastTopic = "password";
                if (string.IsNullOrEmpty(FavTopic)) FavTopic = "passwords"; //
                return $"Righteous! Here's a security tip: {GetRandomTip("password")}";
            }

            if (lowInput.Contains("phishing") || lowInput.Contains("scam") || lowInput.Contains("email"))
            {
                lastTopic = "phishing";
                if (string.IsNullOrEmpty(FavTopic)) FavTopic = "phishing"; //
                return $"Gnarly threat! {GetRandomTip("phishing")}";
            }

            //Keyword recognition - emotional state
            if (lowInput.Contains("scared") || lowInput.Contains("worried") || lowInput.Contains("hacked"))
            {
                return $"Take a deep breath, {UserName}. The digital riptide can be scary, but I'm your lifeguard. Ready to help when needed. What's wrong?";
            }

            //sentimaental respones for users use of surfer lingo
            //using gnarly or other words
            if (lowInput.Contains("gnarly") || lowInput.Contains("tubular") || lowInput.Contains("radical") || lowInput.Contains("shred"))
            {
                return lingoResponses[rng.Next(lingoResponses.Count)];
            }

            //Allowing user to exit
            if (lowInput == "exit" || lowInput == "peace dude" || lowInput == "peace" || lowInput == "quit")
            {
                return "EXIT_SIGNAL";
            }

            // Error handling
            return "Whoa dude, that wave is a bit messy. Can you rephrase? Try asking about my 'name' or 'passwords'.";
        }

        // Helper method for picking random tips
        private string GetRandomTip(string key)
        {
            return conversationData[key][rng.Next(conversationData[key].Count)];
        }
    }
}
// Reference: Andrew TroelSen and Phil Japikse Pro C# 10 with .NET 6
//Gemini,2026