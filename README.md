# Cybersecurity Awareness Chatbot

I created the Cybersecurity Awareness Chatbot because I wanted combine simple task management and also digital security education. Most of the time we focus on doing tasks without thinking about the security of the data we handle. This project ws created with the goal of helping others build better cybersecurity habits through a simple and interactive interface.

# How It Works
This is a tool that logs what you do and challenges your security knowledge so it isnt just a basic CRUD application.

It uses a MySQL backend to keep all the tasks safe and consistent.

I implemented a quiz mini game which tests your knowledge on real world cyber threats.

I added a voice over integration to make the application feel a bit more alive when you first run it.

# The Reality Of Creating The Application
Building this application had its challenges.

 Keeping the activity log consistent across different classes was a bit of a challenge therefore I ended up solving it by using a public static List<string> in the ResponseSystem class which finally let the history persist without getting wiped every time a user navigated between forms.

Getting the audio to trigger correctly was also a challenge because it kept crashing. I eventually realized that setting the build action for my audio assets to "Copy if Newer" was the simple fix I needed to stop the applicationg from crashing.

# Future Plans
If I were to keep working on this, I’d love to:

Add Real Personality like using some basic NLP so the bot feels more like a conversation partner rather than just a button-based UI.

Move to the Cloud because right now, everything lives locally. Migrating the database to Azure would be a great next step especially since I've been working with Azure services like SQL Database recently.

# Getting It Running
Since this relies on a local MySQL connection, here is how you can get it working:

Firstly is to clone the repo meaning that you get the code onto your machine.

Secondly is the database so you make sure your local MySQL server is up and running and then you import the passenger_safety_db schema from the documents folder.

Lastly is to open Visual Studio and make sure your NuGet packages are restored then you should be good to go.

# Reference List
1. DJ Oamen (Jul 20, 2024) How to Create a Tournament Scoring System in C# - Part 1 of 3. [Online]. Available at: https://www.youtube.com/watch?v=T798yVl_d3w 
   [Accessed: 21 June 2026] 

2. IBM Technology (Aug 11, 2021) What is NLP (Natural Language Processing)? [Online]. Available at: https://www.youtube.com/watch?v=fLvJ8VdHLA0 
   [Accessed: 21 June 2026] 

3. Moo ICT (Oct 20, 2022) C# Tutorial - Make a multiple choice quiz game using Win Forms (Audio Improved). [Online]. Available at: https://www.youtube.com/watch?v=hhPEvUzyz2E
[Accessed: 20 June 2026] 

4. OpenAI. (n.d.) ChatGPT. [Online]. Available at: https://chat.openai.com 
   [Accessed: 22 June 2026] 

5. ZeroTokensAI (Oct 15, 2025) CONNECTION TO MYSQL IN VISUAL STUDIO 2026 | C# MySQL Connection in Visual Studio. [Online]. Available at: https://www.youtube.com/watch?v=5Js-DIkxZN4      
[Accessed: 21 June 2026] 