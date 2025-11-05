#1
-- Issue: 39
CREATE TABLE Customers(
    Id int PRIMARY KEY IDENTITY(1,1),
    CustomerID VARCHAR(50) not null,
    [Name] VARCHAR(50) not null,
    [Address] VARCHAR(50) not null,
    PhoneNumber VARCHAR(50),
    Email VARCHAR(50),
    VATNumber VARCHAR(50),
    DeactivationDate DATETIME
);

#2
-- Issue: 39
Insert INTO Customers (CustomerID, [Name], [Address], PhoneNumber, Email, VATNumber,DeactivationDate)
values
('CUST001', 'EAAA', 'Soenderhøj 30','123-456-7890','eaa@mail.com','911', NULL);



#3
-- Issue: 39
INSERT INTO Customers (CustomerID, [Name], [Address], PhoneNumber, Email, VATNumber, DeactivationDate)
VALUES
('CUST002', 'Jane Doe', '123 Main Street', '555-123-4567', 'jane.doe@example.com', '912', NULL);


#4
-- Issue: 39
DELETE FROM Customers where CustomerID = 'CUST002';

#5
-- Issue: 37
DROP TABLE Customers;

#6
-- Issue: 37
BEGIN TRAN
CREATE TABLE Customers(
    Id int PRIMARY KEY IDENTITY(1,1),
    CustomerID VARCHAR(50) UNIQUE,
    [Name] VARCHAR(50) not null,
    [Address] VARCHAR(50) not null,
    PhoneNumber VARCHAR(50),
    Email VARCHAR(50),
    VATNumber VARCHAR(50),
    DeactivationDate DATETIME
);

    Insert INTO Customers (CustomerID, [Name], [Address], PhoneNumber, Email, VATNumber,DeactivationDate)
    values
    ('CUST001', 'EAAA', 'Soenderhøj 30','123-456-7890','eaa@mail.com','911', NULL);

    INSERT INTO Customers (CustomerID, [Name], [Address], PhoneNumber, Email, VATNumber, DeactivationDate)
    VALUES
    ('CUST002', 'Jane Doe', '123 Main Street', '555-123-4567', 'jane.doe@example.com', '912', NULL);
COMMIT TRAN;