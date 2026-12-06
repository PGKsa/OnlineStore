
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace OnlineStore
{
    internal static class DatabaseOperations
    {
        //Users:
        public static void RegisterUser(Account account) {}

        public static Account GetUserById(int userId) {}


        //Books:
        public static List<Book> GetAllBooks() {}

        public static Book GetBookById(int bookId) {}

        public static void AddBook(Book book) {}

        public static void UpdateBook(Book book) {}

        public static void DeleteBook(int bookId) {}

        public static void UpdateBookQuantity(int bookId, int newQuantity) {}

        //Cart:
        public static void AddToCaart(int customerId, int bookId, int quantity) {}

        public static List<Book> GetCartItems(int customerId) {}

        public static void RemoveFromCart(int customerId, int bookId) {}

        public static void ClearCart(int customerId) {}
    }
}