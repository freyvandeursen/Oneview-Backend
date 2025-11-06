#1
-- Issue: 39
CREATE TABLE Versions (
Id int PRIMARY KEY IDENTITY(1,1),
VersionNo int UNIQUE NOT NULL,
IssueID nvarchar(50) NOT NULL,
ReleaseDate datetime2 NOT NULL,
);


#2
-- Issue: 39
CREATE TABLE Customers(
    Id int PRIMARY KEY IDENTITY(1,1),
    CustomerID VARCHAR(50) UNIQUE NOT NULL,
    [Name] VARCHAR(50) not null,
    [Address] VARCHAR(50) not null,
    PhoneNumber VARCHAR(50),
    Email VARCHAR(50),
    VATNumber VARCHAR(50),
    DeactivationDate DATETIME
);

#3
-- Issue: 39
Insert INTO Customers (CustomerID, [Name], [Address], PhoneNumber, Email, VATNumber,DeactivationDate)
values
('CUST001', 'EAAA', 'Soenderh�j 30','123-456-7890','eaa@mail.com','911', NULL);

#4
-- Issue: 39
INSERT INTO Customers (CustomerID, [Name], [Address], PhoneNumber, Email, VATNumber, DeactivationDate)
VALUES
('CUST002', 'Jane Doe', '123 Main Street', '555-123-4567', 'jane.doe@example.com', '912', NULL);
