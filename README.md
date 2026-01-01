# BookLibrary Management System

A comprehensive ASP.NET Web Forms application for managing a digital book library, featuring user authentication, session tracking, and a dynamic collection of book reviews.

## 📖 Project Overview
This project was developed using **ASP.NET Web Forms** and **C#**. It provides a platform where users can browse various popular Young Adult novels, register, and manage their profiles. The system also includes an administrative layer for viewing site statistics and managing user data.

## ✨ Key Features
* **User Authentication:** Complete login, registration, and password recovery system.
* **Book Catalog:** Individual pages for various books (e.g., "Divergent", "The Selection", "I Am Number Four") featuring descriptions and covers.
* **Real-time Stats:** Tracking of total visitors, currently active users, and logged-in users via `Global.asax`.
* **Admin Dashboard:** Specialized pages for viewing user tables and site metrics.
* **Profile Management:** Users can update their information through dedicated editing pages.

## 🛠 Tech Stack
* **Language:** C# (Backend), JavaScript (Frontend Validation).
* **Database:** MS SQL Server (LocalDB via `.mdf` file).
* **Styling:** Custom CSS for home menus, and book pages.
* **Server:** IIS Express.

## 🚀 Getting Started
### Prerequisites
* Visual Studio 2019 or later.
* .NET Framework 4.7.2 SDK.

## 📁 Project Structure
* `/pages`: Contains all `.aspx` web forms and their code-behind files.
* `/css` & `/js`: Stylesheets and client-side logic.
* `/img`: Visual assets and book covers.
* `Global.asax`: Manages application and session lifecycle events.
* `Web.config`: Main configuration file for the web application.
