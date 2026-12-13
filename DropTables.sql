IF DB_ID(N'BookStoreDB') IS NOT NULL
BEGIN
    USE BookStoreDB;

    IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NOT NULL
        DROP TABLE OrderItems;

    IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL
        DROP TABLE Orders;

    IF OBJECT_ID(N'dbo.CartItems', N'U') IS NOT NULL
        DROP TABLE CartItems;

    IF OBJECT_ID(N'dbo.Books', N'U') IS NOT NULL
        DROP TABLE Books;

    IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL
        DROP TABLE Users;
END
GO
