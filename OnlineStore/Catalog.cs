using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OnlineStore
{
    public partial class Catalog : Form
    {
        public Catalog()
        {
            InitializeComponent();
            LoadProducts(); // استدعاء دالة تحميل المنتجات عند فتح الشاشة
        }

        private void LoadProducts()
        {
            catalogListBox.Items.Clear();
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                // عدّل أسماء الأعمدة والجدول لتطابق قاعدة بياناتك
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

        private void addProductButton_Click(object sender, EventArgs e)
        {
            // قراءة رقم الكتاب والكمية (تأكد من أسماء مربعات النص في تصميمك)
            if (!int.TryParse(addProductIdTextBox.Text, out int bookId) || !int.TryParse(addQuantityTextBox.Text, out int qty))
            {
                MessageBox.Show("الرجاء إدخال أرقام صحيحة لرقم الكتاب والكمية");
                return;
            }

            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                string query = "SELECT Title, Price FROM Books WHERE BookId = @id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", bookId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string title = reader["Title"].ToString();
                            decimal price = Convert.ToDecimal(reader["Price"]);
                            decimal subTotal = price * qty;

                            // إضافة الكتاب لقائمة السلة
                            cartListBox.Items.Add($"{bookId} | {title} | Qty: {qty} | ${subTotal}");

                            // تحديث المجموع الكلي (استبدل totalLabel باسم عنصر النص 100.68$ في تصميمك)
                            UpdateTotal(subTotal);
                        }
                        else
                        {
                            MessageBox.Show("رقم الكتاب غير موجود في قاعدة البيانات");
                        }
                    }
                }
            }
        }



        private decimal currentTotal = 0;

        private void UpdateTotal(decimal amount)
        {
            currentTotal += amount;
            // استبدل labelTotal باسم العنصر الذي يعرض 100.68$ في تصميمك
            totalAmount.Text = $"${currentTotal}";
        }

        private void removeProductButton_Click(object sender, EventArgs e)
        {
            // استبدل removeIdTextBox باسم مربع النص الموجود فوق زر remove product في تصميمك

            string idToRemove = removeProductButton.Text.Trim();

            if (string.IsNullOrEmpty(idToRemove))
            {
                MessageBox.Show("أدخل رقم الكتاب (Product ID) المراد حذفه");
                return;
            }

            bool found = false;
            for (int i = cartListBox.Items.Count - 1; i >= 0; i--)
            {
                string itemText = cartListBox.Items[i].ToString();
                // يبحث عن العنصر الذي يبدأ برقم الكتاب المدخل
                if (itemText.StartsWith(idToRemove + " |"))
                {
                    // استخراج السعر لخصمه من المجموع الكلي
                    string[] parts = itemText.Split('|');
                    string pricePart = parts[3].Replace("$", "").Trim();
                    if (decimal.TryParse(pricePart, out decimal itemSubTotal))
                    {
                        UpdateTotal(-itemSubTotal); // خصم السعر من المجموع
                    }

                    cartListBox.Items.RemoveAt(i);
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                MessageBox.Show("هذا الكتاب غير موجود في السلة");
            }


        }

        private void clearCartButton_Click(object sender, EventArgs e)
        {
            cartListBox.Items.Clear(); // مسح جميع العناصر من السلة
            currentTotal = 0; // تصفير العداد
            totalAmount.Text = "$0"; // تحديث النص في الشاشة

        }

        private void purchaseButton_Click(object sender, EventArgs e)
        {
            if (cartListBox.Items.Count == 0)
            {
                MessageBox.Show("السلة فارغة! أضف كتباً أولاً قبل الشراء.");
                return;
            }

            this.Hide(); // إخفاء شاشة المتجر
            SellerCatalog f3 = new SellerCatalog(); // فتح النافذة الثالثة (تأكد أن اسمها Checkout في مشروعك)
            f3.FormClosed += (s, args) => Application.Exit(); // إغلاق البرنامج عند قفلها
            f3.Show();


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



