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
            this.AcceptButton = loginButton;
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
                MessageBox.Show("الرجاء ادخال البريد الإلكتروني وكلمة المرور.");
                return;
            }

            try
            {
                int userId;
                string role;

                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    string query = @"
                SELECT UserId, Role
                FROM Users
                WHERE Email = @email AND PasswordHash = @pass";

                    using SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pass", pass);

                    using SqlDataReader reader = cmd.ExecuteReader();

                    if (!reader.Read())
                    {
                        MessageBox.Show("كلمة مرور او بريد غير صحيح.");
                        return;
                    }

                    userId = reader.GetInt32(0);
                    role = reader.GetString(1);
                }

                MessageBox.Show("تم تسجيل الدخول!");

                this.Hide();

                if (role == "Seller")
                {
                    SellerCatalog form = new SellerCatalog();
                    form.FormClosed += (s, args) => Application.Exit();
                    form.Show();
                }
                else
                {
                    Catalog form = new Catalog(userId);
                    form.FormClosed += (s, args) => Application.Exit();
                    form.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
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




