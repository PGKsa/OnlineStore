namespace OnlineStore
{
    public partial class Catalog : Form
    {
        private readonly int currentBuyerId;

        public Catalog(int buyerId)
        {
            InitializeComponent();
            currentBuyerId = buyerId;
            LoadProducts(); // استدعاء دالة تحميل المنتجات عند فتح الشاشة
            LoadCart();
        }

        private void LoadProducts()
        {
            catalogListBox.Items.Clear();
            foreach (Book book in DatabaseOperation.GetAllBooks())
                catalogListBox.Items.Add($"{book.BookId} - {book.Title} - ${book.Price} (In stock: {book.Quantity})");
        }

        private void LoadCart()
        {
            cartListBox.Items.Clear();
            decimal total = 0;
            foreach (var item in DatabaseOperation.GetCartItems(currentBuyerId))
            {
                decimal subTotal = item.Book.Price * item.CartQuantity;
                cartListBox.Items.Add($"{item.Book.BookId} | {item.Book.Title} | Qty: {item.CartQuantity} | ${subTotal}");
                total += subTotal;
            }
            totalAmount.Text = $"${total}";
        }

        private void addProductButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(addProductIdTextBox.Text, out int bookId) ||
                !int.TryParse(addQuantityTextBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("الرجاء إدخال أرقام صحيحة لرقم الكتاب والكمية");
                return;
            }

            Book? book = DatabaseOperation.GetBookById(bookId);
            if (book == null)
            {
                MessageBox.Show("رقم الكتاب غير موجود في قاعدة البيانات");
                return;
            }

            int inCart = DatabaseOperation.GetCartItems(currentBuyerId)
                .Where(i => i.Book.BookId == bookId)
                .Sum(i => i.CartQuantity);

            if (qty > book.Quantity - inCart)
            {
                MessageBox.Show("الكمية المطلوبة غير متوفرة في المخزون.");
                return;
            }

            DatabaseOperation.AddToCart(currentBuyerId, bookId, qty);
            LoadCart();
        }

        private void removeProductButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(removeProductTextBox.Text, out int bookId))
            {
                MessageBox.Show("أدخل رقم الكتاب المراد حذفه");
                return;
            }

            var matches = DatabaseOperation.GetCartItems(currentBuyerId)
                .Where(i => i.Book.BookId == bookId)
                .ToList();

            if (matches.Count == 0)
            {
                MessageBox.Show("هذا الكتاب غير موجود في السلة");
                return;
            }

            foreach (var item in matches)
                DatabaseOperation.RemoveFromCart(item.CartItemId, currentBuyerId);
            LoadCart();
        }

        private void clearCartButton_Click(object sender, EventArgs e)
        {
            DatabaseOperation.ClearCart(currentBuyerId);
            LoadCart();
        }

        private void purchaseButton_Click(object sender, EventArgs e)
        {
            if (cartListBox.Items.Count == 0)
            {
                MessageBox.Show("السلة فارغة! أضف كتباً أولاً قبل الشراء.");
                return;
            }

            bool done = DatabaseOperation.Checkout(currentBuyerId);
            LoadProducts();
            LoadCart();
            MessageBox.Show(done ? "تمت عملية الشراء بنجاح!" : "الكمية المطلوبة لم تعد متوفرة. الرجاء تعديل السلة.");
        }

        private void Catalog_Load(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void removeProductTextBox_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
