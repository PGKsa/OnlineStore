using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace OnlineStore
{
    public partial class Login : Form
    {
        private static Login instance;
        public static Form getInstance()
        {
            return instance;
        }

        public Login()
        {
            InitializeComponent();
            instance = this;
            registerLink.TabStop = false;
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            loginButton.Enabled = canLogin();
        }

        private bool canLogin()
        {
            if (emailTextBox.Text == "" || passwordTextBox.Text == "")
                return false;

            return true;
        }

        private void loginButton_Click(object sender, EventArgs e)
        {

            string email = emailTextBox.Text.Trim();
            string pass = passwordTextBox.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("الرجاء إدخال البريد الإلكتروني وكلمة المرور");
                return;
            }

            try
            {

                using SqlConnection con = Db.GetConnection();

                con.Open();
                string query = "SELECT Role FROM Users WHERE Email = @email AND PasswordHash = @pass";

                using SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@email", email);

                cmd.Parameters.AddWithValue("@pass", pass);

                object roleObj = cmd.ExecuteScalar();

                if (roleObj != null)
                {
                    string role = roleObj.ToString();
                    MessageBox.Show("تم تسجيل الدخول بنجاح!");
                    if (role == "Seller")
                    {
                        this.Hide(); // 1. اخفِ نافذة الدخول
                        SellerCatalog f2 = new SellerCatalog(); // 2. جهّز النافذة الثانية
                        f2.FormClosed += (s, args) => Application.Exit(); // 3. أغلق البرنامج إذا قفل المستخدم النافذة من X
                        f2.Show(); // 4. افتح النافذة الثانية
                    }
                    else
                    {
                        this.Hide(); // 1. اخفِ نافذة الدخول
                        Catalog f2 = new Catalog(); // 2. جهّز النافذة الثانية
                        f2.FormClosed += (s, args) => Application.Exit(); // 3. أغلق البرنامج إذا قفل المستخدم النافذة من X
                        f2.Show(); // 4. افتح النافذة الثانية
                    }



                }
                else
                {
                    MessageBox.Show("البريد الإلكتروني أو كلمة المرور غير صحيحة");
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الاتصال: " + ex.Message);
            }

        }

        private void registerLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new Register().Show();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}




