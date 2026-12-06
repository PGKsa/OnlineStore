using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    public partial class SellerCatalog : Form
    {
        // نص الاتصال بقاعدة البيانات BookStoreDB
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=BookStoreDB;Trusted_Connection=True;TrustServerCertificate=True;";
        // رقم البائع الافتراضي (يمكنك تمريره من صفحة Login لاحقاً)
        int currentSellerId = 1;

        public SellerCatalog()
        {
            InitializeComponent();
            LoadBooks(); // تحميل الكتب من قاعدة البيانات فور فتح الواجهة
        }
        List<string> products = new List<string>();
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
            productIdTextBox.Clear();
            productTitleTextBox.Clear();
            productDescriptionTextBox.Clear();
            productPriceTextBox.Clear();
            productQuantityTextBox.Clear();
        }

        

        

           
       
       

        private void SellerCatalog_Load(object sender, EventArgs e)
        {

        }

        private void productIdTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void newProductButton_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(productTitleTextBox.Text) || string.IsNullOrWhiteSpace(productPriceTextBox.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المنتج والسعر.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Books (Title, Price, SellerId) VALUES (@Title, @Price, @SellerId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Title", productTitleTextBox.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(productPriceTextBox.Text));
                cmd.Parameters.AddWithValue("@SellerId", currentSellerId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadBooks();
            ClearFields();
            MessageBox.Show("تمت إضافة المنتج إلى قاعدة البيانات بنجاح!");
        }

        private void updateProductButton_Click_1(object sender, EventArgs e)
        {
            int selectedIndex = productListBox.SelectedIndex;

            if (string.IsNullOrWhiteSpace(productIdTextBox.Text))
            {
                MessageBox.Show("يرجى تحديد منتج من القائمة أولاً لتحديثه.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Books SET Title = @Title, Price = @Price WHERE BookId = @BookId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Title", productTitleTextBox.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(productPriceTextBox.Text));
                cmd.Parameters.AddWithValue("@BookId", int.Parse(productIdTextBox.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadBooks();
            ClearFields();
            MessageBox.Show("تم تحديث بيانات المنتج بنجاح!");
        }

        private void removeProductButton_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(productIdTextBox.Text))
            {
                MessageBox.Show("يرجى تحديد منتج من القائمة أولاً لحذفه.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Books WHERE BookId = @BookId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookId", int.Parse(productIdTextBox.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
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
                string[] parts = selectedItem.Split(new string[] { " | " }, StringSplitOptions.None);

                if (parts.Length == 3)
                {
                    productIdTextBox.Text = parts[0];
                    productTitleTextBox.Text = parts[1];
                    productPriceTextBox.Text = parts[2];
                }
            }
        }
    }
}










