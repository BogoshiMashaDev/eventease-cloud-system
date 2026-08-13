CREATE DATABASE EventEaseDB;
GO

USE EventEaseDB;
GO

CREATE TABLE Venue
(
    VenueID INT IDENTITY(1,1) PRIMARY KEY,
    VenueName NVARCHAR(100) NOT NULL,
    Location NVARCHAR(150) NOT NULL,
    Capacity INT NOT NULL CHECK (Capacity > 0),
    ImageUrl NVARCHAR(255) NULL
);
GO

CREATE TABLE Event
(
    EventID INT IDENTITY(1,1) PRIMARY KEY,
    EventName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    ImageUrl NVARCHAR(255) NULL,
    CONSTRAINT CHK_Event_Dates CHECK (EndDate > StartDate)
);
GO

CREATE TABLE Booking
(
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    BookingNumber NVARCHAR(50) NOT NULL UNIQUE,
    BookingDate DATETIME NOT NULL DEFAULT GETDATE(),
    BookingStatus NVARCHAR(30) NOT NULL,
    VenueID INT NOT NULL,
    EventID INT NOT NULL UNIQUE,

    CONSTRAINT FK_Booking_Venue
        FOREIGN KEY (VenueID) REFERENCES Venue(VenueID),

    CONSTRAINT FK_Booking_Event
        FOREIGN KEY (EventID) REFERENCES Event(EventID)
);
GO

CREATE TRIGGER TR_PreventDoubleBooking
ON Booking
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted i
        INNER JOIN Event newEvent ON i.EventID = newEvent.EventID
        INNER JOIN Booking b ON b.VenueID = i.VenueID AND b.BookingID <> i.BookingID
        INNER JOIN Event existingEvent ON b.EventID = existingEvent.EventID
        WHERE newEvent.StartDate < existingEvent.EndDate
          AND newEvent.EndDate > existingEvent.StartDate
    )
    BEGIN
        RAISERROR ('Double booking not allowed for the same venue and overlapping time.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO