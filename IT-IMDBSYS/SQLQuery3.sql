-- Drop the old table if it already has auto increment
DROP TABLE Borrowers;

CREATE DATABASE BorrowersDB;
GO

USE BorrowersDB;
GO


-- Recreate it without IDENTITY
CREATE TABLE Borrowers (
    Id INT PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50)
);

select * from Borrowers

delete From Borrowers