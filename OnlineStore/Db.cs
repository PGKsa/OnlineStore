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
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }

        public static int RegisterUser(string fullName, string email, string password, string role)
        {
            const string sql = @"
        INSERT INTO Users (FullName, Email, PasswordHash, Role)
        VALUES (@FullName, @Email, @PasswordHash, @Role);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PasswordHash", password);
            cmd.Parameters.AddWithValue("@Role", role);

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public static (int UserId, string FullName, string Role)? LoginUser(string email, string password)
        {
            const string sql = @"
        SELECT UserId, FullName, Role
        FROM Users
        WHERE Email = @Email AND PasswordHash = @PasswordHash;";

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PasswordHash", password);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2)
                );
            }
            return null;
        }

        // --- Books ---


        public static List<Book> GetAllBooks()
        {
            const string sql = "SELECT BookId, Title, Price, Quantity, SellerId FROM Books;";
            List<Book> books = new List<Book>();

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                books.Add(new Book(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetDecimal(2),
                    reader.GetInt32(3),
                    reader.GetInt32(4)
                    ));
            }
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
            if (reader.Read())
            {
                return new Book(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetDecimal(2),
                    reader.GetInt32(3),
                    reader.GetInt32(4)
                    );
            }
            return null;
        }

        public static List<Book> GetBooksBySeller(int sellerId)
        {
            const string sql = @"
        SELECT BookId, Title, Price, Quantity, SellerId
        FROM Books
        WHERE SellerId = @SellerId;";

            List<Book> books = new List<Book>();

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SellerId", sellerId);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                books.Add(new Book(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetDecimal(2),
                    reader.GetInt32(3),
                    reader.GetInt32(4)
                    ));
            }

            return books;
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
            cmd.Parameters.AddWithValue("@Quantity", 0);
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
            const string deleteCartSql = "DELETE FROM CartItems WHERE BookId = @BookId;";
            const string deleteBookSql = "DELETE FROM Books WHERE BookId = @BookId AND SellerId = @SellerId;";

            using SqlConnection conn = Db.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            try
            {
                using (SqlCommand cartCmd = new SqlCommand(deleteCartSql, conn, tx))
                {
                    cartCmd.Parameters.AddWithValue("@BookId", bookId);
                    cartCmd.ExecuteNonQuery();
                }

                int affected;
                using (SqlCommand bookCmd = new SqlCommand(deleteBookSql, conn, tx))
                {
                    bookCmd.Parameters.AddWithValue("@BookId", bookId);
                    bookCmd.Parameters.AddWithValue("@SellerId", sellerId);
                    affected = bookCmd.ExecuteNonQuery();
                }

                tx.Commit();
                return affected > 0;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // --- CartItems ---

        public static void AddToCart(int buyerId, int bookId, int quantity)
        {
            if (quantity <= 0)
            {
                throw new Exception("Quantity must be greater than zero.");
            }
            const string sql = @"
                IF EXISTS (SELECT 1 FROM CartItems WHERE BuyerId = @BuyerId AND BookId = @BookId)
                BEGIN
                    UPDATE CartItems
                    SET Quantity = Quantity + @Quantity
                    WHERE BuyerId = @BuyerId AND BookId = @BookId;
                END
                ELSE
                BEGIN
                    INSERT INTO CartItems (BuyerId, BookId, Quantity)
                    VALUES (@BuyerId, @BookId, @Quantity);
                END";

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
            {
                var book = new Book(
                    reader.GetInt32(2),
                    reader.GetString(3),
                    reader.GetDecimal(4),
                    reader.GetInt32(5),
                    reader.GetInt32(6)
                );

                items.Add((reader.GetInt32(0), book, reader.GetInt32(1)));
            }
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

        public void ClearCart(int buyerId)
        {
            const string sql = "DELETE FROM CartItems WHERE BuyerId = @BuyerId;";
            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);

            conn.Open();
            cmd.ExecuteNonQuery();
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