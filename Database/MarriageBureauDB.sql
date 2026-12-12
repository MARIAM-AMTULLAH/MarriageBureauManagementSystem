/* =====================================================================
   Amour Alliance Marriage Bureau - database
   Run this whole script once in SQL Server Management Studio (SSMS).
   It creates the database, tables, constraints, indexes and seed data.
   ===================================================================== */

IF DB_ID('MarriageBureauDB') IS NULL
    CREATE DATABASE MarriageBureauDB;
GO

USE MarriageBureauDB;
GO

/* ---------------------------------------------------------------------
   1. Packages - membership plans
   MonthlyRequestLimit = how many requests a member may send per month
   (NULL means unlimited)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Packages (
    PackageID            INT IDENTITY(1,1) PRIMARY KEY,
    PackageName          VARCHAR(50)   NOT NULL UNIQUE,
    Price                DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    DurationMonths       INT           NULL CHECK (DurationMonths > 0),
    MonthlyRequestLimit  INT           NULL CHECK (MonthlyRequestLimit > 0),
    Features             VARCHAR(300)  NOT NULL
);
GO

/* ---------------------------------------------------------------------
   2. Clients - registered members and their profile
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Clients (
    ClientID         INT IDENTITY(1,1) PRIMARY KEY,
    FullName         VARCHAR(100) NOT NULL,
    Username         VARCHAR(30)  NOT NULL UNIQUE,
    PasswordHash     VARCHAR(255) NOT NULL,          -- PBKDF2: iterations.salt.hash
    Gender           VARCHAR(10)  NOT NULL CHECK (Gender IN ('Male', 'Female')),
    DateOfBirth      DATE         NOT NULL,
    City             VARCHAR(50)  NOT NULL,
    Phone            VARCHAR(20)  NOT NULL,
    Email            VARCHAR(150) NULL,
    Education        VARCHAR(50)  NULL,
    Profession       VARCHAR(100) NULL,
    MaritalStatus    VARCHAR(20)  NOT NULL DEFAULT 'Never Married'
                     CHECK (MaritalStatus IN ('Never Married', 'Divorced', 'Widowed')),
    About            VARCHAR(500) NULL,
    PackageID        INT          NOT NULL DEFAULT 1,
    PackageStartDate DATE         NULL,
    IsActive         BIT          NOT NULL DEFAULT 1,
    CreatedAt        DATETIME2    NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Clients_Packages FOREIGN KEY (PackageID) REFERENCES dbo.Packages(PackageID),
    CONSTRAINT CK_Clients_Adult CHECK (DateOfBirth <= DATEADD(YEAR, -18, CAST(CreatedAt AS DATE)))
);
GO

/* ---------------------------------------------------------------------
   3. MatchRequests - interest sent from one member to another
   --------------------------------------------------------------------- */
CREATE TABLE dbo.MatchRequests (
    RequestID    INT IDENTITY(1,1) PRIMARY KEY,
    SenderID     INT          NOT NULL,
    ReceiverID   INT          NOT NULL,
    Message      VARCHAR(300) NULL,
    Status       VARCHAR(10)  NOT NULL DEFAULT 'Pending'
                 CHECK (Status IN ('Pending', 'Accepted', 'Rejected')),
    SentAt       DATETIME2    NOT NULL DEFAULT SYSDATETIME(),
    RespondedAt  DATETIME2    NULL,

    CONSTRAINT FK_Requests_Sender   FOREIGN KEY (SenderID)   REFERENCES dbo.Clients(ClientID),
    CONSTRAINT FK_Requests_Receiver FOREIGN KEY (ReceiverID) REFERENCES dbo.Clients(ClientID),
    CONSTRAINT CK_Requests_NotSelf  CHECK (SenderID <> ReceiverID),
    CONSTRAINT UQ_Requests_Pair     UNIQUE (SenderID, ReceiverID)
);
GO

/* ---------------------------------------------------------------------
   4. ContactMessages - "Contact us" messages from members
   --------------------------------------------------------------------- */
CREATE TABLE dbo.ContactMessages (
    MessageID  INT IDENTITY(1,1) PRIMARY KEY,
    ClientID   INT           NOT NULL,
    Subject    VARCHAR(100)  NOT NULL,
    Message    VARCHAR(1000) NOT NULL,
    SentAt     DATETIME2     NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Contact_Clients FOREIGN KEY (ClientID) REFERENCES dbo.Clients(ClientID)
);
GO

/* ---------------------------------------------------------------------
   Indexes for the common searches
   --------------------------------------------------------------------- */
CREATE INDEX IX_Clients_Search   ON dbo.Clients (Gender, City, DateOfBirth);
CREATE INDEX IX_Requests_Receiver ON dbo.MatchRequests (ReceiverID, Status);
CREATE INDEX IX_Requests_Sender   ON dbo.MatchRequests (SenderID, SentAt);
GO

/* ---------------------------------------------------------------------
   Seed data: packages (PackageID 1 = Free is the default)
   --------------------------------------------------------------------- */
INSERT INTO dbo.Packages (PackageName, Price, DurationMonths, MonthlyRequestLimit, Features)
VALUES
('Free',   0,     NULL, 3,    'Create a profile, search members, send 3 requests a month'),
('Silver', 5000,  3,    15,   'Send 15 requests a month for 3 months'),
('Gold',   12000, 6,    NULL, 'Unlimited requests for 6 months and profile highlighted');
GO
