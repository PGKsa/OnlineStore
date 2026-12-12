using System.Data;
using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    public class DatabaseOperation
    {
        // --- Users ---

        public static bool EmailExists(string email)
        {
            const string sql = "SELECT COUNT(1) FROM Users WHERE Email = @Email;";
            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            conn.Open();
            return (int)cmd.ExecuteScalar() > 0;
        }

        public static int RegisterUser(string fullName, string email, string password, string role)
        {
            const string sql = @"
                INSERT INTO Users (FullName, Email, Password, Role)
                VALUES (@FullName, @Email, @Password, @Role);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@Role", role);

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public static (int UserId, string FullName, string Role)? LoginUser(string email, string password)
        {
            // Binary collation makes the password comparison case-sensitive
            const string sql = @"
                SELECT UserId, FullName, Role
                FROM Users
                WHERE Email = @Email AND Password = @Password COLLATE Latin1_General_BIN2;";

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
                return (reader.GetInt32(0), reader.GetString(1), reader.GetString(2));
            return null;
        }

        // --- Books ---

        private static Book ReadBook(SqlDataReader reader, int start = 0) => new Book
        {
            BookId = reader.GetInt32(start),
            Title = reader.GetString(start + 1),
            Price = reader.GetDecimal(start + 2),
            Quantity = reader.GetInt32(start + 3),
            SellerId = reader.GetInt32(start + 4)
        };

        public static List<Book> GetAllBooks()
        {
            const string sql = "SELECT BookId, Title, Price, Quantity, SellerId FROM Books;";
            List<Book> books = new List<Book>();

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
                books.Add(ReadBook(reader));
            return books;
        }

        public static Book? GetBookById(int bookId)
        {
            const string sql = "SELECT BookId, Title, Price, Quantity, SellerId FROM Books WHERE BookId = @BookId;";
            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? ReadBook(reader) : null;
        }

        public static int AddBook(Book book)
        {
            const string sql = @"
                INSERT INTO Books (Title, Price, Quantity, SellerId)
                VALUES (@Title, @Price, @Quantity, @SellerId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Title", book.Title);
            cmd.Parameters.AddWithValue("@Price", book.Price);
            cmd.Parameters.AddWithValue("@Quantity", book.Quantity);
            cmd.Parameters.AddWithValue("@SellerId", book.SellerId);

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public static bool UpdateBook(Book book)
        {
            const string sql = @"
                UPDATE Books
                SET Title = @Title, Price = @Price, Quantity = @Quantity
                WHERE BookId = @BookId AND SellerId = @SellerId;";

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Title", book.Title);
            cmd.Parameters.AddWithValue("@Price", book.Price);
            cmd.Parameters.AddWithValue("@Quantity", book.Quantity);
            cmd.Parameters.AddWithValue("@BookId", book.BookId);
            cmd.Parameters.AddWithValue("@SellerId", book.SellerId);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool DeleteBook(int bookId, int sellerId)
        {
            // Only touch cart rows for a book this seller owns
            const string deleteCartSql = @"
                DELETE FROM CartItems
                WHERE BookId IN (SELECT BookId FROM Books WHERE BookId = @BookId AND SellerId = @SellerId);";
            const string deleteBookSql = "DELETE FROM Books WHERE BookId = @BookId AND SellerId = @SellerId;";

            using SqlConnection conn = Db.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            using (SqlCommand cartCmd = new SqlCommand(deleteCartSql, conn, tx))
            {
                cartCmd.Parameters.AddWithValue("@BookId", bookId);
                cartCmd.Parameters.AddWithValue("@SellerId", sellerId);
                cartCmd.ExecuteNonQuery();
            }

            int affected;
            using (SqlCommand bookCmd = new SqlCommand(deleteBookSql, conn, tx))
            {
                bookCmd.Parameters.AddWithValue("@BookId", bookId);
                bookCmd.Parameters.AddWithValue("@SellerId", sellerId);
                affected = bookCmd.ExecuteNonQuery();
            }

            tx.Commit(); // disposing an uncommitted transaction rolls it back
            return affected > 0;
        }

        // --- CartItems ---

        public static void AddToCart(int buyerId, int bookId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

            const string sql = @"
                IF EXISTS (SELECT 1 FROM CartItems WHERE BuyerId = @BuyerId AND BookId = @BookId)
                    UPDATE CartItems SET Quantity = Quantity + @Quantity
                    WHERE BuyerId = @BuyerId AND BookId = @BookId;
                ELSE
                    INSERT INTO CartItems (BuyerId, BookId, Quantity)
                    VALUES (@BuyerId, @BookId, @Quantity);";

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);
            cmd.Parameters.AddWithValue("@BookId", bookId);
            cmd.Parameters.AddWithValue("@Quantity", quantity);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static List<(int CartItemId, Book Book, int CartQuantity)> GetCartItems(int buyerId)
        {
            const string sql = @"
                SELECT c.CartItemId, c.Quantity, b.BookId, b.Title, b.Price, b.Quantity, b.SellerId
                FROM CartItems c
                JOIN Books b ON c.BookId = b.BookId
                WHERE c.BuyerId = @BuyerId;";

            var items = new List<(int CartItemId, Book Book, int CartQuantity)>();
            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
                items.Add((reader.GetInt32(0), ReadBook(reader, 2), reader.GetInt32(1)));
            return items;
        }

        public static bool RemoveFromCart(int cartItemId, int buyerId)
        {
            const string sql = "DELETE FROM CartItems WHERE CartItemId = @CartItemId AND BuyerId = @BuyerId;";
            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CartItemId", cartItemId);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static void ClearCart(int buyerId)
        {
            const string sql = "DELETE FROM CartItems WHERE BuyerId = @BuyerId;";
            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // Reduces stock and empties the cart. Returns false (and changes nothing) if stock is short.
        public static bool Checkout(int buyerId)
        {
            const string countSql = "SELECT COUNT(DISTINCT BookId) FROM CartItems WHERE BuyerId = @BuyerId;";
            const string stockSql = @"
                UPDATE b SET b.Quantity = b.Quantity - c.Qty
                FROM Books b
                JOIN (SELECT BookId, SUM(Quantity) AS Qty FROM CartItems
                      WHERE BuyerId = @BuyerId GROUP BY BookId) c ON c.BookId = b.BookId
                WHERE b.Quantity >= c.Qty;";
            const string clearSql = "DELETE FROM CartItems WHERE BuyerId = @BuyerId;";

            using SqlConnection conn = Db.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction(IsolationLevel.Serializable);

            SqlCommand Command(string sql)
            {
                var cmd = new SqlCommand(sql, conn, tx);
                cmd.Parameters.AddWithValue("@BuyerId", buyerId);
                return cmd;
            }

            using SqlCommand count = Command(countSql);
            using SqlCommand stock = Command(stockSql);
            using SqlCommand clear = Command(clearSql);

            int expected = (int)count.ExecuteScalar();
            if (expected == 0 || stock.ExecuteNonQuery() != expected)
                return false; // rolled back on dispose

            clear.ExecuteNonQuery();
            tx.Commit();
            return true;
        }
    }

    public class Db
    {
        public static SqlConnection GetConnection()
        {
            //  الاتصال بقاعدة البيانات الخاص بمشروعك
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BookStoreDB;Integrated Security=True";
            return new SqlConnection(connectionString);
        }
    }
}
