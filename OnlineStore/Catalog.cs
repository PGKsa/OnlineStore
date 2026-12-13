using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OnlineStore
{
    public partial class Catalog : Form
    {
        private readonly int currentBuyerId;
        private readonly List<CartLine> cart = new();

        public Catalog(int buyerId)
        {
            InitializeComponent();
            currentBuyerId = buyerId;
            LoadProducts(); // استدعاء دالة تحميل المنتجات عند فتح الشاشة
        }

        private void LoadProducts()
        {
            catalogListBox.Items.Clear();
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                string query = "SELECT BookId, Title, Price FROM Books";
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string item = $"{reader["BookId"]} - {reader["Title"]} - ${reader["Price"]}";
                        catalogListBox.Items.Add(item);
                    }
                }
            }
        }

        // cartListBox is only a view of the cart list.
        private void RefreshCart()
        {
            cartListBox.Items.Clear();
            foreach (CartLine line in cart)
                cartListBox.Items.Add(line.ToString());

            totalAmount.Text = $"${cart.Sum(l => l.Subtotal)}";
        }

        private void addProductButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(addProductIdTextBox.Text, out int bookId) ||
                !int.TryParse(addQuantityTextBox.Text, out int qty))
            {
                MessageBox.Show("الرجاء إدخال أرقام صحيحة لرقم الكتاب والكمية");
                return;
            }

            if (qty <= 0)
            {
                MessageBox.Show("الكمية يجب أن تكون أكبر من صفر");
                return;
            }

            Book? book = DatabaseOperation.GetBookById(bookId);
            if (book == null)
            {
                MessageBox.Show("رقم الكتاب غير موجود في قاعدة البيانات");
                return;
            }

            CartLine? line = cart.Find(l => l.BookId == bookId);
            if (line == null)
            {
                cart.Add(new CartLine { BookId = bookId, Title = book.Title, Quantity = qty, UnitPrice = book.Price });
            }
            else
            {
                if (qty > int.MaxValue - line.Quantity)
                {
                    MessageBox.Show("الكمية كبيرة جداً");
                    return;
                }
                line.Quantity += qty;
                line.UnitPrice = book.Price;
            }

            RefreshCart();
        }

        private void removeProductButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(removeProductTextBox.Text.Trim(), out int bookId))
            {
                MessageBox.Show("أدخل رقم الكتاب المراد حذفه");
                return;
            }

            if (cart.RemoveAll(l => l.BookId == bookId) == 0)
            {
                MessageBox.Show("هذا الكتاب غير موجود في السلة");
                return;
            }

            RefreshCart();
        }

        private void clearCartButton_Click(object sender, EventArgs e)
        {
            cart.Clear();
            RefreshCart();
        }

        private void purchaseButton_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("السلة فارغة! أضف كتباً أولاً قبل الشراء.");
                return;
            }

            using var checkout = new Checkout(currentBuyerId, Program.CurrentUser?.AccountName ?? "", cart);
            if (checkout.ShowDialog(this) != DialogResult.OK)
                return;

            MessageBox.Show($"تم تأكيد طلبك بنجاح!\nرقم الطلب: {checkout.OrderId}\nالإجمالي: ${checkout.OrderTotal}");
            cart.Clear();
            RefreshCart();
            LoadProducts();
        }

        private void Catalog_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void removeProductTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
