using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
            loginLink.TabStop = false;
            this.AcceptButton = registerButton;
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            registerButton.Enabled = canRegister();
        }

        private bool canRegister()
        {
            if (emailTextBox.Text == "" || passwordTextBox.Text == "" || confirmPasswordTextBox.Text == "")
                return false;

            if (!cutomerRadioButton.Checked && !sellerRadioButton.Checked)
                return false;

            return true;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            new Login().Show();
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            string email = emailTextBox.Text.Trim();

            string pass = passwordTextBox.Text;

            string confirm = confirmPasswordTextBox.Text;

            if (!email.Contains("@"))
            {
                MessageBox.Show("البريد الإلكتروني غير صحيح. الرجاء إدخال بريد إلكتروني صحيح.");
                return;
            }

            if (pass != confirm)
            {
                MessageBox.Show("كلمة المرور غير متطابقة. الرجاء إعادة إدخال كلمة المرور.");
                return;
            }

            if (DatabaseOperation.EmailExists(email))
            {
                MessageBox.Show("البريد الإلكتروني موجود مسبقاً. الرجاء استخدام بريد إلكتروني آخر.");
                return;
            }

            DatabaseOperation.RegisterUser(email.Split("@")[0], email, pass, cutomerRadioButton.Checked ? "Customer" : "Seller");
            MessageBox.Show("تم إنشاء الحساب بنجاح!");
            loginLink_LinkClicked(this, null);
        }


        private void loginLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new Login().Show();
        }

        private void Register_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void radioButtons_CheckedChanged(object sender, EventArgs e)
        {
            registerButton.Enabled = canRegister();
        }
    }


}


