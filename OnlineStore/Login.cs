using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;

namespace OnlineStore
{
    public partial class Login : Form
    {
        private static Login? instance;
        public static Form? getInstance()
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

            var user = DatabaseOperation.LoginUser(email, pass);
            if (user == null)
            {
                MessageBox.Show("كلمة مرور او بريد غير صحيح.");
                return;
            }

            Program.CurrentUser = new Account(user.Value.UserId, user.Value.FullName, email);

            Form form = user.Value.Role == "Seller" ? new SellerCatalog() : new Catalog(user.Value.UserId);
            form.FormClosed += (s, args) => Application.Exit();
            form.Show();
            this.Hide();
        }

        private void registerLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new Register().Show();
        }
    }
}




