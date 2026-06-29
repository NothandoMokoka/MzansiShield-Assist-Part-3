using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace MzansiShield
{
    public partial class ChatWindow : Window
    {
        string userName;
        string favouriteTopic = "";
        string lastTopic = "";
        Random random = new Random();
        DatabaseHelper db = new DatabaseHelper();

        string pendingTitle = "";
        string pendingDescription = "";

        public ChatWindow(string name)
        {
            InitializeComponent();
            userName = name;
            HeaderText.Text = $"Welcome, {name}!";

            AddBotMessage($"Hey {name}! I'm MzansiShield, your cybersecurity assistant.");
            AddBotMessage("Ask me about phishing, scams, passwords, privacy, links, or email.");

            LoadTasks(); // 🔥 LOAD TASKS ON START
        }

        // ================= TASK SYSTEM =================

        void LoadTasks()
        {
            TaskListBox.Items.Clear();

            var tasks = db.GetTasks();

            foreach (var task in tasks)
            {
                TaskListBox.Items.Add(task);
            }
        }

        void DeleteTaskById(string input)
        {
            try
            {
                string idText = input.Replace("delete task", "").Trim();
                int id = int.Parse(idText);

                db.DeleteTask(id);

                AddBotMessage($"Task {id} deleted successfully!");

                LoadTasks();
            }
            catch
            {
                AddBotMessage("Use: delete task 1 (valid number)");
            }
        }

        // ================= INPUT HANDLING =================

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessInput();
        }

        private void UserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ProcessInput();
        }

        void ProcessInput()
        {
            string input = UserInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            AddUserMessage(input);
            UserInput.Clear();

            Respond(input.ToLower());
        }

        // ================= MAIN CHAT LOGIC =================

        void Respond(string input)
        {
            string sentiment = DetectSentiment(input);

            // 🔴 DELETE TASK COMMAND (PUT AT TOP)
            if (input.StartsWith("delete task"))
            {
                DeleteTaskById(input);
                return;
            }

            // ADD TASK FLOW
            if (input.Contains("add task") || input.Contains("remind me") || input.Contains("task"))
            {
                pendingTitle = input.Replace("add task", "").Replace("remind me to", "").Trim();

                AddBotMessage("Got it. Now enter a description for the task:");
                return;
            }

            if (!string.IsNullOrEmpty(pendingTitle) && string.IsNullOrEmpty(pendingDescription))
            {
                pendingDescription = input;

                db.AddTask(pendingTitle, pendingDescription, null);

                AddBotMessage("Task saved successfully!");

                pendingTitle = "";
                pendingDescription = "";

                LoadTasks(); // 🔥 refresh UI

                return;
            }

            if (input == "exit" || input == "quit" || input == "bye")
            {
                AddBotMessage($"Goodbye {userName}, stay safe online!");
                return;
            }

            if ((input.Contains("more") || input.Contains("explain") || input.Contains("another")) && lastTopic != "")
            {
                string tip = GetRandomResponse(lastTopic);
                AddBotMessage($"Sure! Here's another tip on {lastTopic}: {tip}");
                return;
            }

            // TOPIC MATCHING
            foreach (string topic in topicResponses.Keys)
            {
                if (input.Contains(topic))
                {
                    lastTopic = topic;

                    if (sentiment == "worried")
                        AddBotMessage($"I understand you're concerned, {userName}. Here's what you should know:");
                    else if (sentiment == "frustrated")
                        AddBotMessage($"I hear you, {userName}. Let me simplify this:");
                    else if (sentiment == "curious")
                        AddBotMessage($"Great question, {userName}! Here's more info:");

                    AddBotMessage(GetRandomResponse(topic));
                    return;
                }
            }

            // GREETINGS
            if (input.Contains("hello") || input.Contains("hi") || input.Contains("hey"))
            {
                AddBotMessage($"Hey {userName}! How can I help you stay safe today?");
                return;
            }

            AddBotMessage($"I'm not sure I understand that, {userName}. Try phishing, scams, passwords, privacy, links, or email.", true);
        }

        // ================= HELPERS =================

        string GetRandomResponse(string topic)
        {
            if (topicResponses.ContainsKey(topic))
            {
                List<string> responses = topicResponses[topic];
                return responses[random.Next(responses.Count)];
            }
            return "No info available.";
        }

        string DetectSentiment(string input)
        {
            return "neutral";
        }

        void AddUserMessage(string message)
        {
            ChatDisplay.Inlines.Add(new Run($"\nYou: {message}\n") { Foreground = Brushes.White });
            ScrollToBottom();
        }

        void AddBotMessage(string message, bool isWarning = false)
        {
            Color color = isWarning ? Color.FromRgb(255, 80, 80) : Color.FromRgb(0, 255, 65);
            ChatDisplay.Inlines.Add(new Run($"MzansiShield: {message}\n") { Foreground = new SolidColorBrush(color) });
            ScrollToBottom();
        }

        void ScrollToBottom()
        {
            ChatScroll.ScrollToBottom();
        }

        // ================= DATA =================

        Dictionary<string, List<string>> topicResponses = new Dictionary<string, List<string>>()
        {
            { "phishing", new List<string>{ "Never click suspicious links.", "Check email sender carefully." }},
            { "scam", new List<string>{ "If it’s too good to be true, it’s a scam." }},
            { "password", new List<string>{ "Use strong unique passwords." }},
            { "privacy", new List<string>{ "Protect your personal info online." }},
            { "link", new List<string>{ "Always verify links before clicking." }},
            { "email", new List<string>{ "Be careful with email requests." }}
        };
    }
}