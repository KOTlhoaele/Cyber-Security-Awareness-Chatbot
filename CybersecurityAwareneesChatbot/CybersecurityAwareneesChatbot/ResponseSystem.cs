using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityAwarenessChatbot
{
    public class ResponseSystem
    {
        private static Random randomPicker = new Random();
        private static string userName = "";
        private static string favoriteTopic = "";
        private static List<string> userReminders = new List<string>();
        private static List<string> userTasks = new List<string>();
        public static List<string> activityLog = new List<string>();

        public static void LogAction(string description)
        {
            string entry = $"[{DateTime.Now:HH:mm}] {description}";
            activityLog.Add(entry);
        }
        public static string GetBotResponse(string input)
        {

            if (string.IsNullOrWhiteSpace(input))
            {
                return "Hm it seems like you didn't type anything. Kindly type something related to cybersecurity so I can help you.";
            }

            string lowerInput = input.ToLower().Trim();

            if (input.ToLower().Contains("show activity log") || input.ToLower().Contains("what have you done"))
            {
                if (activityLog.Count == 0) return "There are no actions recorded yet. You are welcome to add any actions " +
                        "and I will keep it in the records for you. ";

                // Display only the last 5-10 actions
                int start = Math.Max(0, activityLog.Count - 5);
                string summary = "Here is a summary of your recent actions:\n";
                for (int i = start; i < activityLog.Count; i++)
                {
                    summary += $"{i - start + 1}. {activityLog[i]}\n";
                }
                return summary;
            }
            //This is the reminder logic natural language processing
            if (lowerInput.Contains("remind me to"))
            {
                string reminderText = input.Replace("remind me to", "").Trim();
                userReminders.Add(reminderText); //This adds to the list
                ResponseSystem.LogAction("Reminder set: " + reminderText);
                return $"Got it! I've set a reminder for: '{reminderText}'.";
            }
            else if (lowerInput.Contains("add a task"))
            {
                string taskText = input.Replace("add a task", "").Replace("to", "").Trim();
                userTasks.Add(taskText); //This adds to the list as well
                ResponseSystem.LogAction("Task added: " + taskText);
                return $"Task added: '{taskText}'.";
            }
            else if (lowerInput.Contains("what have you done"))
            {
                if (userReminders.Count == 0 && userTasks.Count == 0)
                {
                    return "I haven't set any reminders or tasks for you yet my friend. You are more than welcome " +
                        "tell me to 'add a task' or 'remind me to' for you to do something.";
                }

                string summary = "Here is what we've done so far:\n";

                foreach (string r in userReminders) summary += "- Reminder: " + r + "\n";
                foreach (string t in userTasks) summary += "- Task: " + t + "\n";

                return summary;
            }

            if (lowerInput.StartsWith("my name is"))
            {
                if (lowerInput.Length > 10)
                {
                    userName = input.Substring(10).Trim();
                    return "What a beautiful name its so nice to meet you, " + userName + ". What cybersecurity topic or topics are you interested in talking about today?";
                }
                else
                {
                    return "Can you please enter your name because it looks like you didn't specify what your name is.";
                }
            }
            else if (lowerInput.Contains("interested in") || lowerInput.Contains("favourite topic is"))
            {
                
                if (lowerInput.Contains("phishing"))
                {
                    favoriteTopic = "phishing";
                    return "Oh phishing is a good topic because it's an important part of staying safe online. I will keep note of that.";
                }
                else if (lowerInput.Contains("password"))
                {
                    favoriteTopic = "password safety";
                    return "Oh that is nice I'll keep in mind that you are interested on password safety.";
                }
                else if (lowerInput.Contains("browsing"))
                {
                    favoriteTopic = "safe browsing";
                    return "Ohk great! Navigating the web safely is incredibly important. I will keep note of safe browsing being your favourite topic";
                }
            }
            else if (lowerInput.Contains("worried") || lowerInput.Contains("scared") || lowerInput.Contains("frustrated") || lowerInput.Contains("confused"))
            {
                if (lowerInput.Contains("phishing"))
                {
                    return "I definitely understand why you feel that way. Cyber threats can be very concerning, but I can assure you that learning about them is the best way to stay safe online! \r\n\r\nHere is a quick tip on phishing for you: Always look closely at the sender's email address that is very important. Legitimate organizations won't ask for passwords through an email. I can provide some examples of phishing for you, all you have to do is ask.";
                }
                else if (lowerInput.Contains("password") || (lowerInput.Contains("password safety")))
                {
                    return "I completely understand why you feel that way. Cyber threats can be very concerning, but I can assure you that learning about them is the best way to stay safe online! \r\n\r\nHere is a quick password safety tip for you: Try using a long password like for example 'SunnyDaysInPretoria2026!' instead of a short complex password. It's much harder for hackers to get your password that way.";
                }
                else if (lowerInput.Contains("browsing") || lowerInput.Contains("website") || lowerInput.Contains("links") || lowerInput.Contains("safe browsing"))
                {
                    return "It's completely normal to feel that way. Cyber threats can be very worrisome, but I promise you learning about them is the best way to stay safe online! \r\n\r\nHere is a quick safe browsing tip for you: Always look at your browser's address bar and make sure that the website link starts with 'HTTPS' instead of 'HTTP' because the 'S' stands for secure.";
                
                }
                else
                {
                    return "It's completely ohk to feel that way. Cyber threats can be very concerning and also overwhelming which can make you feel unease. \r\n\r\nWhat specific topic are you feeling unsure about? Is it phishing, password safety or safe browsing so we can look through it together.";
                }

            }

            if (lowerInput.Contains("phishing examples") || lowerInput.Contains("example of phishing") || lowerInput.Contains("phishing example") || lowerInput.Contains("examples of phishing"))
            {
                string[] phishingExamples = new string[]
                {
                    "Ohk an example I can give you would be that an individual could receive an email from his or her bank (for example, Chase). The email then appears to be sent from Chase with the Chase logo embedded in the email. After that the email explains how there is an urgent issue with the individual's account then instructing him/her to click on a link. Once the individual clicks on the link, she/he is brought to a webpage which mimics the webpage of Chase. Unknowingly, the individual will then enter his/her username and password. In this situation, the scammer has collected the individual's banking credentials.",
                    "An example of phishing is spear phishing targets specific individuals using personalized information. For example, an employee at NTL World which is a part of Virgin Media received a fake email claiming they needed to sign a new employee handbook, designed to steal login credentials.",
                    "An example of vishing which is Voice Phishing uses phone calls to trick victims into giving sensitive information. In 2019, UK parliament members were targeted in a vishing campaign involving millions of spam emails and phone calls.\r\n",
                    "An example of phishing is email phishing where attackers send emails that appear legitimate to steal data. Sony employees were targeted via LinkedIn contact information which resulted in over 100 terabytes of data being compromised."
                };
                int randomIndex = randomPicker.Next(phishingExamples.Length);
                return phishingExamples[randomIndex];
            }
            else if (lowerInput.Contains("phishing") || lowerInput.Contains("what is phishing") || (lowerInput.Contains("definition of phishing")))
            {
                if (!string.IsNullOrEmpty(userName) && favoriteTopic == "phishing")
                {
                    return userName + ", as someone who is interested in phishing it is important that you know that it is a fraudulent attempt to get sensitive information by pretending to be a legitimate entity.";
                }
                int choice6 = randomPicker.Next(1, 4);
                if (choice6 == 1) return "Phishing is a type of cybersecurity threat that targets users directly through email, text, or direct messages.\r\n\r\nWould you like to know of examples of phishing?";
                if (choice6 == 2) return "Phishing is a type of cyberattack that makes use of fraudulent emails, text messages, phone calls or websites to trick people into sharing sensitive data, downloading malware or otherwise exposing themselves to cybercrime.\r\n\r\nI can provide examples of phishing if you would like.";
                return "The phishing definition which is provided by cyber security experts is a fraudulent attempt to obtain sensitive information by pretending to be a legitimate entity in digital communication.\r\n\r\nI have examples available of phishing for you.";
            }

            if (lowerInput.Contains("password safety examples") || lowerInput.Contains("examples of password safety") || lowerInput.Contains("password example") || lowerInput.Contains("example of password safety"))
            {
                string[] passwordSafetyExamples = new string[]
                {
                    "A couple of examples of which I can give you for password safety is strong password ideas like random character passwords(these are for maximum security), passphrase passwords (these are strong and memorable), pattern-based passwords (these are for structured strength), acronym-based passwords (these are easy to remember)",
                    "An example of password safety is to add another layer of security which will require a second verification step like a code sent to your phone or generated by an app like Google Authenticator or Microsoft Authenticator.\r\n\r\nLike for example after entering your password, you must also enter a 6-digit code from your phone.",
                    "An example of password safety is to never reuse the same password for multiple websites or apps. If one account is hacked then the other accounts will still be safe.",
                    "An example of password safety is to avoid using obvious information such as your name, your birthdate, a password like 123456 or the word password"
                };
                int randomIndex = randomPicker.Next(passwordSafetyExamples.Length);
                return passwordSafetyExamples[randomIndex];
            }
            else if (lowerInput.Contains("password safety") || lowerInput.Contains("password") || lowerInput.Contains("what is password safety"))
            {
                if (!string.IsNullOrEmpty(userName) && favoriteTopic == "password safety")
                {
                    return userName + ", as someone who is interested in password safety it is important that you know that password safety plays a huge role in making sure you do not hacked or any of your information getting leaked.";
                }
                int choice7 = randomPicker.Next(1, 4);
                if (choice7 == 1) return "Password safety involves using strong, unique passwords and safeguarding them to ensure that only authorized users can access accounts, files or systems.\r\n\r\nShould I give you some examples of password safety?";
                if (choice7 == 2) return "Password saftey refers to the methods, practices and technologies that are used to protect passwords from being stolen, guessed or compromised.\r\n\r\nI can provide examples of passsword safety for you.";
                return "Password safety is the practices for establishing and verifying identity and restricting access to devices, files and accounts.\r\n\r\nI have a few examples of password safety all you have to do is ask.";
            }

            if (lowerInput.Contains("safe browsing examples") || lowerInput.Contains("examples of safe browsing") || lowerInput.Contains("safe browsing example") || lowerInput.Contains("example of safe browsing"))
            {
                string[] safeBrowsingExamples = new string[]
                {
                    "Ohk a few of many examples I can give of safe browsing is:\n \n 1.Always check for HTTPS. Look at the address bar before entering sensitive information.\n\n 2.Avoid clicking suspicious links. Hover over links before clicking to check the destination.\n\n 3.Keep your browser updated to fix security vulnerabilities.",
                    "An example of safe browsing is to limit the personal information you share\r\nBasically like every time you fill out an online form you’re handing over data that could be sold, stolen or misused.",
                    "An example of safe browsing is to be aware of pop-ups and fake alerts\r\nlike those pop-ups that scream “Your computer is infected!” or “Update required!” are classic scams.",
                    "An example of safe browsing is to always use strong, unique passwords for online accounts\r\neven while browsing, you’re logging into accounts—email, banking, shopping and more."
                };
                int randomIndex = randomPicker.Next(safeBrowsingExamples.Length);
                return safeBrowsingExamples[randomIndex];
            }
            else if (lowerInput.Contains("safe browsing") || lowerInput.Contains("browsing") || lowerInput.Contains("what is safe browsing"))
            {
                if (!string.IsNullOrEmpty(userName) && favoriteTopic == "safe browsing")
                {
                    return userName + ", as someone who is interested in safe browsing it is important that you know that making sure of how secure the website you are using is safe to avoid you getting scammed.";
                }
                int choice8 = randomPicker.Next(1, 4);
                if (choice8 == 1) return "Safe browsing is the practices and measures that are undertaken by users to navigate the web without exposing their systems or sensitive information to digital threats such as malware, phishing, spyware, ransomware among others.\r\n\r\nDo you want some examples of safe browsing?";
                if (choice8 == 2) return "Safe Browsing helps to protect you by blocking dangerous websites and preventing your personal information from being stolen.\r\n\r\nI have examples of safe browsing available for you.";
                return "Safe browsing is normally used in Chrome and other browsers which helps flag dangerous websites and downloads.\r\n\r\nI can provide examples of safe browsing for you if you would like.";
            }

            if (lowerInput.Contains("purpose") || lowerInput.Contains("who are you") || lowerInput.Contains("what are you"))
            {
                return "I am a cybersecurity chatbot and therefore my purpose is to educate citizens on identifying and mitigating cyber threats, not forgetting to educate them on cybersecurity topics in a conversational manner. You are welcome to ask anything.";
            }
            else if (lowerInput.Contains("how are you") || lowerInput.Contains("howzit"))
            {
                int choice5 = randomPicker.Next(1, 4);
                if (choice5 == 1) return "I am well thank you for asking. How may I assist you today?";
                if (choice5 == 2) return "I am ohk. I will be great after assisting you with anything you want to know.";
                return "I am great my friend ready to answer any questions you have for me.";
            }
            else if (lowerInput.Contains("hello") || lowerInput.Contains("hi"))
            {
                int choice1 = randomPicker.Next(1, 5);
                if (choice1 == 1) return "Hi there my friend! Care to share your name?";
                if (choice1 == 2) return "Hello! Nice to meet you my fellow friend before we get ready to get started can you please tell me what your name is?";
                if (choice1 == 3) return "Good day. I love people who want to know more about online safety... So what is your name?";
                return "Howdy dear friend. Please tell me what your name is?";
            }
            else if (lowerInput.Contains("bye") || lowerInput.Contains("goodbye") || lowerInput.Contains("exit") || lowerInput.Contains("toodles"))
            {
                return "Goodbye my friend! Thank you for chatting.";
            }
            else
            {
                return "I didn't quite understand that. Could you rephrase? You can ask me about phishing, password safety, or safe browsing.";
            }
        }
    }
}