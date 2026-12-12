IF DB_ID(N'BookStoreDB') IS NULL
BEGIN
    CREATE DATABASE BookStoreDB;
END
GO

USE BookStoreDB;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE Users (
        UserId INT IDENTITY PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) UNIQUE NOT NULL,
        Password NVARCHAR(200) NOT NULL,
        Role NVARCHAR(10) NOT NULL -- 'Buyer' or 'Seller'
    );
END
GO

-- Upgrade older databases: the code expects the column to be called Password.
IF COL_LENGTH(N'dbo.Users', N'PasswordHash') IS NOT NULL
   AND COL_LENGTH(N'dbo.Users', N'Password') IS NULL
BEGIN
    EXEC sp_rename N'dbo.Users.PasswordHash', N'Password', N'COLUMN';
END
GO

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE Books (
        BookId INT IDENTITY PRIMARY KEY,
        Title NVARCHAR(150) NOT NULL,
        Price DECIMAL(10,2) NOT NULL,
        Quantity INT NOT NULL,
        SellerId INT NOT NULL REFERENCES Users(UserId)
    );
END
GO

IF OBJECT_ID(N'dbo.CartItems', N'U') IS NULL
BEGIN
    CREATE TABLE CartItems (
        CartItemId INT IDENTITY PRIMARY KEY,
        BuyerId INT NOT NULL REFERENCES Users(UserId),
        BookId INT NOT NULL REFERENCES Books(BookId),
        Quantity INT NOT NULL DEFAULT 1
    );
END
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE Orders (
        OrderId INT IDENTITY PRIMARY KEY,
        BuyerId INT NOT NULL REFERENCES Users(UserId),
        FullName NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(10) NOT NULL,
        City NVARCHAR(100) NOT NULL,
        Address NVARCHAR(250) NOT NULL,
        PaymentMethod NVARCHAR(30) NOT NULL,
        Notes NVARCHAR(500) NULL,
        Total DECIMAL(12,2) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END
GO

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE OrderItems (
        OrderItemId INT IDENTITY PRIMARY KEY,
        OrderId INT NOT NULL REFERENCES Orders(OrderId),
        BookId INT NULL REFERENCES Books(BookId) ON DELETE SET NULL,
        Title NVARCHAR(150) NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL
    );
END
GO
