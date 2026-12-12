
using CybersecurityAwarenessChatbot;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Media;
using System.Windows.Forms;

namespace CybersecurityAwarenessChatbot
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            DisplayBootMessage();
            PlayBotRecording();
            RefreshTaskGrid();
            InitializeQuiz();
        }

        private void DisplayBootMessage()
        {
            string asciiArt = @"
  ___  __   __  ___  ___  ___ 
 / __)(  )_(  )(  _)(  _)(  _ \
( (__  \    /  ) _) ) _) )   /
 \___)  (__)   (___)(___)(_)\_)

            ___   __   ____
          (  _ \ /  \ (_  _)
           ) _ ((  O )  )(  
          (____/ \__/  (__)
            ";

            rtbChatLog.AppendText(asciiArt + Environment.NewLine);
            rtbChatLog.AppendText("---------------------------------------------------------------------------------------" + Environment.NewLine);
            rtbChatLog.AppendText("Chatbot: Welcome my friend to this very secure and friendly chatbot! I would like to inform you " +
                "of this cool informative mini game intergrated within the system all you have to say is 'start the quiz' and we can begin to play." +
                "Otherwise how can I help you?" + Environment.NewLine);
        }

        public void PlayBotRecording()
        {
            try { SoundPlayer recording = new SoundPlayer("CybersecurityWelcomeChatbot.wav"); recording.Play(); }
            catch (Exception ex) { rtbChatLog.AppendText("Oh no the audio could not play. " + ex.Message + Environment.NewLine); }
        }

        DatabaseHelper dbHelper = new DatabaseHelper();
        private bool waitingForReminder = false;
        private string pendingTaskTitle = "";
        private void btnSend_Click(object sender, EventArgs e)
        {
            string userText = txtUserInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(userText)) return;

            rtbChatLog.AppendText("You: " + userText + Environment.NewLine);

            if (currentQuestionIndex >= 0)
            {
                ProcessQuizAnswer(userText);
            }
            else if (waitingForReminder)
            {
                if (userText.ToLower().Contains("yes"))
                {
                    DateTime reminderDate = CalculateReminderDate(userText);
                    dbHelper.UpdateReminder(pendingTaskTitle, reminderDate);
                    rtbChatLog.AppendText("Chatbot: Got it! Set for " + reminderDate.ToShortDateString() + "." + Environment.NewLine);
                    RefreshTaskGrid();
                }
                else
                {
                    rtbChatLog.AppendText("Chatbot: No problem, I won't set a reminder." + Environment.NewLine);
                }
                waitingForReminder = false;
            }
            else if (userText.ToLower().Contains("start the quiz"))
            {
                currentQuestionIndex = 0;
                score = 0;
                rtbChatLog.AppendText("Chatbot: My favourite part! The quiz has began!" + Environment.NewLine);
                ResponseSystem.LogAction("Played Cybersecurity Mini-Game.");

                DisplayQuestion();
            }
            else if (userText.ToLower().Contains("add task"))
            {
                pendingTaskTitle = userText.Replace("add task", "").Trim();
                dbHelper.AddTask(pendingTaskTitle, "Cybersecurity task", null);
                RefreshTaskGrid();
                rtbChatLog.AppendText("Chatbot: Task added! Would you like a reminder?" + Environment.NewLine);
                waitingForReminder = true;
            }
            else
            {
                string botAnswer = ResponseSystem.GetBotResponse(userText);
                rtbChatLog.AppendText("Chatbot: " + botAnswer + Environment.NewLine);
            }

            txtUserInput.Clear();
        }



        private void RefreshTaskGrid()
        {
            try
            {
                string connectionString = "Server=localhost;Database=CyberSecurityChatbotDB;Uid=root;Pwd=Khumagadi@10;";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM UserTasks";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvTasks.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tasks: " + ex.Message);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                //This gets the id of the selected row in the grid
                int id = Convert.ToInt32(dgvTasks.SelectedRows[0].Cells["Id"].Value);

                dbHelper.DeleteTask(id);

                //This refreshes the grid so the user sees the update
                RefreshTaskGrid();
                rtbChatLog.AppendText("Chatbot: I've deleted that task for you." + Environment.NewLine);
            }
        }

        private void btnMark_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvTasks.SelectedRows[0].Cells["Id"].Value);

                dbHelper.MarkTaskCompleted(id);

                RefreshTaskGrid();
                rtbChatLog.AppendText("Chatbot: Great job! I've marked that task as completed." + Environment.NewLine);
            }
        }
        private DateTime CalculateReminderDate(string userInput)
        {
            int days = 1;

            foreach (string word in userInput.Split(' '))
            {
                if (int.TryParse(word, out int result))
                {
                    days = result;
                    break;
                }
            }

            return DateTime.Now.AddDays(days);
        }

    
    private List<QuizQuestions> quizQuestions = new List<QuizQuestions>();
        private int currentQuestionIndex = -1; // -1 means that the quiz is not active
        private int score = 0;

        private void InitializeQuiz() //This method includes all the questions for the mini game
        {
            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 1: What should you do if you receive an email asking for your password?",
                Options = new string[] { "A) Report as phishing", "B) Delete", "C) Reply", "D) Ignore" },
                CorrectAnswer = "A",
                Explanation = "Reporting phishing emails always helps to prevent scams."
            });
            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 2: True or False: Making use of the same password for all your accounts is a safe practice.",
                Options = new string[] { "True", "False" },
                CorrectAnswer = "B",
                Explanation = "Using the same password is not safe practices because creates if one site is compromised it will put all your accounts are at risk."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 3: What is the primary goal of a 'Social Engineering' attack?",
                Options = new string[] { "A) To damage hardware", "B) To update software", "C) To slow down your internet", "D) To trick people into giving up sensitive info" },
                CorrectAnswer = "D",
                Explanation = "Social engineering exploits human psychology instead of technical issues to have unauthorized access."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 4: True or False: Multi-Factor Authentication (MFA) adds an extra layer of security beyond just a password.",
                Options = new string[] { "True", "False" },
                CorrectAnswer = "A",
                Explanation = "Yes so MFA requires two or more verification methods which makes it much harder for attackers to gain access."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 5: Which of these is a sign that a website is secure for entering payment details?",
                Options = new string[] { "A) The site has a padlock icon in the browser", "B) The URL starts with http://", "C) It has a lot of pop-up ads", "D) The design looks professional" },
                CorrectAnswer = "A",
                Explanation = "The padlock icon indicates that the connection is encrypted (HTTPS) which protects your data."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 6: True or False: Public Wi-Fi networks are generally safe for accessing your bank account.",
                Options = new string[] { "True", "False" },
                CorrectAnswer = "B",
                Explanation = "Public Wi-Fi networks are normally unsecured therefore hackers can easily intercept data transmitted over them."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 7: What should you do if you receive a suspicious email attachment from an unknown sender?",
                Options = new string[] { "A) Open it to see what it is", "B) Forward it to your friends", "C) Delete it immediately without opening", "D) Save it to your desktop" },
                CorrectAnswer = "C",
                Explanation = "Opening unknown attachments is the most common way for malware or ransomware to infect your computer."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 8: True or False: A strong password should be at least 12 characters long and include a mix of letters, numbers and symbols/special cases.",
                Options = new string[] { "True", "False" },
                CorrectAnswer = "A",
                Explanation = "Password length and complexity increases the time it takes for attackers to crack the passwords significantly by using automated tools."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 9: Which of the following describes 'Ransomware'?",
                Options = new string[] { "A) Software that cleans your PC", "B) A browser extension", "C) A type of game","D) Malicious software that encrypts files and demands payment" },
                CorrectAnswer = "D",
                Explanation = "Ransomware locks your data until a ransom is paid. Although paying it does not guarantee you'll get your files back."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 10: True or False: It is safe to click links sent by unknown numbers via SMS.",
                Options = new string[] { "True", "False" },
                CorrectAnswer = "B",
                Explanation = "This is called Smishing (SMS Phishing) therefore clicking these links can lead to malicious websites or malware downloads."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 11: Why is it recommended to use a Virtual Private Network (VPN) when using public Wi-Fi?",
                Options = new string[] { "A) To encrypt your traffic and hide your data from hackers" , "B) To speed up your internet connection", "C) To change the color of your browser", "D) To download files faster" },
                CorrectAnswer = "A",
                Explanation = "A VPN creates an encrypted tunnel for your internet traffic which prevents people on the same public network from intercepting your sensitive information."
            });

            quizQuestions.Add(new QuizQuestions
            {
                QuestionText = "Question 12: What is the most important reason to install software updates promptly?",
                Options = new string[] { "A) To get new emojis", "B) To change the background theme", "C) To patch security vulnerabilities that attackers can exploit", "D) To make the file size larger" },
                CorrectAnswer = "C",
                Explanation = "Software updates frequently contain 'security patches' that fix known vulnerabilities which closes the doors that hackers use to break into systems."
            });
        }
        private void DisplayQuestion()
        {
            var q = quizQuestions[currentQuestionIndex];
            rtbChatLog.AppendText($"Chatbot: {q.QuestionText}\n{string.Join("\n", q.Options)}\n(Type 'stop' or 'quit' to stop the quiz)" + Environment.NewLine);
        }
        private int questionsAttempted = 0;

        private void ProcessQuizAnswer(string answer)
        {
            if (answer.ToLower() == "stop" || answer.ToLower() == "quit")
            {
                rtbChatLog.AppendText("Chatbot: I see you decided to stop the quiz now. You scored " + score + ". I hope next time you will complete the quiz. See you next time!" + Environment.NewLine);
                currentQuestionIndex = -1;
                return;//This is to stop the quiz early
            }

            questionsAttempted++;

            var q = quizQuestions[currentQuestionIndex];
            if (answer.ToUpper() == q.CorrectAnswer)
            {
                score++;
                rtbChatLog.AppendText("Chatbot: That's Correct! " + q.Explanation + "\n");
            }
            else
            {
                rtbChatLog.AppendText("Chatbot: Uh Oh That's Incorrect!. " + q.Explanation + "\n");
            }

            currentQuestionIndex++;
            if (currentQuestionIndex < quizQuestions.Count)
                DisplayQuestion();
            else
                EndQuiz();

        }

        private void EndQuiz()
        {
            /// Use quizQuestions.Count instead of questionsAttempted
            int totalQuestions = quizQuestions.Count;

            // This updates the log message to include the score
            string logMessage = $"Completed Cybersecurity Mini-Game. {totalQuestions} questions answered. Score: {score}/{totalQuestions}.";
            ResponseSystem.LogAction(logMessage);

            // This updates the final message sent to the user
            string finalMessage = $"Chatbot: You have completed the Cybersecurity Mini Game! You answered {totalQuestions} questions and got {score} correct!";
            rtbChatLog.AppendText(finalMessage + Environment.NewLine);

            //This resets the variables after playing the game
            currentQuestionIndex = -1;
            questionsAttempted = 0;
            score = 0;
        }
        

        private void rtbChatLog_TextChanged(object sender, EventArgs e)
        {

        }
    }

}

        
