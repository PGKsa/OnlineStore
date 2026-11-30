CREATE DATABASE BookStoreDB;
GO
USE BookStoreDB;
GO
CREATE TABLE Users (
  UserId INT IDENTITY PRIMARY KEY,
  FullName NVARCHAR(100) NOT NULL,
  Email NVARCHAR(100) UNIQUE NOT NULL,
  PasswordHash NVARCHAR(200) NOT NULL,
  Role NVARCHAR(10) NOT NULL  -- 'Buyer' أو 'Seller'
);

CREATE TABLE Books (
  BookId INT IDENTITY PRIMARY KEY,
  Title NVARCHAR(150) NOT NULL,
  Price DECIMAL(10,2) NOT NULL,
  SellerId INT NOT NULL REFERENCES Users(UserId)
);

CREATE TABLE CartItems (
  CartItemId INT IDENTITY PRIMARY KEY,
  BuyerId INT NOT NULL REFERENCES Users(UserId),
  BookId INT NOT NULL REFERENCES Books(BookId),
  Quantity INT NOT NULL DEFAULT 1
);


INSERT INTO Users (FullName, Email, PasswordHash, Role)
VALUES (N'Ahmed', 'seller@test.com', '123456', 'Seller');


INSERT INTO Books (Title, Price, SellerId) VALUES (N'Book 1', 45.00, 1);
INSERT INTO Books (Title, Price, SellerId) VALUES
(N'C# Programming', 55.00, 1),
(N'SQL Databases', 60.00, 1),
(N'Windows Forms Guide', 70.50, 1),
(N'Clean Code', 85.00, 1);
