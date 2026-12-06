USE BookStoreDB;
GO

INSERT INTO Users (FullName, Email, PasswordHash, Role)
VALUES
  (N'Sara Al-Harbi', N'sara.seller@example.com', N'12345', N'Seller'),
  (N'Omar Al-Ghamdi', N'omar.seller@example.com', N'23456', N'Seller'),
  (N'Lina Mansour', N'lina.buyer@example.com', N'34567', N'Buyer'),
  (N'Tariq Hassan', N'tariq.buyer@example.com', N'45678', N'Buyer');

INSERT INTO Books (Title, Price, Quantity, SellerId)
VALUES
  (N'Clean Code', 120.00, 15, 1),
  (N'Designing Data-Intensive Applications', 165.50, 8, 1),
  (N'The Pragmatic Programmer', 135.00, 12, 2),
  (N'SQL Performance Explained', 95.00, 20, 2);

INSERT INTO CartItems (BuyerId, BookId, Quantity)
VALUES
  (3, 1, 1),
  (3, 3, 2),
  (4, 2, 1);
GO