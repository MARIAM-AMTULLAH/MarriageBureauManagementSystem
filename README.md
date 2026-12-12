# 💍 Amour Alliance — Marriage Bureau Management System

![C#](https://img.shields.io/badge/C%23-.NET_Framework_4.7.2-512BD4?logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/UI-Windows_Forms-0078D4?logo=windows&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-ADO.NET-CC2927?logo=microsoftsqlserver&logoColor=white)

A Windows desktop application for a marriage bureau. Members register, build a profile, search for suitable matches and send requests. **Contact details are only shared once both people agree.** It started as my Object-Oriented Programming semester project and was later extended with a SQL Server database and the full member workflow.

## ✨ Features

| Screen | What it does |
|---|---|
| **Register** | Create an account. Validates name, username, password strength, age (18+), Pakistani mobile number and email |
| **Login** | Username and password checked against a PBKDF2 hash. The same error is shown for an unknown user and a wrong password |
| **Home** | Welcome panel with your package and the number of new requests |
| **Profile** | View account details and edit city, phone, email, education, profession, marital status and "about me" |
| **Search** | Filter by gender, age range, city and education. You never appear in your own results, and phone numbers are hidden |
| **Send request** | Send a request with an optional message. Blocks duplicates in either direction and enforces the package's monthly limit |
| **My requests** | *Received* and *Sent* tabs. Accept or reject pending requests. Phone numbers become visible only after acceptance |
| **Packages** | Free / Silver / Gold plans with different monthly request limits. Switch plans instantly (payment at the office) |
| **Contact us** | Send a message to the bureau, saved in the database |

## 🧱 Design

```
MarriageBureauManagementSystem_OOP/
├── Models/        Person (abstract) → Client, Package, MatchRequest
├── Data/          Db + one repository per table (all SQL lives here)
├── Services/      PasswordHasher, Validator, Session, UiHelper
├── *.cs           Windows Forms screens (UI only, call repositories)
└── App.config     SQL Server connection string
Database/
└── MarriageBureauDB.sql   tables, constraints, indexes, seed data
```

**OOP concepts used**
- **Abstraction and inheritance:** `Person` is an abstract base class, and `Client` inherits from it
- **Encapsulation:** `FullName` trims input in its setter, and `Age` is calculated from the date of birth instead of being stored
- **Polymorphism:** `Summary()` is `virtual` in `Person` and overridden in `Client`
- **Separation of concerns:** forms handle the UI, repositories handle SQL, and `Validator` holds the business rules. `Validator` has no UI or database code, so it can be unit tested

**Security and data integrity**
- Passwords are hashed with **PBKDF2-SHA256** (100,000 iterations, random salt) and compared in constant time. Plain-text passwords are never stored
- Every query uses **parameters**, never string concatenation, which prevents SQL injection
- Database constraints back up the app's rules: `UNIQUE` username, `CHECK` age 18+, `CHECK` sender ≠ receiver, `UNIQUE (SenderID, ReceiverID)`, and allowed status values
- Only the receiver can answer a request, and only while it is pending (`WHERE ReceiverID = @Me AND Status = 'Pending'`)

## 🗄️ Database

| Table | Purpose |
|---|---|
| `Packages` | Free / Silver / Gold with price, duration and monthly request limit |
| `Clients` | Account and profile (FK → Packages) |
| `MatchRequests` | Who sent a request to whom, the message, status and timestamps |
| `ContactMessages` | Messages from members to the bureau |

## 🚀 Run it

Requirements: Windows, **Visual Studio** (with ".NET desktop development"), and **SQL Server Express** with SSMS.

1. Open `Database/MarriageBureauDB.sql` in SSMS and run it (F5). It creates `MarriageBureauDB` with seed packages.
2. Open `MarriageBureauManagementSystem_OOP/App.config` and check `Data Source`. The default is `.\SQLEXPRESS`. If your server has a different name, copy it from the SSMS "Connect" box.
3. Open `MarriageBureauManagementSystem_OOP.sln` in Visual Studio and press **F5**.
4. Register two accounts (one male, one female), search from one, send a request, then log in as the other to accept it.

## 🛣️ Future improvements

- Unit tests for `Validator` and `PasswordHasher` (MSTest)
- An admin screen for bureau staff (verify profiles, read contact messages)
- Profile photos, and blocking or reporting members

## 👩‍💻 Author

**Mariam Amtullah** · [GitHub](https://github.com/MARIAM-AMTULLAH) · [LinkedIn](https://www.linkedin.com/in/mariam-amtullah)
