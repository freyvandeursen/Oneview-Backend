#1
-- Issue: 39
CREATE TABLE Versions (
Id int PRIMARY KEY IDENTITY(1,1),
VersionNo int UNIQUE NOT NULL,
IssueID nvarchar(50) NOT NULL,
ReleaseDate datetime2 NOT NULL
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
-- Issue: 71
INSERT INTO Customers (CustomerID, [Name], [Address], PhoneNumber, Email ,VATNumber, DeactivationDate)
VALUES
('ABENA', 'ABENA', 'Egelund 35 6200 Aabenraa', '74311818', 'info@abena.dk ', '25682742', NULL),
('OUH', 'OUH', 'J. B. Winsløws Vej 4, 5000 Odense', '66113333', 'info@ouh.dk', '29190909', NULL),
('OK', 'OK', 'Åhave Parkvej 11, 8260 Viby J', '70102033', 'info@ok.dk', '39170418', NULL );

#4
-- Issue: 109
begin tran
create table [dbo].[Contact] (

Id INT IDENTITY(1,1) PRIMARY KEY,
fk_CustomerId varchar(50) not null,
[Name] nvarchar(255) not null,
[Title] nvarchar(255),
[PhoneNumber] nvarchar(255),
[Email] nvarchar(255),

CONSTRAINT fk_CustomerId_Customers
FOREIGN KEY ([fk_CustomerId]) REFERENCES [dbo].[Customers](CustomerId)
)
commit tran;





