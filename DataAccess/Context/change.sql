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
    ('CUST001', 'EAAA', 'Soenderh�j 30','123-456-7890','eaa@mail.com','911', NULL);

    INSERT INTO Customers (CustomerID, [Name], [Address], PhoneNumber, Email, VATNumber, DeactivationDate)
    VALUES
    ('CUST002', 'Jane Doe', '123 Main Street', '555-123-4567', 'jane.doe@example.com', '912', NULL);
COMMIT TRAN;


#7
-- Issue: 29
DROP TABLE Customers; 





#8
-- Issue 29;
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

#9
-- Issue 29;
DELETE FROM Customers where CustomerID = 'CUST001';
DELETE FROM Customers where CustomerID = 'CUST002';


#10
-- Issue 29;
INSERT INTO Customers (CustomerID, [Name], [Address], PhoneNumber, Email ,VATNumber, DeactivationDate)
VALUES
('CUST001', 'EAAA', 'Soenderh�j 30', '123-456-7890', 'eaa@mail.com', '911', NULL),
('CUST002', 'Jane Doe', '123 Main Street', '555-123-4567', 'jane.doe@example.com', '912', NULL),
('CUST003', 'Region Hovedstaden', 'Kongens V�nge 2', '333-222-111', 'regionh@example.com', '913', NULL),
('CUST004', 'Banedanmark', 'Carsten Niebuhrs Gade 43', '213-321-222', 'baned@example.com', '914', NULL),
('CUST005', 'Danfoss', 'Hauser Plads 1', '423-543-333', 'danfoss@example.com', '915', NULL),
('CUST006', 'ITRelation', 'Skandeborgvej 21', '542-213-213', 'itr@example.com', '916', NULL),
('CUST007', 'Itrm8', 's�ndervangen 43', '912-543-675', 'it8@example.com', '917', NULL),
('CUST008', 'Novo Nordisk', 'Novo All� 1, Bagsv�rd', '444-111-222', 'novo@example.com', '918', NULL),
('CUST009', 'Vestas Wind Systems', 'Hedeager 42, Aarhus N', '555-333-444', 'vestas@example.com', '919', NULL),
('CUST010', 'COWI A/S', 'Parallelvej 2, Kongens Lyngby', '666-444-555', 'cowi@example.com', '920', NULL),
('CUST011', 'Ramb�ll Group', 'Hannemanns All� 53, K�benhavn S', '777-555-666', 'ramboll@example.com', '921', NULL),
('CUST012', 'Netcompany', 'Vestergade 4, K�benhavn K', '888-666-777', 'netco@example.com', '922', NULL),
('CUST013', 'Energinet', 'Tonne Kj�rsvej 65, Fredericia', '999-777-888', 'energinet@example.com', '923', NULL),
('CUST014', 'Region Midtjylland', 'Skottenborg 26, Viborg', '111-888-999', 'regionm@example.com', '924', NULL),
('CUST016', 'FLSmidth', 'Vigerslev All� 77, Valby', '333-111-444', 'fls@example.com', '926', NULL),
('CUST017', 'EG A/S', 'Lautrupsgade 9, Ballerup', '444-222-555', 'eg@example.com', '927', NULL),
('CUST018', 'NIRAS A/S', 'Sortemosevej 19, Aller�d', '555-333-666', 'niras@example.com', '928', NULL),
('CUST019', 'ATP', 'Kongens V�nge 8, Hiller�d', '666-444-777', 'atp@example.com', '929', NULL),
('CUST020', 'SDU', 'Campusvej 55, Odense M', '777-555-888', 'sdu@example.com', '930', NULL),
('CUST021', 'Region Sj�lland', 'All�en 15, Sor�', '999-777-000', 'regionsj@example.com', '932', NULL);
COMMIT TRAN;





