namespace OnlineStore
{
    public partial class SellerCatalog : Form
    {
        private int CurrentSellerId => Program.CurrentUser!.AccountId;

        public SellerCatalog()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            productListBox.Items.Clear();
            foreach (Book book in DatabaseOperation.GetAllBooks())
            {
                if (book.SellerId == CurrentSellerId)
                    productListBox.Items.Add(book);
            }
        }

        private void ClearFields()
        {
            productTitleTextBox.Clear();
            productPriceTextBox.Clear();
            productQuantityTextBox.Clear();
        }

        // Validates the input fields; returns null (after telling the user) if they are invalid
        private Book? ReadFields()
        {
            string title = productTitleTextBox.Text.Trim();
            if (title.Length == 0 || title.Length > 150)
            {
                MessageBox.Show("يرجى إدخال اسم المنتج (150 حرفاً كحد أقصى).");
                return null;
            }

            if (!decimal.TryParse(productPriceTextBox.Text, out decimal price) || price <= 0 || price > 99999999.99m)
            {
                MessageBox.Show("يرجى إدخال سعر صحيح.");
                return null;
            }

            if (!int.TryParse(productQuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("يرجى إدخال كمية صحيحة.");
                return null;
            }

            return new Book { Title = title, Price = price, Quantity = quantity, SellerId = CurrentSellerId };
        }

        private void newProductButton_Click_1(object sender, EventArgs e)
        {
            Book? book = ReadFields();
            if (book == null) return;

            DatabaseOperation.AddBook(book);
            LoadBooks();
            ClearFields();
            MessageBox.Show("تمت إضافة المنتج بنجاح!");
        }

        private void updateProductButton_Click_1(object sender, EventArgs e)
        {
            if (productListBox.SelectedItem is not Book selected)
            {
                MessageBox.Show("يرجى تحديد منتج من القائمة أولاً لتحديثه.");
                return;
            }

            Book? book = ReadFields();
            if (book == null) return;
            book.BookId = selected.BookId;

            bool updated = DatabaseOperation.UpdateBook(book);
            LoadBooks();
            ClearFields();
            MessageBox.Show(updated ? "تم تحديث بيانات المنتج بنجاح!" : "تعذر تحديث المنتج.");
        }

        private void removeProductButton_Click_1(object sender, EventArgs e)
        {
            if (productListBox.SelectedItem is not Book selected)
            {
                MessageBox.Show("يرجى تحديد منتج من القائمة أولاً لحذفه.");
                return;
            }

            bool deleted = DatabaseOperation.DeleteBook(selected.BookId, CurrentSellerId);
            LoadBooks();
            ClearFields();
            MessageBox.Show(deleted ? "تم حذف المنتج من قاعدة البيانات!" : "تعذر حذف المنتج.");
        }

        private void productListBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (productListBox.SelectedItem is not Book book) return;

            productTitleTextBox.Text = book.Title;
            productPriceTextBox.Text = book.Price.ToString();
            productQuantityTextBox.Text = book.Quantity.ToString();
        }
    }
}
