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

            return cutomerRadioButton.Checked || sellerRadioButton.Checked;
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            string email = emailTextBox.Text.Trim();
            string pass = passwordTextBox.Text;

            if (email.IndexOf('@') <= 0 || email.Length > 100)
            {
                MessageBox.Show("البريد الإلكتروني غير صحيح. الرجاء إدخال بريد إلكتروني صحيح.");
                return;
            }

            if (pass.Length > 200)
            {
                MessageBox.Show("كلمة المرور طويلة جداً.");
                return;
            }

            if (pass != confirmPasswordTextBox.Text)
            {
                MessageBox.Show("كلمة المرور غير متطابقة. الرجاء إعادة إدخال كلمة المرور.");
                return;
            }

            if (DatabaseOperation.EmailExists(email))
            {
                MessageBox.Show("البريد الإلكتروني موجود مسبقاً. الرجاء استخدام بريد إلكتروني آخر.");
                return;
            }

            DatabaseOperation.RegisterUser(email.Split('@')[0], email, pass, cutomerRadioButton.Checked ? "Buyer" : "Seller");
            MessageBox.Show("تم إنشاء الحساب بنجاح!");
            this.Close();
        }

        private void loginLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void Register_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Return to the original login window instead of creating a new one
            Login.getInstance()?.Show();
        }

        private void radioButtons_CheckedChanged(object sender, EventArgs e)
        {
            registerButton.Enabled = canRegister();
        }
    }
}
