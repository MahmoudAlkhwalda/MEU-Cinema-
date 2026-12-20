/* MEU CINEMA - database script
   Based on the course starter schema (v1.0). Only the database name changed
   and demo data was added at the end.

   How to run: in Visual Studio open this file, connect to (localdb)\MSSQLLocalDB
   and press Execute (Ctrl+Shift+E). It is safe to run more than once.
*/
IF DB_ID(N'MEUCinemaSimpleDB') IS NULL CREATE DATABASE MEUCinemaSimpleDB;
GO
USE MEUCinemaSimpleDB;
GO
IF OBJECT_ID('dbo.Users','U') IS NULL
CREATE TABLE dbo.Users (
  UserId INT IDENTITY(1,1) PRIMARY KEY,
  FullName NVARCHAR(120) NOT NULL,
  Email NVARCHAR(255) NOT NULL UNIQUE,
  PasswordHash NVARCHAR(512) NOT NULL,
  Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Customer','Admin','Staff')),
  CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID('dbo.Movies','U') IS NULL
CREATE TABLE dbo.Movies (
  MovieId INT IDENTITY(1,1) PRIMARY KEY,
  Title NVARCHAR(150) NOT NULL,
  Genre NVARCHAR(80) NOT NULL,
  Description NVARCHAR(MAX) NULL,
  DurationMinutes INT NOT NULL CHECK (DurationMinutes BETWEEN 1 AND 600),
  PosterPath NVARCHAR(500) NULL,
  IsActive BIT NOT NULL DEFAULT 1
);
IF OBJECT_ID('dbo.Halls','U') IS NULL
CREATE TABLE dbo.Halls (
  HallId INT IDENTITY(1,1) PRIMARY KEY,
  HallName NVARCHAR(100) NOT NULL UNIQUE,
  IsActive BIT NOT NULL DEFAULT 1
);
IF OBJECT_ID('dbo.Seats','U') IS NULL
CREATE TABLE dbo.Seats (
  SeatId INT IDENTITY(1,1) PRIMARY KEY,
  HallId INT NOT NULL REFERENCES dbo.Halls(HallId),
  RowLabel NVARCHAR(5) NOT NULL,
  SeatNumber INT NOT NULL CHECK (SeatNumber > 0),
  Category NVARCHAR(20) NOT NULL CHECK (Category IN ('Standard','VIP','Accessible')),
  IsEnabled BIT NOT NULL DEFAULT 1,
  CONSTRAINT UQ_Seat_Hall_Row_Number UNIQUE(HallId,RowLabel,SeatNumber),
  CONSTRAINT UQ_SeatId_HallId UNIQUE(SeatId,HallId)
);
IF OBJECT_ID('dbo.Screenings','U') IS NULL
CREATE TABLE dbo.Screenings (
  ScreeningId INT IDENTITY(1,1) PRIMARY KEY,
  MovieId INT NOT NULL REFERENCES dbo.Movies(MovieId),
  HallId INT NOT NULL REFERENCES dbo.Halls(HallId),
  StartAt DATETIME2 NOT NULL,
  EndAt DATETIME2 NOT NULL,
  BasePrice DECIMAL(10,2) NOT NULL CHECK (BasePrice >= 0),
  IsCancelled BIT NOT NULL DEFAULT 0,
  CONSTRAINT CK_Screenings_Date CHECK (EndAt > StartAt),
  CONSTRAINT UQ_ScreeningId_HallId UNIQUE(ScreeningId,HallId)
);
IF OBJECT_ID('dbo.Bookings','U') IS NULL
CREATE TABLE dbo.Bookings (
  BookingId INT IDENTITY(1,1) PRIMARY KEY,
  BookingCode NVARCHAR(36) NOT NULL UNIQUE,
  UserId INT NOT NULL REFERENCES dbo.Users(UserId),
  ScreeningId INT NOT NULL REFERENCES dbo.Screenings(ScreeningId),
  CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
  TotalAmount DECIMAL(10,2) NOT NULL CHECK (TotalAmount >= 0),
  Status NVARCHAR(20) NOT NULL CHECK(Status IN ('Confirmed','Cancelled')),
  CONSTRAINT UQ_BookingId_ScreeningId UNIQUE(BookingId,ScreeningId)
);
IF OBJECT_ID('dbo.BookingSeats','U') IS NULL
CREATE TABLE dbo.BookingSeats (
  BookingSeatId INT IDENTITY(1,1) PRIMARY KEY,
  BookingId INT NOT NULL REFERENCES dbo.Bookings(BookingId),
  SeatId INT NOT NULL REFERENCES dbo.Seats(SeatId),
  UnitPrice DECIMAL(10,2) NOT NULL CHECK(UnitPrice >= 0),
  CONSTRAINT UQ_Booking_Seat UNIQUE(BookingId,SeatId),
  CONSTRAINT UQ_BookingSeatId_SeatId UNIQUE(BookingSeatId,SeatId)
);
-- One row here = one seat taken for one screening.
-- The PRIMARY KEY (ScreeningId, SeatId) makes it impossible to sell the same seat twice.
IF OBJECT_ID('dbo.SeatAllocations','U') IS NULL
CREATE TABLE dbo.SeatAllocations (
  ScreeningId INT NOT NULL,
  SeatId INT NOT NULL,
  HallId INT NOT NULL,
  BookingSeatId INT NOT NULL UNIQUE,
  CONSTRAINT PK_SeatAllocations PRIMARY KEY(ScreeningId,SeatId),
  CONSTRAINT FK_Allocation_ScreeningHall FOREIGN KEY(ScreeningId, HallId) REFERENCES dbo.Screenings(ScreeningId,HallId),
  CONSTRAINT FK_Allocation_SeatHall FOREIGN KEY(SeatId,HallId) REFERENCES dbo.Seats(SeatId,HallId),
  CONSTRAINT FK_Allocation_BookingSeat FOREIGN KEY(BookingSeatId,SeatId) REFERENCES dbo.BookingSeats(BookingSeatId,SeatId)
);
IF OBJECT_ID('dbo.Payments','U') IS NULL
CREATE TABLE dbo.Payments (
  PaymentId INT IDENTITY(1,1) PRIMARY KEY,
  BookingId INT NOT NULL UNIQUE REFERENCES dbo.Bookings(BookingId),
  Amount DECIMAL(10,2) NOT NULL CHECK(Amount >= 0),
  Method NVARCHAR(30) NOT NULL CHECK(Method IN ('CashSimulation','CardSimulation')),
  Status NVARCHAR(20) NOT NULL CHECK(Status IN ('Paid','Refunded')),
  ProcessedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Screening_Hall_Start' AND object_id = OBJECT_ID('dbo.Screenings'))
    CREATE INDEX IX_Screening_Hall_Start ON dbo.Screenings (HallId,StartAt,EndAt);
GO

/* ================= Demo data (added only the first time) ================= */

-- Demo accounts. Passwords are stored as PBKDF2 hashes, never as plain text.
--   admin@meucinema.com    / Admin@123
--   staff@meucinema.com    / Staff@123
--   customer@meucinema.com / Customer@123
-- WARNING: for local demo only. Do not use these accounts on a real server.
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role) VALUES
 (N'System Admin',  N'admin@meucinema.com',    N'gosk87XwGht6sY4yoa6iSA==:pm/76bqZGfMaYkfIjbiCUEr0sBHmRNY9lPaFsNhHwVk=', 'Admin'),
 (N'Cinema Staff',  N'staff@meucinema.com',    N'f+838fTOqRt0vFCFeXODKg==:FkTYyr2o40Bm7xAMbOemQ5rQ6mNONVPCh/86BHMCTUE=', 'Staff'),
 (N'Demo Customer', N'customer@meucinema.com', N'gV/NMprYzwLF9t9ID9YlVw==:fBy2wpMPhXGfTCYAm4XwF+8Ujg7XdV+aHep6Y7P1Zqg=', 'Customer');

-- Fictional demo movies (no real film titles or posters).
IF NOT EXISTS (SELECT 1 FROM dbo.Movies)
INSERT INTO dbo.Movies (Title, Genre, Description, DurationMinutes) VALUES
 (N'Wadi Echoes',               N'Adventure', N'Two friends cross the desert to find a lost radio station.', 112),
 (N'Midnight at Rainbow Street', N'Comedy',    N'A small cafe in Amman stays open for one very strange night.', 98),
 (N'Orbit Seven',               N'Sci-Fi',    N'A student team builds a satellite that starts sending messages back.', 124),
 (N'The Quiet Engineer',        N'Drama',     N'An engineer must choose between her dream job and her family.', 105);
GO

-- Two halls and their seats. Seats are created with a simple loop: rows A, B, C ...
IF NOT EXISTS (SELECT 1 FROM dbo.Halls)
BEGIN
    INSERT INTO dbo.Halls (HallName) VALUES (N'Hall 1'), (N'Hall 2');

    DECLARE @Hall1 INT = (SELECT HallId FROM dbo.Halls WHERE HallName = N'Hall 1');
    DECLARE @Hall2 INT = (SELECT HallId FROM dbo.Halls WHERE HallName = N'Hall 2');
    DECLARE @Row INT, @Seat INT;

    -- Hall 1: 5 rows x 8 seats. Last row (E) is VIP, seats A1 and A2 are accessible.
    SET @Row = 0;
    WHILE @Row < 5
    BEGIN
        SET @Seat = 1;
        WHILE @Seat <= 8
        BEGIN
            INSERT INTO dbo.Seats (HallId, RowLabel, SeatNumber, Category)
            VALUES (@Hall1, CHAR(65 + @Row), @Seat,
                    CASE WHEN @Row = 4 THEN 'VIP'
                         WHEN @Row = 0 AND @Seat <= 2 THEN 'Accessible'
                         ELSE 'Standard' END);
            SET @Seat = @Seat + 1;
        END
        SET @Row = @Row + 1;
    END

    -- Hall 2: 4 rows x 6 seats. Last two rows (C, D) are VIP.
    SET @Row = 0;
    WHILE @Row < 4
    BEGIN
        SET @Seat = 1;
        WHILE @Seat <= 6
        BEGIN
            INSERT INTO dbo.Seats (HallId, RowLabel, SeatNumber, Category)
            VALUES (@Hall2, CHAR(65 + @Row), @Seat, CASE WHEN @Row >= 2 THEN 'VIP' ELSE 'Standard' END);
            SET @Seat = @Seat + 1;
        END
        SET @Row = @Row + 1;
    END
END
GO

-- Showtimes for the next three days (times are relative to today, so the demo always has future shows).
IF NOT EXISTS (SELECT 1 FROM dbo.Screenings)
BEGIN
    DECLARE @Tomorrow DATETIME2 = CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE) AS DATETIME2);

    INSERT INTO dbo.Screenings (MovieId, HallId, StartAt, EndAt, BasePrice)
    SELECT m.MovieId, h.HallId,
           DATEADD(MINUTE, x.StartMinute, DATEADD(DAY, x.DayNumber, @Tomorrow)),
           DATEADD(MINUTE, x.StartMinute + m.DurationMinutes, DATEADD(DAY, x.DayNumber, @Tomorrow)),
           x.Price
    FROM (VALUES
        (N'Wadi Echoes',                N'Hall 1', 0, 16 * 60,      5.00),
        (N'Orbit Seven',                N'Hall 1', 0, 19 * 60,      6.00),
        (N'Midnight at Rainbow Street', N'Hall 2', 0, 18 * 60,      7.50),
        (N'The Quiet Engineer',         N'Hall 1', 1, 17 * 60,      5.00),
        (N'Midnight at Rainbow Street', N'Hall 1', 1, 20 * 60,      5.00),
        (N'Orbit Seven',                N'Hall 2', 1, 20 * 60 + 30, 7.50),
        (N'Wadi Echoes',                N'Hall 2', 2, 18 * 60,      7.50)
    ) AS x(Title, HallName, DayNumber, StartMinute, Price)
    JOIN dbo.Movies m ON m.Title = x.Title
    JOIN dbo.Halls  h ON h.HallName = x.HallName;
END
GO
