# Hotel Management System

A desktop-based **Hotel Management System** built with **C# Windows Forms** and **SQL Server LocalDB**.  
This project helps manage the core operations of a hotel, including **staff records**, **client records**, **room details**, and **reservations** through a simple graphical user interface.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Modules](#modules)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [How It Works](#how-it-works)
- [Database Setup](#database-setup)
- [Installation and Setup](#installation-and-setup)
- [Usage](#usage)
- [Screens in the Application](#screens-in-the-application)
- [Known Limitations](#known-limitations)
- [Suggested Improvements](#suggested-improvements)
- [Contributing](#contributing)
- [License](#license)
- [Author](#author)

---

## Overview

The **Hotel Management System** is a Windows desktop application designed to simplify hotel administrative tasks. It provides a central interface for handling:

- Staff information
- Client information
- Room information
- Reservation records

The application is suitable as a student project or a beginner-to-intermediate Windows Forms CRUD application that demonstrates database integration with SQL Server LocalDB.

---

## Features

### Authentication
- Login screen for user access

### Staff Management
- Add new staff members
- Update existing staff records
- Delete staff records
- Search staff by name
- Display all staff entries in a table

### Client Management
- Add new clients
- Update client records
- Delete client records
- Search clients by name
- Display all client entries in a table

### Room Management
- Add room details
- Edit room details
- Delete rooms
- Search room by room number
- Track room availability status

### Reservation Management
- Create reservations
- Update reservation records
- Delete reservations
- Search reservation by reservation ID
- Automatically change room status when a reservation is made or removed

---

## Modules

The system is divided into the following main modules:

### 1. Login Module
This is the entry point of the application. Users must log in before accessing the main dashboard.

### 2. Main Dashboard
After login, users are directed to the main interface where they can navigate to different sections of the application.

### 3. Staff Management Module
Handles the creation, editing, searching, viewing, and deletion of hotel staff records.

### 4. Client Management Module
Manages guest/client information stored in the database.

### 5. Room Management Module
Maintains room records and their occupancy status.

### 6. Reservation Management Module
Controls booking operations and updates room availability based on reservation activity.

---

## Tech Stack

- **Language:** C#
- **Framework:** .NET Framework
- **UI Framework:** Windows Forms
- **Database:** SQL Server LocalDB (`.mdf`)
- **Data Access:** ADO.NET / `System.Data.SqlClient`
- **IDE:** Visual Studio

---
## Database
This project connects to a SQL Server LocalDB database file:
Data Source=(LocalDB)\MSSQLLocalDB;
AttachDbFilename="C:\Users\adesesan abiodun\OneDrive\Documents\ImperialHoteldb.mdf";
Integrated Security=True;
Connect Timeout=30

Expected Tables
The application appears to use the following tables:
Staff_tbl
Client_tbl
Room_tbl
Reservation_tbl
You will need to create or attach a matching .mdf database locally for the application to run correctly.


## Project Structure

```bash
HotelManagement/
├── Form1.cs                     # Login form
├── Form1.Designer.cs
├── MainForm.cs                  # Main dashboard
├── MainForm.Designer.cs
├── Staffinfo.cs                 # Staff management form
├── Staffinfo.Designer.cs
├── Clientinfo.cs                # Client management form
├── Clientinfo.Designer.cs
├── Roominfo.cs                  # Room management form
├── Roominfo.Designer.cs
├── ReservationInfo.cs           # Reservation management form
├── ReservationInfo.Designer.cs
├── Program.cs                   # Application entry point
├── HotelManagement2.csproj      # Project file
├── HotelManagement2.sln         # Solution file
└── README.md
