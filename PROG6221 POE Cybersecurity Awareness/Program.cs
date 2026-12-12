using System;
using System.Collections;
using System.Media; // This is to ensure that the sound plays
using Console = Colorful.Console; //This is an extension used to have access to more colors alongside 'Colorful and 'Drawing'
using Colorful;
using System.Drawing;
namespace PROG6221_POE_Cybersecurity_Awareness
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayBotRecording();

            // The ChatbotUI.DisplayLogo is to call that class into the main class
    ChatbotUI.DisplayLogo();

            string userName = ChatbotUI.GetUserName();

            Console.WriteLine("\nPlease press the enter key to continue chatting with the Cyber Bot.\n" +
                "\nShould you feel like you have all the information you need from the chatbot " +
                "or you just want to close the app you can type 'bye' or 'exit' to close it.\n", Color.White);
            Console.ReadKey();

            bool keepChatting = true;

            while (keepChatting)
            {
                //The user's input
                
                Console.Write($"{userName}: \n", Color.Green);

                Console.ForegroundColor = Color.Green;
                string userInput = Console.ReadLine();

                //This gets the response from the ResponseSystem class
                //This is the chatbot's response

                
                string chatbotReply = ResponseSystem.GetBotResponse(userInput);

                string divider = new string('*', 155); //This is to make the astericks longer than me manually doing it
                Console.WriteLine($"\n{divider}\n", Color.Blue);
                Console.ForegroundColor = Color.Blue;
                ChatbotUI.TypedMessage(chatbotReply);
                Console.ResetColor();
                Console.WriteLine($"\n{divider}\n", Color.Blue);


                // If the user says bye  the loop will stop
                if (userInput.ToLower() == "bye" || userInput.ToLower() == "exit")
                {
                    keepChatting = false;
                }
            }
        }

        public static void PlayBotRecording()
        {
            try
            {
                SoundPlayer recording = new SoundPlayer("welcomeGreeting.wav.wav"); //This is the
                                                                                //name the computer uses
                                                                                //for the recording made (SoundPlayer)

                recording.PlaySync(); // PlaySync is used to wait for the audio to finish
                                      // before moving to the next line of code
            }
            catch (Exception ex) {
                // This is so if the file is missing the program does'nt crash
                Console.WriteLine("Could not play greeting audio: " + ex.Message);
            }


        }
    }
}
