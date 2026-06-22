# C.R.U.S.H. Cybersecurity Assistant

This project is a desktop application designed to educate South African citizens on cybersecurity through an interactive chatbot, featuring a Graphical User Interface (GUI), database-driven task management, a quiz mini-game to test your knowledge, and activity logging (even a little easter egg that can be found inthe application).

---

## Setup Instructions

Follow these steps to prepare the environment for your application:

* **Requirements:** Ensure you have Visual Studio 2022 and the .NET 6.0 SDK or newer installed.
* **Cloning:** Clone the repository to your local development environment .You can do this through GitHUb desktop or downloading the vip file
* **Compilation:** Open the solution file in Visual Studio and verify that the project builds successfully.
* **Database:** The application uses a local SQLite database file (`CyberSecurityBotDb.db`) to store tasks. Ensure the application has write permissions in the project folder to allow for database creation and CRUD operations.


---

## Usage Instructions & Examples

The application is fully GUI-based, featuring intuitive controls and a conversational interface.

### 1. Task Assistant
* **Adding Tasks:** Users can register tasks by typing them in the specified format (e.g., "Add task - Review privacy settings"). Using prommpts like "can I add a task"
* **Reminders:** After adding a task, the bot will prompt for a reminder; users can specify a timeframe (e.g., "Remind me in 3 days" or just type the number "3").
* **Management:** The GUI allows users to view all stored tasks, mark them as completed, or delete entries directly, with all changes syncing to the database.

### 2. Cybersecurity Mini-Game (Quiz)
* **Execution:** Access the quiz by triggering the appropriate command. e.g "start quiz"
* **Interaction:** The game presents questions one at a time, requiring user input for selection.
* **Feedback:** The system provides immediate feedback for correct or incorrect answers and tracks the cumulative score.

### 3. Activity Log
* **Viewing:** Users can request a log of actions (e.g., "Show activity log").
* **Navigation:** The log displays entries in paged format (5-10 actions per view), with a "show more" feature to navigate the history.

---

## Continuous Integration & GitHub

To comply with the POE requirements:

* **Commit History:** This repository contains at least six meaningful commits documenting the progression of the development.
