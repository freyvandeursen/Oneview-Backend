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
-- Issue: 93
BEGIN TRAN
DECLARE @UqKey SYSNAME;
DECLARE @Sql NVARCHAR(500);

-- Find UNIQUE constraint
SELECT @UqKey = name
FROM sys.key_constraints
WHERE parent_object_id = OBJECT_ID('dbo.Customers')
  AND type = 'UQ';

-- If constraint if found then do changes
IF @UqKey IS NOT NULL
    BEGIN
        SET @Sql = N'ALTER TABLE [dbo].[Customers] DROP CONSTRAINT [' + @UqKey + N'];';
        EXEC(@Sql);
        ALTER TABLE [dbo].[Customers]
        ALTER COLUMN [CustomerID] NVARCHAR(255) NULL;

        ALTER TABLE [dbo].[Customers]
        ALTER COLUMN [Name] NVARCHAR(255) NOT NULL;

        ALTER TABLE [dbo].[Customers]
        ALTER COLUMN [Address] NVARCHAR(255) NOT NULL;

        ALTER TABLE [dbo].[Customers]
        ALTER COLUMN [PhoneNumber] NVARCHAR(255) NULL;

        ALTER TABLE [dbo].[Customers]
        ALTER COLUMN [Email] NVARCHAR(255) NULL;

        ALTER TABLE [dbo].[Customers]
        ALTER COLUMN [VATNumber] NVARCHAR(255) NULL;

        ALTER TABLE [dbo].[Customers]
        ALTER COLUMN [DeactivationDate] DATETIME NULL;

        ALTER TABLE [dbo].[Customers]
        ADD CONSTRAINT [UQ_Customers_CustomerID] UNIQUE NONCLUSTERED ([CustomerID]);
        PRINT 'Changes has been done'
    END
ELSE
    BEGIN
        PRINT 'Changes could not be done — UNIQUE constraint not found.';
        ROLLBACK TRAN;
        RAISERROR('UNIQUE constraint not found — migration aborted.', 16, 1);
        RETURN;
    END
COMMIT TRAN;

#5
-- Issue: 109
begin tran
create table [dbo].[Contact] (

Id INT IDENTITY(1,1) PRIMARY KEY,
fk_CustomerId nvarchar(255) not null,
[Name] nvarchar(255) not null,
[Title] nvarchar(255),
[PhoneNumber] nvarchar(255),
[Email] nvarchar(255),

CONSTRAINT fk_CustomerId_Customers
FOREIGN KEY ([fk_CustomerId]) REFERENCES [dbo].[Customers](CustomerId)
)
commit tran;

#6
-- Issue: 93
BEGIN TRAN
    CREATE TABLE [dbo].[ContextType] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [TypeName] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(255) NULL
    );
COMMIT TRAN;

#7
-- Issue: 93
BEGIN TRAN
    CREATE TABLE [dbo].[Context] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [fk_CustomerId] INT NULL,
    [fk_ContextTypeId] INT NOT NULL,
    [Name] NVARCHAR(255) NOT NULL,
    [ReferenceLink] NVARCHAR(MAX) NULL,
    [CreatedAt] DATETIME2 NOT NULL CONSTRAINT DF_Context_CreatedAt DEFAULT(GETDATE()),
    [LastUpdated] DATETIME2 NOT NULL CONSTRAINT DF_Context_LastUpdated DEFAULT(GETDATE()),

    CONSTRAINT FK_Context_Customer
        FOREIGN KEY ([fk_CustomerId]) REFERENCES [dbo].[Customers]([Id]),

    CONSTRAINT FK_Context_ContextType
        FOREIGN KEY ([fk_ContextTypeId]) REFERENCES [dbo].[ContextType]([Id])
    );
COMMIT TRAN;

#8
-- Issue: 93
BEGIN TRAN
    CREATE TABLE [dbo].[ContextDataType] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(255) NULL
    );

    CREATE TABLE [dbo].[ContextData] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [fk_ContextId] INT NOT NULL,
    [fk_ContextDataTypeId] INT NOT NULL,
    [KeyName] NVARCHAR(255) NOT NULL,
    [Value] NVARCHAR(MAX) NULL,

    CONSTRAINT FK_ContextData_Context
        FOREIGN KEY ([fk_ContextId]) REFERENCES [dbo].[Context]([Id]),

    CONSTRAINT FK_ContextData_Type
        FOREIGN KEY ([fk_ContextDataTypeId]) REFERENCES [dbo].[ContextDataType]([Id])
    );
COMMIT TRAN;

#9
-- Issue: 93
BEGIN TRAN
ALTER TABLE [dbo].[ContextType]
ADD CONSTRAINT UQ_ContextType_TypeName UNIQUE (TypeName);
COMMIT TRAN;

BEGIN TRAN
ALTER TABLE [dbo].[ContextDataType]
ADD CONSTRAINT UQ_ContextDataType_Name UNIQUE (Name);
COMMIT TRAN;

INSERT INTO ContextType (TypeName, Description) VALUES
('File', 'Represents a file reference and its metadata'),
('FreshdeskTicket', 'Represents a Freshdesk ticket reference or ticket metadata'),
('KeeperCredential', 'Represents a reference to a Keeper credential or stored secret');

INSERT INTO ContextDataType (Name, Description) VALUES
('FileSize', 'Size of the file in bytes'),
('LastModified', 'Timestamp of last modification'),
('FileExtension', 'The file extension, e.g., pdf, xml, txt, png, etc.');