-- SQL-скрипт для создания и заполнения условно-постоянных справочников БД IceCreamShopDb
-- СУБД: Microsoft SQL Server (LocalDB)

IF DB_ID(N'IceCreamShopDb') IS NULL
BEGIN
    CREATE DATABASE IceCreamShopDb;
END
GO

USE IceCreamShopDb;
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories (
        CategoryId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(300) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Manufacturers (
        ManufacturerId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Country NVARCHAR(80) NULL,
        Phone NVARCHAR(30) NULL,
        Email NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.IceCreams', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IceCreams (
        IceCreamId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Flavor NVARCHAR(100) NOT NULL,
        CategoryId INT NOT NULL FOREIGN KEY REFERENCES dbo.Categories(CategoryId),
        ManufacturerId INT NOT NULL FOREIGN KEY REFERENCES dbo.Manufacturers(ManufacturerId),
        WeightGrams INT NOT NULL,
        Price DECIMAL(10,2) NOT NULL,
        StockQuantity INT NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
END
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers (
        CustomerId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Phone NVARCHAR(30) NULL,
        Email NVARCHAR(100) NULL,
        LoyaltyCardNumber NVARCHAR(30) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Purchases', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Purchases (
        PurchaseId INT IDENTITY(1,1) PRIMARY KEY,
        ReceiptNumber NVARCHAR(30) NOT NULL,
        PurchaseDate DATETIME2 NOT NULL,
        CustomerId INT NULL FOREIGN KEY REFERENCES dbo.Customers(CustomerId) ON DELETE SET NULL,
        PaymentMethod NVARCHAR(50) NOT NULL,
        TotalAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
        Notes NVARCHAR(300) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.PurchaseItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PurchaseItems (
        PurchaseItemId INT IDENTITY(1,1) PRIMARY KEY,
        PurchaseId INT NOT NULL FOREIGN KEY REFERENCES dbo.Purchases(PurchaseId) ON DELETE CASCADE,
        IceCreamId INT NOT NULL FOREIGN KEY REFERENCES dbo.IceCreams(IceCreamId),
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL,
        LineTotal DECIMAL(10,2) NOT NULL
    );
END
GO
