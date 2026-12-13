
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

            if (Program.CurrentUser == null)
            {
                MessageBox.Show("الرجاء تسجيل الدخول كبائع لعرض المنتجات.");
                return;
            }

            var list = DatabaseOperation.GetBooksBySeller(Program.CurrentUser.AccountId);

            foreach (Book book in list)
                productListBox.Items.Add($"{book.BookId} | {book.Title} | {book.Price}");
        }

        private void ClearFields()
        {
            productTitleTextBox.Clear();
            productPriceTextBox.Clear();
            productQuantityTextBox.Clear();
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

            string bookTitle = productTitleTextBox.Text;
            int bookPrice;
            int bookQuantity;
            if (string.IsNullOrWhiteSpace(bookTitle) ||
                !int.TryParse(productPriceTextBox.Text, out bookPrice) ||
                !int.TryParse(productQuantityTextBox.Text, out bookQuantity))
            {
                MessageBox.Show("يرجى إدخال اسم المنتج والسعر والكمية بشكل صحيح.");
                return;
            }

            Book book = new Book(
                -1, // سيتم تعيينه تلقائيًا بواسطة قاعدة البيانات
                productTitleTextBox.Text,
                bookPrice,
                currentSellerId,
                bookQuantity);
           
            DatabaseOperation.AddBook(book);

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

            DatabaseOperation.UpdateBook(new Book(bookId, productTitleTextBox.Text, price, currentSellerId, quantity));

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

            if (!DatabaseOperation.DeleteBook(bookId, currentSellerId))
            {
                MessageBox.Show("فشل في حذف المنتج. تأكد من أنك البائع لهذا المنتج.");
                return;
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
