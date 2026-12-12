using System;
using System.Collections.Generic;
using System.Text;
using Console = Colorful.Console;
using Colorful;
using System.Drawing;

namespace PROG6221_POE_Cybersecurity_Awareness
{
    internal class ResponseSystem
    {
        public static string GetBotResponse(string input)
        {
            // This is for the input validation for any empty or null strings
            if (string.IsNullOrWhiteSpace(input))
            {
                return "Hm it seems like you didn't type anything. Kindly type something related to cybersecurity so I can help you.";
            }
            //This is to convert everything to lowercase so that both "Phishing" and "phishing" work for example
            string lowerInput = input.ToLower();

            // The switch statement is used because its quicker than using 'if' statements
            switch (lowerInput)
            {
                //Reason there is more than one case for each is so that
                //if the user types this OR that they get the same answer

                case "hello":
                case "hi":
                case "hey":
                case "heyy":
                case "hii":
                case "wassup":
                case "sup":
                    return "Hi there my friend!";

                case "how are you":
                case "how are you?":
                case "how are you doing":
                case "how are you doing?":
                case "howzit":
                    return "I am well thank you for asking. How may I assist you today?";

                case "what is your purpose?":
                case "what is your purpose":
                case "what's your purpose?":
                case "what's your purpose":
                case "what are you all about":
                case "what are you used for":
                case "what are you about":
                case "what are you":
                case "who are you":
                case "tell me about yourself":
                case "tell me more about yourself":
                    return "I am a cybersecurity chatbot and therefore my purpose is to educate citizens on identifying and mitigating cyber threats, " +
                        "not forgetting to educate them on cybersecurity topics in a conversational manner. " +
                        "You are welcome to ask anything.";

                case "ohk what can i ask you about?":
                case "ohk what can i ask you about":
                case "what can i ask you about":
                case "what can i ask you about?":
                case "like":
                case "like?":
                    return "You can ask me about anything related to cybersecurity you know, like " +
                        "what phishing is, what password safety is and what safe browsing is. " +
                        "I can also provide examples of each if you ask me :)";


                case "what is phishing?":
                case "what is phishing":
                case "what's phishing":
                case "whats phishing":
                case "what's phishing?":
                    return "Phishing is a type of " +
                        "cybersecurity threat that targets users directly through email, text, or direct messages.";

                case "can you give me an example of phishing?":
                case "can you give me an example of phishing":
                case "can you give me an example of what phishing is":
                case "give me an example of phishing":
                case "give me examples of phishing":
                case "give me an example of what phishing is":
                case "ohk give me an example of what phishing is":
                    return "Ohk an example I can give you would be that an individual could recieve an email from his or her bank (for example, Chase). " +
                        "\r\nThe email then appears to be sent from Chase with the Chase logo embedded in the email." +
                        "\r\nAfter that the email explains how there is an urgent issue with the individual's account then " +
                        "instructing him/her to click on a link to address the matter right now." +
                        "\r\nOnce the individual clicks on the link, she/he is brought to a webpage which mimics the webpage of Chase. " +
                        "\r\nUnknowingly, the individual will then enter his/her username and password to enter the website." +
                        "\r\nIn this situation, the scammer has collected the individual's banking credentials. " +
                        "Further, by visiting the fraudulent banking site, the individual may have unknowingly downloaded malware to his/her " +
                        "computer, which will be tracking and collecting other data and sending it to the scammer";

                case "what is password safety?":
                case "what is password safety":
                case "what's password safety?":
                case "whats password safety":
                case "what's password safety":
                    return "Password safety which is also known as password security or protection, involves using strong, unique passwords and " +
                        "safeguarding them to ensure that only authorized users can access accounts, files or systems.";

                case "can you give me an example of what password safety is?":
                case "can you give me an example of password safety":
                case "can you give me an example of what password safety is":
                case "give me an example of password safety":
                case "give me examples of password safety":
                case "give me an example of what password safety is":
                case "ohk give me an example of what password safety is":
                    return "A couple of examples of which I can give you for password safety is strong password ideas like " +
                        " random character passwords(these are for maximum security), passphrase passwords (these are strong and memorable)," +
                        " pattern-based passwords (these are for structured strength), acronym-based passwords (these are easy to remember)";

                case "what is safe browsing?":
                case "what is safe browsing":
                case "what's safe browsing?":
                case "whats safe browsing":
                case "what's safe browsing":
                    return "Safe browsing is the practices and measures that are undertaken by users to navigate the web without exposing their " +
                        "systems or sensitive information to digital threats such as malware, phishing, spyware, ransomware among others.";

                case "can you give me an example of what safe browsing is?":
                case "can you give me an example of safe browsing":
                case "can you give me an example of what safe browsing is":
                case "give me an example of safe browsing":
                case "give me examples of safe browsing":
                case "give me an example of what safe browsing is":
                case "ohk give me an example of what safe browsing is":
                    return "Ohk a few of many examples I can give of safe browsing is:\n " +
                        "\n 1.Always check for HTTPS. Look at the address bar before entering sensitive information because a secure " +
                        "website should start with https:// and display a lock icon. The “S” stands for “secure.” by the way.\n" +
                        "\n 2.Avoid clicking suspicious links because phishing attempts often come in the form of links in emails, " +
                        "ads, or pop-ups. To be safe, hover over links before clicking to check the actual destination, " +
                        "if the URL looks strange, contains misspellings, or doesn’t match the company name it’s best to avoid it.\n" +
                        "\n 3.Keep your browser updated " +
                        "because hackers often exploit vulnerabilities in outdated browsers.\n" +
                        "\n 4.Be careful with public Wi-Fi. Free Wi-Fi at coffee shops, airports and hotels is convenient but risky " +
                        "because hackers can set up fake networks or intercept your traffic.\n" +
                        "\n 5.Use strong, unique passwords for online accounts. Even while browsing, you’re logging into accounts—email, banking, shopping and more" +
                        ",so weak or repeated passwords are one of the most common causes of data breaches.\n";

                
                case "bye":
                case "exit":
                    return "Goodbye my friend chat later and be safe online!";

                // This is for Input Validation
                default:

                    return "I didn't quite understand that. Could you rephrase?";


            }
        }
    }
}
