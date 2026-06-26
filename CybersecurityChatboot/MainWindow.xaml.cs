using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CybersecurityChatboot
{
    public partial class MainWindow : Window
    {
        // ── database helper ──
        private DatabaseHelper _db = new DatabaseHelper();

        // ── activity log ──
        public static List<string> ActivityLog = new List<string>();

        // ── chatbot responses ──
        private Dictionary<string, string> _responses = new Dictionary<string, string>
        {
            { "password",  "Use a strong password with letters, numbers and symbols!" },
            { "phishing",  "Never click suspicious links. Report phishing emails immediately!" },
            { "virus",     "Keep your antivirus software up to date at all times." },
            { "firewall",  "A firewall blocks unauthorised access to your network." },
            { "2fa",       "Two-factor authentication adds an extra layer of security!" },
            { "backup",    "Always back up your data regularly to avoid losing it." },
            { "malware",   "Malware is harmful software. Never download files from unknown sources." },
            { "vpn",       "A VPN encrypts your internet connection for safer browsing." },
            { "privacy",   "Review your privacy settings regularly on all accounts." },
            { "update",    "Keep your software updated to patch security vulnerabilities." },
        };

        // ── quiz state variables ──
        private List<QuizQuestion> _questions;
        private int _currentQuestion = 0;
        private int _quizScore = 0;
        private bool _quizActive = false;

        // ── constructor ──
        public MainWindow()
        {
            InitializeComponent();
            LoadTasks();
            WelcomeMessage();
        }

        // ═══════════════════════════════════════════
        //              CHATBOT METHODS
        // ═══════════════════════════════════════════

        private void WelcomeMessage()
        {
            LstChat.Items.Add("🤖 Bot: Hello! I'm your Cybersecurity Awareness Chatbot.");
            LstChat.Items.Add("🤖 Bot: Ask me about passwords, phishing, viruses, and more!");
            LstChat.Items.Add("🤖 Bot: Type 'show log' to see my activity log.");
        }

        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void TxtUserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                SendMessage();
        }

        private void SendMessage()
        {
            string userInput = TxtUserInput.Text.Trim();
            if (string.IsNullOrEmpty(userInput)) return;

            LstChat.Items.Add($"👤 You: {userInput}");

            string lower = userInput.ToLower();
            string response = GetResponse(lower);

            LstChat.Items.Add($"🤖 Bot: {response}");
            ActivityLog.Add($"[{DateTime.Now:HH:mm}] Chat: User asked about '{userInput}'");
            LstChat.ScrollIntoView(LstChat.Items[LstChat.Items.Count - 1]);
            TxtUserInput.Clear();
        }

        private string GetResponse(string input)
        {
            // ── ACTIVITY LOG commands ──
            if (input.Contains("show log") ||
                input.Contains("activity log") ||
                input.Contains("what have you done") ||
                input.Contains("history") ||
                input.Contains("what did you do"))
            {
                ActivityLog.Add($"[{DateTime.Now:HH:mm}] NLP: User requested activity log");
                return ShowActivityLog();
            }

            // ── TASK commands ──
            // Recognises many ways to ask about tasks
            if (input.Contains("task") ||
                input.Contains("reminder") ||
                input.Contains("remind me") ||
                input.Contains("add task") ||
                input.Contains("new task") ||
                input.Contains("to do") ||
                input.Contains("todo") ||
                input.Contains("set a task") ||
                input.Contains("create task") ||
                input.Contains("manage task"))
            {
                ActivityLog.Add($"[{DateTime.Now:HH:mm}] NLP: Recognised task-related request");
                return "Go to the 📋 Task Assistant tab to manage your cybersecurity tasks!";
            }

            // ── QUIZ commands ──
            // Recognises many ways to ask about the quiz
            if (input.Contains("quiz") ||
                input.Contains("game") ||
                input.Contains("play") ||
                input.Contains("test me") ||
                input.Contains("test my") ||
                input.Contains("question") ||
                input.Contains("challenge") ||
                input.Contains("knowledge"))
            {
                ActivityLog.Add($"[{DateTime.Now:HH:mm}] NLP: Recognised quiz-related request");
                return "Go to the 🎮 Quiz Game tab to test your cybersecurity knowledge!";
            }

            // ── GREETING commands ──
            if (input.Contains("hello") ||
                input.Contains("hi") ||
                input.Contains("hey") ||
                input.Contains("good morning") ||
                input.Contains("good evening") ||
                input.Contains("howzit"))
            {
                return "Hello! 👋 How can I help you stay safe online today?";
            }

            // ── HELP commands ──
            if (input.Contains("help") ||
                input.Contains("what can you") ||
                input.Contains("commands") ||
                input.Contains("options") ||
                input.Contains("features"))
            {
                return "I can help you with: 🔐 Cybersecurity tips | " +
                       "📋 Task Assistant | 🎮 Quiz Game | 📜 Activity Log. " +
                       "Just ask me about passwords, phishing, viruses, and more!";
            }

            // ── THANK YOU ──
            if (input.Contains("thank") ||
                input.Contains("thanks") ||
                input.Contains("appreciate"))
            {
                return "You're welcome! Stay safe online! 😊";
            }

            // ── CYBERSECURITY KEYWORD matching ──
            // Check each keyword in our dictionary
            foreach (var keyword in _responses)
            {
                if (input.Contains(keyword.Key))
                {
                    ActivityLog.Add($"[{DateTime.Now:HH:mm}] NLP: Recognised keyword '{keyword.Key}'");
                    return keyword.Value;
                }
            }

            // ── EXTRA TOPIC keywords ──
            if (input.Contains("safe") ||
                input.Contains("protect") ||
                input.Contains("secure") ||
                input.Contains("security"))
            {
                ActivityLog.Add($"[{DateTime.Now:HH:mm}] NLP: Recognised security-related request");
                return "Here are key ways to stay safe: Use strong passwords, " +
                       "enable 2FA, avoid phishing emails, keep software updated, " +
                       "and use a VPN on public Wi-Fi!";
            }

            if (input.Contains("hack") ||
                input.Contains("hacker") ||
                input.Contains("breach") ||
                input.Contains("attack"))
            {
                ActivityLog.Add($"[{DateTime.Now:HH:mm}] NLP: Recognised hacking-related request");
                return "If you think you've been hacked: change your passwords immediately, " +
                       "enable 2FA, check for suspicious activity, and notify your bank if needed!";
            }

            if (input.Contains("scam") ||
                input.Contains("fraud") ||
                input.Contains("fake") ||
                input.Contains("suspicious"))
            {
                ActivityLog.Add($"[{DateTime.Now:HH:mm}] NLP: Recognised scam-related request");
                return "If something seems suspicious — trust your instincts! " +
                       "Don't click unknown links, don't share personal info, " +
                       "and report scams to your local authorities.";
            }

            // ── DEFAULT response if nothing matched ──
            ActivityLog.Add($"[{DateTime.Now:HH:mm}] NLP: Could not recognise input '{input}'");
            return "I'm not sure about that. Try asking about passwords, " +
                   "phishing, 2FA, VPNs, or type 'help' to see what I can do!";
        }
        private string ShowActivityLog()
        {
            if (ActivityLog.Count == 0)
                return "No activity recorded yet.";

            int start = Math.Max(0, ActivityLog.Count - 10);
            var recent = ActivityLog.GetRange(start, ActivityLog.Count - start);
            return "📋 Recent Activity:\n" + string.Join("\n", recent);
        }

        // ═══════════════════════════════════════════
        //           TASK ASSISTANT METHODS
        // ═══════════════════════════════════════════

        private void LoadTasks()
        {
            var tasks = _db.GetAllTasks();
            LstTasks.ItemsSource = null;
            LstTasks.ItemsSource = tasks;
        }

        private void BtnAddTask_Click(object sender, RoutedEventArgs e)
        {
            string title = TxtTaskTitle.Text.Trim();
            string desc = TxtTaskDesc.Text.Trim();

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please enter a task title.", "Missing Title",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime? reminder = DpReminder.SelectedDate;
            _db.AddTask(title, desc, reminder);

            string logEntry = $"[{DateTime.Now:HH:mm}] Task added: '{title}'";
            if (reminder.HasValue)
                logEntry += $" with reminder on {reminder.Value:yyyy-MM-dd}";
            ActivityLog.Add(logEntry);

            TxtTaskTitle.Clear();
            TxtTaskDesc.Clear();
            DpReminder.SelectedDate = null;
            LoadTasks();

            MessageBox.Show("Task added successfully! 🎉", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (LstTasks.SelectedItem is TaskItem selected)
            {
                _db.CompleteTask(selected.Id);
                ActivityLog.Add($"[{DateTime.Now:HH:mm}] Task completed: '{selected.Title}'");
                LoadTasks();
                MessageBox.Show("Task marked as complete! ✅", "Done",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Please select a task first.", "No Selection",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (LstTasks.SelectedItem is TaskItem selected)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete '{selected.Title}'?",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _db.DeleteTask(selected.Id);
                    ActivityLog.Add($"[{DateTime.Now:HH:mm}] Task deleted: '{selected.Title}'");
                    LoadTasks();
                }
            }
            else
            {
                MessageBox.Show("Please select a task first.", "No Selection",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTasks();
        }

        // ═══════════════════════════════════════════
        //              QUIZ GAME METHODS
        // ═══════════════════════════════════════════

        private List<QuizQuestion> LoadQuestions()
        {
            return new List<QuizQuestion>
            {
                new QuizQuestion {
                    Question     = "What should you do if you receive an email asking for your password?",
                    Options      = new[] { "A) Reply with your password", "B) Delete the email",
                                          "C) Report it as phishing", "D) Ignore it" },
                    CorrectIndex = 2,
                    Explanation  = "Always report phishing emails — it helps protect everyone!"
                },
                new QuizQuestion {
                    Question     = "True or False: Using the same password for all accounts is safe.",
                    Options      = new[] { "A) True", "B) False",
                                          "C) Only for work accounts", "D) Only if it's strong" },
                    CorrectIndex = 1,
                    Explanation  = "False! If one account is hacked, all your accounts are at risk."
                },
                new QuizQuestion {
                    Question     = "What does 2FA (Two-Factor Authentication) do?",
                    Options      = new[] { "A) Doubles your password length",
                                          "B) Adds a second step to verify your identity",
                                          "C) Encrypts your emails",
                                          "D) Blocks all hackers automatically" },
                    CorrectIndex = 1,
                    Explanation  = "2FA adds an extra verification step, making accounts much harder to hack."
                },
                new QuizQuestion {
                    Question     = "Which of these is the strongest password?",
                    Options      = new[] { "A) password123", "B) John1990",
                                          "C) qwerty", "D) T#9kL!mZ2@pQ" },
                    CorrectIndex = 3,
                    Explanation  = "A strong password uses uppercase, lowercase, numbers and symbols."
                },
                new QuizQuestion {
                    Question     = "What is phishing?",
                    Options      = new[] { "A) A type of malware that deletes files",
                                          "B) A trick to steal your personal information",
                                          "C) A way to speed up your internet",
                                          "D) A firewall technique" },
                    CorrectIndex = 1,
                    Explanation  = "Phishing tricks you into giving away passwords or personal data."
                },
                new QuizQuestion {
                    Question     = "True or False: Public Wi-Fi is always safe for banking.",
                    Options      = new[] { "A) True", "B) False",
                                          "C) Only in coffee shops", "D) Only with a password" },
                    CorrectIndex = 1,
                    Explanation  = "False! Public Wi-Fi can be monitored by hackers. Use a VPN!"
                },
                new QuizQuestion {
                    Question     = "What does a VPN do?",
                    Options      = new[] { "A) Speeds up your internet",
                                          "B) Encrypts your internet traffic for privacy",
                                          "C) Removes viruses from your device",
                                          "D) Blocks all advertisements" },
                    CorrectIndex = 1,
                    Explanation  = "A VPN encrypts your connection, keeping your data private online."
                },
                new QuizQuestion {
                    Question     = "What should you do before clicking a link in an email?",
                    Options      = new[] { "A) Click it immediately",
                                          "B) Hover over it to check the real URL",
                                          "C) Forward it to friends",
                                          "D) Reply to the sender first" },
                    CorrectIndex = 1,
                    Explanation  = "Always hover over links to verify where they actually lead!"
                },
                new QuizQuestion {
                    Question     = "True or False: Antivirus makes your device 100% safe.",
                    Options      = new[] { "A) True", "B) False",
                                          "C) Only on Windows", "D) Only if updated daily" },
                    CorrectIndex = 1,
                    Explanation  = "False! Antivirus helps but no tool gives 100% protection. Stay alert!"
                },
                new QuizQuestion {
                    Question     = "What is social engineering in cybersecurity?",
                    Options      = new[] { "A) Building secure software systems",
                                          "B) Manipulating people into revealing confidential info",
                                          "C) A type of firewall",
                                          "D) Encrypting social media data" },
                    CorrectIndex = 1,
                    Explanation  = "Social engineering exploits human trust rather than technical weaknesses."
                },
                new QuizQuestion {
                    Question     = "How often should you update your passwords?",
                    Options      = new[] { "A) Never, if they are strong",
                                          "B) Every 5 years",
                                          "C) Regularly, especially after a data breach",
                                          "D) Only when you forget them" },
                    CorrectIndex = 2,
                    Explanation  = "Update passwords regularly and immediately after any suspected breach."
                },
                new QuizQuestion {
                    Question     = "What is ransomware?",
                    Options      = new[] { "A) Software that speeds up your PC",
                                          "B) Malware that locks your files and demands payment",
                                          "C) A type of antivirus",
                                          "D) A secure email service" },
                    CorrectIndex = 1,
                    Explanation  = "Ransomware encrypts your files and criminals demand money to unlock them."
                }
            };
        }

        private void BtnStartQuiz_Click(object sender, RoutedEventArgs e)
        {
            _questions = LoadQuestions();
            _currentQuestion = 0;
            _quizScore = 0;
            _quizActive = true;

            ActivityLog.Add($"[{DateTime.Now:HH:mm}] Quiz started");
            BtnStartQuiz.Content = "⏭ Next Question";
            BtnStartQuiz.Click -= BtnStartQuiz_Click;
            BtnStartQuiz.Click += BtnNextQuestion_Click;

            ShowQuestion();
        }

        private void ShowQuestion()
        {
            if (_currentQuestion >= _questions.Count)
            {
                EndQuiz();
                return;
            }

            var q = _questions[_currentQuestion];

            TxtQuizProgress.Text = $"Question {_currentQuestion + 1} of {_questions.Count}";
            TxtQuizScore.Text = $"Score: {_quizScore}";
            TxtQuestion.Text = q.Question;

            BtnA.Content = q.Options[0];
            BtnB.Content = q.Options[1];
            BtnC.Content = q.Options.Length > 2 ? q.Options[2] : "";
            BtnD.Content = q.Options.Length > 3 ? q.Options[3] : "";

            BtnC.Visibility = q.Options.Length > 2 ? Visibility.Visible : Visibility.Collapsed;
            BtnD.Visibility = q.Options.Length > 3 ? Visibility.Visible : Visibility.Collapsed;

            ResetButtonColours();
            TxtFeedback.Text = "";
        }

        private void BtnAnswer_Click(object sender, RoutedEventArgs e)
        {
            if (!_quizActive) return;

            var btn = (Button)sender;
            int selectedIndex = Convert.ToInt32(btn.Tag);
            var q = _questions[_currentQuestion];

            if (selectedIndex == q.CorrectIndex)
            {
                _quizScore++;
                btn.Background = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                TxtFeedback.Text = "✅ Correct! " + q.Explanation;
                TxtFeedback.Foreground = new SolidColorBrush(Color.FromRgb(76, 175, 80));
            }
            else
            {
                btn.Background = new SolidColorBrush(Color.FromRgb(244, 67, 54));
                HighlightCorrectAnswer(q.CorrectIndex);
                TxtFeedback.Text = "❌ Wrong! " + q.Explanation;
                TxtFeedback.Foreground = new SolidColorBrush(Color.FromRgb(244, 67, 54));
            }

            _currentQuestion++;
            SetAnswerButtonsEnabled(false);
        }

        private void BtnNextQuestion_Click(object sender, RoutedEventArgs e)
        {
            SetAnswerButtonsEnabled(true);
            ShowQuestion();
        }

        private void EndQuiz()
        {
            _quizActive = false;

            string feedback;
            if (_quizScore >= 10) feedback = "🏆 Amazing! You're a cybersecurity pro!";
            else if (_quizScore >= 7) feedback = "👍 Great job! Keep learning to stay safe!";
            else if (_quizScore >= 4) feedback = "📚 Not bad! Review the topics you missed.";
            else feedback = "💡 Keep learning to stay safe online!";

            TxtQuestion.Text = $"Quiz Complete! You scored {_quizScore} out of {_questions.Count}!";
            TxtFeedback.Text = feedback;
            TxtQuizProgress.Text = "Finished!";
            TxtQuizScore.Text = $"Final Score: {_quizScore}/{_questions.Count}";

            BtnA.Visibility = Visibility.Collapsed;
            BtnB.Visibility = Visibility.Collapsed;
            BtnC.Visibility = Visibility.Collapsed;
            BtnD.Visibility = Visibility.Collapsed;

            BtnStartQuiz.Content = "🔄 Play Again";
            BtnStartQuiz.Click -= BtnNextQuestion_Click;
            BtnStartQuiz.Click += BtnStartQuiz_Click;

            ActivityLog.Add($"[{DateTime.Now:HH:mm}] Quiz completed — Score: {_quizScore}/{_questions.Count}");
        }

        private void HighlightCorrectAnswer(int correctIndex)
        {
            var buttons = new[] { BtnA, BtnB, BtnC, BtnD };
            buttons[correctIndex].Background =
                new SolidColorBrush(Color.FromRgb(76, 175, 80));
        }

        private void ResetButtonColours()
        {
            var buttons = new[] { BtnA, BtnB, BtnC, BtnD };
            foreach (var btn in buttons)
                btn.Background = new SolidColorBrush(Color.FromRgb(45, 45, 63));

            BtnA.Visibility = Visibility.Visible;
            BtnB.Visibility = Visibility.Visible;
        }

        private void SetAnswerButtonsEnabled(bool enabled)
        {
            BtnA.IsEnabled = enabled;
            BtnB.IsEnabled = enabled;
            BtnC.IsEnabled = enabled;
            BtnD.IsEnabled = enabled;
        }
        // ═══════════════════════════════════════════
        //            ACTIVITY LOG METHODS
        // ═══════════════════════════════════════════

        // Loads the last 10 activity log entries into the ListBox
        private void LoadActivityLog()
        {
            LstActivityLog.Items.Clear(); // clear current display

            if (ActivityLog.Count == 0)
            {
                LstActivityLog.Items.Add("No activity recorded yet.");
                return;
            }

            // Show only the last 10 actions
            int start = Math.Max(0, ActivityLog.Count - 10);

            for (int i = start; i < ActivityLog.Count; i++)
            {
                LstActivityLog.Items.Add(ActivityLog[i]);
            }

            // Show how many total entries exist
            LstActivityLog.Items.Add($"── Showing last 10 of {ActivityLog.Count} total actions ──");
        }

        // Runs when Refresh Log button is clicked
        private void BtnRefreshLog_Click(object sender, RoutedEventArgs e)
        {
            LoadActivityLog();
            ActivityLog.Add($"[{DateTime.Now:HH:mm}] User viewed the activity log");
        }

        // Runs when Clear Log button is clicked
        private void BtnClearLog_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to clear the activity log?",
                "Confirm Clear",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                ActivityLog.Clear();
                LstActivityLog.Items.Clear();
                LstActivityLog.Items.Add("Log cleared.");
            }
        }
    }
}