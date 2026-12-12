# The Project Overview
The Cybersecurity Awareness Chatbot application has been developed to meet the requirements of the part 2 of the Portfolio of Evidence (POE). The main purpose of the chatbot is to engage with users in a conversational and responsive manner and also educating them on identifying, mitigating and also understanding huge digital threats.

The application focuses on three specific cybersecurity domains:

Phishing (which includes email pishing, spear phishing and vishing)

Password Safety (which includes passphrases and Multi-Factor Authentication (MFA) )

Safe Browsing (which includes HTTPS validation and any malicious pop-up handling)

# Core Functional Requirements & Architecture
The system separates the user interaction logic from the main processing engine in order to support readability and any future modular extension.

Object Oriented Programming (OOP) Implementation: The main messaging engine is wrapped up within the ResponseSystem class which is inside the GetBotResponse(string input) method which ensures clean component division.

Data Optimization Structures: To handle the random examples efficiently the string[] arrays is what was used for it. This makes sure of smooth readability, low memory overhead and allows quick extension for upcoming iterations of the POE.

Persistent Context Memory: The application maintains static variables like for example userName and favoriteTopic to keep track of user context across turns, which adjusts educational statements once the details have been established.

# Advanced Input & Sentiment Handling
Keyword Recognition
The chatbot makes use of sequential, lower-case parsing which is combined with .Trim() operations to maintain fast validation across messy user formatting. Key evaluation pathways include:

Sentiment Detection: This catches emotional vulnerability statements like "worried", "scared", "frustrated", "confused" for example. If a sentiment is expressed with a specific topic, the bot immediately responds by providing a comforting reassurance message along with a defense tip which fully eliminates conversational dead-ends.

Explicit Intent Routing: This identifies specific requests for definitions such as "what is..." or multi-layered practical definitions through dynamic data selection arrays.

Error Handling and Edge Cases
To maintain professional-grade, crash-free performance the implementation has explicit boundary logic:

Whitespace & Empty Inputs: This is checked through string.IsNullOrWhiteSpace(input) to avoid string index faults or the app crashing.

Incomplete Commands: Commands like "my name is" that are followed by empty inputs due to no name being entered are stopped by character-length checking being lowerInput.Length > 10. This prompts the user to supply their details without falling back into generic messages or raising exceptions.

Default Fallback Interceptor: Any unrecognised phrases will trigger a friendly rephrasing message which makes sure that the console stays active and never terminates unexpectedly.

# Multimedia Integration
The master project directory makes use of multimedia components to better presentation assets:

```text
   __  __   __  ___  ___  ___ 
 / __)(  )_(  )(  _)(  _)(  _ \
( (__  \    /   ) _)  ) _) )   /
 \___)  (__)   (___)(___)(_)\_)

            ___   __   ____
          (  _ \ /  \ (_  _)
           ) _ ((  O )  )(  
          (____/ \__/  (__)
```
  This is how the ASCII art looks to match the cybersecurity chatbot in order to give the application a professional layout.

 The appliation also has a welcome audio that plays immediately after the application runs.

 # I used the following to build this application:

1. The language that was used: C# (.NET 8.0)
2. For the solution format: Visual Studio .slnx

# How to run this program locally

1. Clone this repository to your computer.
2. Open the solution file (`CybersecurityAwarenessChatbot.slnx`) in Visual Studio 2022.
3. Run the project or press `F5` to run the console chatbot.

# Reference List
1. Aura. (n.d.) What is Safe Browsing? [Online]. Available at: https://help.aura.com/s/article/what-is-safe-browsing
[Accessed: 12 May 2026]

2. Blackdown. (June, 2025) Safe Browsing Explained: How to Stay Private in 2025. [Online]. Available at: https://www.blackdown.org/safe-browsing-explained/
[Accessed: 12 May 2026]

3. BroCode. (3 Jul, 2021) C# random numbers. [Online]. Available at: https://www.youtube.com/watch?v=1gSFd-YVFP8
[Accessed: 12 May 2026]

4. Cisco. (n.d.) What are password security and protection? [Online]. Available at: https://www.cisco.com/site/us/en/learn/topics/security what-are-password-security-and-protection.html
[Accessed: 12 May 2026]

5. Fortinet. (n.d.) Types of phishing attacks. [Online]. Available at: https://www.fortinet.com/resources/cyberglossary/types-of-phishing-attacks
[Accessed: 12 May 2026]

6. How to Create Github Tag [2026 Full Guide] (27 Aug, 2025) BehindTools. [Online].Available at: https://www.youtube.com/watch?v=VJIMHcAJxTA
[Accessed: 14 May 2026]


7. IBM. (2024) What is phishing? IBM Think. [Online]. Available at: https://www.ibm.com/think/topics/phishing
[Accessed: 12 May 2026]

8. IIFIS. (12 Dec, 2025) What is password security and why does it matter? [Online]. Available at: https://iifis.org/blog/what-is-password-security-and-why-does-it-matter [Accessed: 12 May 2026]

9. OpenAI. (n.d.) ChatGPT. [Online]. Available at: https://chat.openai.com
[Accessed: 12 May 2026]

10. SecurePals. (n.d.) Top 10 Safe Browsing Practices Everyone Should Know. [Online]. Available at: https://securepals.com/top-10-safe-browsing-practices-everyone-should-know/
[Accessed: 12 May 2026]

11. Techjockey. (30 Mar, 2026) What is Phishing? Understanding Phishing Attacks & Online Security. [Online]. Available at: https://www.techjockey.com/blog/what-is-phishing 
[Accessed: 12 May 2026]






