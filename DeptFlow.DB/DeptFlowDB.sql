
USE master;
GO

IF DB_ID(N'DebtFlow') IS NOT NULL
BEGIN
    ALTER DATABASE [DebtFlow] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [DebtFlow];
END
GO

CREATE DATABASE [DebtFlow];
GO

USE [DebtFlow];
GO

/* =============================================
   1. GeneralInfo
============================================= */

CREATE TABLE dbo.GeneralInfo
(
    GeneralInfoID INT IDENTITY(1,1) NOT NULL,
    Email NVARCHAR(254) NULL,
    Phone NVARCHAR(30) NULL,
    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_GeneralInfo_CreatedAt DEFAULT SYSUTCDATETIME(),

    UpdatedAt DATETIME2(0) NULL,

    CONSTRAINT PK_GeneralInfo
        PRIMARY KEY (GeneralInfoID)
);
GO

/* =============================================
   2. Users
============================================= */

CREATE TABLE dbo.Users
(
    UserID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(150) NOT NULL,
    UserType INT NOT NULL,
    GeneralInfoID INT NOT NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_Users_IsActive DEFAULT 1,

    CONSTRAINT PK_Users
        PRIMARY KEY (UserID),

    CONSTRAINT UQ_Users_GeneralInfoID
        UNIQUE (GeneralInfoID),

    CONSTRAINT CK_Users_UserType
        CHECK (UserType IN (1, 2)),

    CONSTRAINT FK_Users_GeneralInfo
        FOREIGN KEY (GeneralInfoID)
        REFERENCES dbo.GeneralInfo(GeneralInfoID)
);
GO

/* =============================================
   3. Parties
============================================= */

CREATE TABLE dbo.Parties
(
    PartyID INT IDENTITY(1,1) NOT NULL,
    PartyType INT NOT NULL,
    GeneralInfoID INT NOT NULL,

    IsArchived BIT NOT NULL
        CONSTRAINT DF_Parties_IsArchived DEFAULT 0,

    CONSTRAINT PK_Parties
        PRIMARY KEY (PartyID),

    CONSTRAINT UQ_Parties_GeneralInfoID
        UNIQUE (GeneralInfoID),

    CONSTRAINT CK_Parties_PartyType
        CHECK (PartyType IN (1, 2)),

    CONSTRAINT FK_Parties_GeneralInfo
        FOREIGN KEY (GeneralInfoID)
        REFERENCES dbo.GeneralInfo(GeneralInfoID)
);
GO

/* =============================================
   4. Persons
============================================= */

CREATE TABLE dbo.Persons
(
    PersonPartyID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(150) NOT NULL,
    PartyID INT NOT NULL,
    CreatedByUserID INT NOT NULL,

    CONSTRAINT PK_Persons
        PRIMARY KEY (PersonPartyID),

    CONSTRAINT UQ_Persons_PartyID
        UNIQUE (PartyID),

    CONSTRAINT FK_Persons_Parties
        FOREIGN KEY (PartyID)
        REFERENCES dbo.Parties(PartyID),

    CONSTRAINT FK_Persons_CreatedByUser
        FOREIGN KEY (CreatedByUserID)
        REFERENCES dbo.Users(UserID)
);
GO

/* =============================================
   5. Companies
============================================= */

CREATE TABLE dbo.Companies
(
    CompanyPartyID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    PartyID INT NOT NULL,
    CreatedByUserID INT NOT NULL,

    CONSTRAINT PK_Companies
        PRIMARY KEY (CompanyPartyID),

    CONSTRAINT UQ_Companies_PartyID
        UNIQUE (PartyID),

    CONSTRAINT FK_Companies_Parties
        FOREIGN KEY (PartyID)
        REFERENCES dbo.Parties(PartyID),

    CONSTRAINT FK_Companies_CreatedByUser
        FOREIGN KEY (CreatedByUserID)
        REFERENCES dbo.Users(UserID)
);
GO

/* =============================================
   6. DebtStatuses
============================================= */

CREATE TABLE dbo.DebtStatuses
(
    DebtStatusID INT IDENTITY(1,1) NOT NULL,
    StatusType NVARCHAR(50) NOT NULL,

    CONSTRAINT PK_DebtStatuses
        PRIMARY KEY (DebtStatusID),

    CONSTRAINT UQ_DebtStatuses_StatusType
        UNIQUE (StatusType)
);
GO

/* =============================================
   7. Debts
============================================= */

