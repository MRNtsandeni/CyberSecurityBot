# C.R.U.S.H. Cybersecurity Assistant

This project is a desktop application designed to educate South African citizens on cybersecurity through an interactive chatbot. It features a Graphical User Interface (GUI), database-driven task management, a quiz mini-game to test your knowledge, and paged activity logging (including a secret easter egg hidden within the application).

---

## Setup Instructions

Follow these steps to prepare the environment for your application:

* **Requirements:** Ensure you have Visual Studio 2022 and the .NET 6.0 SDK or newer installed.
* **Cloning:** Clone the repository to your local development environment using GitHub Desktop.
* **Alternative method:** Download the ZIP file, extract it, and open the solution file or .csproj in Visual Studio.
* **Compilation:** Open the solution file in Visual Studio and verify that the project builds successfully.
* **Database:** The application uses a local SQLite database file (`CyberSecurityBotDb.db`) to store tasks. Ensure the application has write permissions in the project folder to allow for database creation and CRUD operations.

---

## How to Use the App (Features & Examples)

When the app opens, it plays a welcoming audio voice greeting and displays a beautiful visual layout. Here is how to test all of its features:

### 1. Chatting & Talking to the Bot (NLP Simulation)

The bot understands regular sentences. You do not have to type rigid commands!
* **Example:** Type "can I add a task".
* **What happens:** The bot automatically figures out what you want to do and starts helping you set up a task.

### 2. Adding a Cybersecurity Task

You can save important security chores to a local database so you don't forget them.
* **Step 1:** Tell the bot what you want to do using the format: `Title - Description`.
    * *Example:* "Review Firewall - Check blocking rules".
* **Step 2:** The bot will ask if you want a reminder. Type `yes`.
* **Step 3:** The bot will ask how many days from now. Type a number like `5`.
* **What happens:** The bot safely saves this to the database, prints a success message, and instantly adds it to the DB Task Reminders list view panel on the right side of the screen.

### 3. Managing Your Saved Tasks (CRUD)

Look at the list view panel on the right side of your screen:
* **To Complete a Task:** Click on any task in the list to highlight it, then click the green "Mark Completed" button at the bottom. The bot will archive it and update the database.
* **To Delete a Task:** Highlight a task and click the red "Delete Task" button. The bot will permanently remove it from the database and update your screen.

### 4. Playing the Cybersecurity Quiz

Test your security knowledge with a 10+ question interactive game.
* **Example:** Type `start quiz` or `quiz me` into the chat.
* **What happens:** The bot will walk you through questions one by one, give you instant feedback on whether you are right or wrong, and calculate your final score at the end.

### 5. Checking the Activity Log (With Pagination)

The bot keeps a strict log of everything it does, but it only shows 5 items at a time so your screen stays clean.
* **Step 1:** Type `Show activity log` or `What have you done for me?` or 'show log'.
* **What happens:** The bot will show items 1 to 5.
* **Step 2:** Type `show more`.
* **What happens:** The bot naturally flips the page to reveal items 6 to 10!

### Together with thing like:

* **Introduction:** "[YourName]"
* **Security Tips:** "Tell me about passwords" or "Give me a phishing tip"
* **Follow-up:** "Another tip" or "Explain more"
* **Exit:** "Peace dude","Bye" or "Quit"

* **Memory & Recall:** Remembers your name and favorite security topics.
* **Seamless Flow:** Supports follow-up questions like "Tell me more."
* **Sentiment Detection:** Responds with empathy to words like "scared" or "worried."
* **Optimized Logic:** Uses Dictionaries for high-performance keyword matching.

* **Getting to know crush:** "How did you get your name" or "Nemo" , "What do you like", "Who are you"

* **Easter Egg:** "How did you get your name" or "Nemo" "Gnarly", "Radical"
---

## Continuous Integration & GitHub

To comply with the POE requirements:

* **Commit History:** This repository contains at least six meaningful commits documenting the progression of the development.

* **YouTube Link:** 
https://youtu.be/ZcNHEJEUBLE?si=9aXcnHt6rg2_l3BH
