-- MS SQL Server Schema & Seed Data for StoreProductManagement
CREATE DATABASE StoreDb;
GO

USE StoreDb;
GO

CREATE TABLE dbo.Category (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Category_Name UNIQUE,
    Status TINYINT NULL CONSTRAINT DF_Category_Status DEFAULT (1),
    CreatedDate DATE NULL CONSTRAINT DF_Category_CreatedDate DEFAULT (GETDATE()),
    Image VARCHAR(100) NULL,
    Description NVARCHAR(350) NULL
);
GO

CREATE TABLE dbo.Product (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Product_Name UNIQUE,
    Price FLOAT NOT NULL,
    SalePrice FLOAT NULL CONSTRAINT DF_Product_SalePrice DEFAULT (0),
    Status TINYINT NULL CONSTRAINT DF_Product_Status DEFAULT (1),
    CategoryId INT NOT NULL CONSTRAINT FK_Product_Category REFERENCES dbo.Category(Id),
    CreatedDate DATE NULL CONSTRAINT DF_Product_CreatedDate DEFAULT (GETDATE()),
    Image VARCHAR(100) NULL,
    Description NVARCHAR(350) NULL
);
GO

INSERT INTO dbo.Category (Name, Status, Description)
VALUES
    (N'Electronics', 1, N'Laptops, keyboards, and accessories'),
    (N'Books', 1, N'Software engineering and computer science books'),
    (N'Office Supplies', 1, N'Desk essentials and accessories');

INSERT INTO dbo.Product (Name, Price, SalePrice, Status, CategoryId, Description)
VALUES
    (N'Mechanical Keyboard RGB', 1850000, 1590000, 1, 1, N'Tactile mechanical keyboard with aluminum frame'),
    (N'Clean Architecture in .NET', 450000, 390000, 1, 2, N'Practical guide to modular ASP.NET Core systems'),
    (N'Ergonomic Wireless Mouse', 790000, 690000, 1, 1, N'Dual-mode Bluetooth and 2.4GHz mouse');
GO