CREATE TABLE dbo.Debts
(
    DebtID INT IDENTITY(1,1) NOT NULL,
    Creditor INT NOT NULL,
    Debtor INT NOT NULL,
    TotalAmount DECIMAL(19,4) NOT NULL,
    CurrencyCode CHAR(3) NOT NULL,

    IsArchived BIT NOT NULL
        CONSTRAINT DF_Debts_IsArchived DEFAULT 0,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Debts_CreatedAt DEFAULT SYSUTCDATETIME(),

    DueDate DATE NULL,
    Notes NVARCHAR(1000) NULL,
    DebtStatusID INT NOT NULL,
    CreatedByUserID INT NOT NULL,

    CONSTRAINT PK_Debts
        PRIMARY KEY (DebtID),

    CONSTRAINT CK_Debts_Creditor_Debtor
        CHECK (Creditor <> Debtor),

    CONSTRAINT CK_Debts_TotalAmount
        CHECK (TotalAmount > 0),

    CONSTRAINT CK_Debts_CurrencyCode
        CHECK (CurrencyCode NOT LIKE '%[^A-Z]%'),

    CONSTRAINT FK_Debts_Creditor
        FOREIGN KEY (Creditor)
        REFERENCES dbo.Parties(PartyID),

    CONSTRAINT FK_Debts_Debtor
        FOREIGN KEY (Debtor)
        REFERENCES dbo.Parties(PartyID),

    CONSTRAINT FK_Debts_DebtStatuses
        FOREIGN KEY (DebtStatusID)
        REFERENCES dbo.DebtStatuses(DebtStatusID),

    CONSTRAINT FK_Debts_CreatedByUser
        FOREIGN KEY (CreatedByUserID)
        REFERENCES dbo.Users(UserID)
);
GO

/* =============================================
   8. DebtStatusHistories
============================================= */

CREATE TABLE dbo.DebtStatusHistories
(
    DebtStatusHistoryID INT IDENTITY(1,1) NOT NULL,
    DebtID INT NOT NULL,
    DebtStatusID INT NOT NULL,

    UpdatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_DebtStatusHistories_UpdatedAt DEFAULT SYSUTCDATETIME(),

    Notes NVARCHAR(1000) NULL,
    CreatedByUserID INT NOT NULL,

    CONSTRAINT PK_DebtStatusHistories
        PRIMARY KEY (DebtStatusHistoryID),

    CONSTRAINT FK_DebtStatusHistories_Debts
        FOREIGN KEY (DebtID)
        REFERENCES dbo.Debts(DebtID),

    CONSTRAINT FK_DebtStatusHistories_DebtStatuses
        FOREIGN KEY (DebtStatusID)
        REFERENCES dbo.DebtStatuses(DebtStatusID),

    CONSTRAINT FK_DebtStatusHistories_CreatedByUser
        FOREIGN KEY (CreatedByUserID)
        REFERENCES dbo.Users(UserID)
);
GO

/* =============================================
   9. Payments
============================================= */

CREATE TABLE dbo.Payments
(
    PaymentID INT IDENTITY(1,1) NOT NULL,
    DebtID INT NOT NULL,
    AmountPaid DECIMAL(19,4) NOT NULL,
    RemainderAmount DECIMAL(19,4) NOT NULL,
    PaymentType INT NOT NULL,
    CurrencyCode CHAR(3) NOT NULL,

    PaymentDate DATETIME2(0) NOT NULL
        CONSTRAINT DF_Payments_PaymentDate DEFAULT SYSUTCDATETIME(),

    PaymentMethod NVARCHAR(40) NULL,
    Notes NVARCHAR(1000) NULL,

    CONSTRAINT PK_Payments
        PRIMARY KEY (PaymentID),

    CONSTRAINT CK_Payments_AmountPaid
        CHECK (AmountPaid > 0),

    CONSTRAINT CK_Payments_RemainderAmount
        CHECK (RemainderAmount >= 0),

    CONSTRAINT CK_Payments_PaymentType
        CHECK (PaymentType IN (1, 2)),

    CONSTRAINT CK_Payments_CurrencyCode
        CHECK (CurrencyCode NOT LIKE '%[^A-Z]%'),

    CONSTRAINT FK_Payments_Debts
        FOREIGN KEY (DebtID)
        REFERENCES dbo.Debts(DebtID)
);
GO

/* =============================================
   Indexes
============================================= */

CREATE NONCLUSTERED INDEX IX_Debts_Creditor
ON dbo.Debts(Creditor);
GO

CREATE NONCLUSTERED INDEX IX_Debts_Debtor
ON dbo.Debts(Debtor);
GO

CREATE NONCLUSTERED INDEX IX_DebtStatusHistories_DebtID
ON dbo.DebtStatusHistories(DebtID);
GO

CREATE NONCLUSTERED INDEX IX_Payments_DebtID
ON dbo.Payments(DebtID);
GO

/* =============================================
   End
============================================= */

PRINT 'DebtFlow database created successfully.';
GO
