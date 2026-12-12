using System;
using System.Collections.Generic;
using System.Text;
using System.Threading; // The System.Threading is used to give access to the 'Thread.Sleep', 
// which basically is like a timer to slow down the program
using Console = Colorful.Console;
using Colorful;
using System.Drawing;


namespace PROG6221_POE_Cybersecurity_Awareness
{
    internal class ChatbotUI
    
   {
        public static void TypedMessage(string message)
        {
            foreach (char c in message) //This is to print one specific letter and stay on the same line
            {
                Console.Write(c);
                Thread.Sleep(30); // This is to wait for 30 milliseconds before printing the next letter
            }
            Console.WriteLine();
        }


        public static void DisplayLogo()
        {
            //This is the ACII Logo. I used Chatgpt which has beeen referenced in the
            //ReadMe to help me align it as I had already started with the deisgn on my own

            
            
            Console.WriteLine(@"

   ___  _  _  ___  ____  ___       
  / __)( \/ )(  _)( ___)(  _ \  
 ( (__  \  /  ) _  )__)  )   / 
  \___) (__) (___)(____)(_)\_) 
                               
           ___   __  ____ 
         (  _ \ /  \(_  _)
          ) _ ((  O ) )(  
         (____/ \__/ (__)
    ", Color.Blue);
           
        }
    
        public static string GetUserName()
        {
            
            Console.Write("Please enter your name: ");
            
            
            string name = Console.ReadLine();

            // If the user just hits enter accidentally instead of the program closing they will be called my friend
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "My Friend";
            }
            string divider = new string('*', 155); //This is to make the astericks longer than me manually doing it

            Console.WriteLine($"\n{divider}", Color.Blue);
            Console.WriteLine($"\nHello {name}. Welcome to the Cybersecurity Awareness Chatbot :)", Color.Blue);
            Console.WriteLine($"\n{divider}", Color.Blue);


            return name;
        }

    }
    }

