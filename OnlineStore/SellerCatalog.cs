
using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    public partial class SellerCatalog : Form
    {
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=BookStoreDB;Trusted_Connection=True;TrustServerCertificate=True;";
        // نص الاتصال بقاعدة البيانات BookStoreDB
        int currentSellerId = 1;

        public SellerCatalog()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            productListBox.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT BookId, Title, Price FROM Books WHERE SellerId = @SellerId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SellerId", currentSellerId);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string bookInfo = $"{reader["BookId"]} | {reader["Title"]} | {reader["Price"]}";
                    productListBox.Items.Add(bookInfo);
                }
            }
        }

        private void ClearFields()
        {
            productTitleTextBox.Clear();
            productDescriptionTextBox.Clear();
            productPriceTextBox.Clear();
            productQuantityTextBox.Clear();
        }

        private void SellerCatalog_Load(object sender, EventArgs e)
        {

        }

        private void newProductButton_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(productTitleTextBox.Text) ||
                string.IsNullOrWhiteSpace(productPriceTextBox.Text) ||
                string.IsNullOrWhiteSpace(productQuantityTextBox.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المنتج والسعر والكمية.");
                return;
            }

            if (!decimal.TryParse(productPriceTextBox.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("يرجى إدخال سعر صحيح.");
                return;
            }

            if (!int.TryParse(productQuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("يرجى إدخال كمية صحيحة.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Books (Title, Price, SellerId, Quantity)
                                 VALUES (@Title, @Price, @SellerId, @Quantity)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Title", productTitleTextBox.Text);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@SellerId", currentSellerId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadBooks();
            ClearFields();

            MessageBox.Show("تمت إضافة المنتج بنجاح!");
        }

        private void updateProductButton_Click_1(object sender, EventArgs e)
        {
            if (productListBox.SelectedItem == null)
            {
                MessageBox.Show("يرجى تحديد منتج من القائمة أولاً لتحديثه.");
                return;
            }

            if (string.IsNullOrWhiteSpace(productTitleTextBox.Text) ||
                !decimal.TryParse(productPriceTextBox.Text, out decimal price) ||
                price <= 0 ||
                !int.TryParse(productQuantityTextBox.Text, out int quantity) ||
                quantity < 0)
            {
                MessageBox.Show("يرجى إدخال بيانات صحيحة للمنتج.");
                return;
            }

            string selectedItem = productListBox.SelectedItem.ToString()!;
            int bookId = int.Parse(selectedItem.Split('|')[0].Trim());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Books
                                 SET Title = @Title, Price = @Price, Quantity = @Quantity
                                 WHERE BookId = @BookId AND SellerId = @SellerId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Title", productTitleTextBox.Text);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@BookId", bookId);
                cmd.Parameters.AddWithValue("@SellerId", currentSellerId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadBooks();
            ClearFields();

            MessageBox.Show("تم تحديث بيانات المنتج بنجاح!");
        }

        private void removeProductButton_Click_1(object sender, EventArgs e)
        {
            if (productListBox.SelectedItem == null)
            {
                MessageBox.Show("يرجى تحديد منتج من القائمة أولاً لحذفه.");
                return;
            }

            string selectedItem = productListBox.SelectedItem.ToString()!;
            int bookId = int.Parse(selectedItem.Split('|')[0].Trim());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string cartQuery = "DELETE FROM CartItems WHERE BookId = @BookId";

                    using (SqlCommand cmd = new SqlCommand(cartQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@BookId", bookId);
                        cmd.ExecuteNonQuery();
                    }

                    string bookQuery = "DELETE FROM Books WHERE BookId = @BookId AND SellerId = @SellerId";

                    using (SqlCommand cmd = new SqlCommand(bookQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@BookId", bookId);
                        cmd.Parameters.AddWithValue("@SellerId", currentSellerId);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            LoadBooks();
            ClearFields();

            MessageBox.Show("تم حذف المنتج من قاعدة البيانات!");
        }

        private void productListBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (productListBox.SelectedItem != null)
            {
                string selectedItem = productListBox.SelectedItem.ToString()!;

                string[] parts = selectedItem.Split('|');

                if (parts.Length == 3)
                {
                    productTitleTextBox.Text = parts[1].Trim();
                    productPriceTextBox.Text = parts[2].Trim();

                    // Load the selected book's quantity
                    string bookIdText = parts[0].Trim();

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT Quantity FROM Books WHERE BookId = @BookId";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@BookId", int.Parse(bookIdText));

                        conn.Open();

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            productQuantityTextBox.Text = result.ToString();
                        }
                    }
                }
            }
        }
    }
}
