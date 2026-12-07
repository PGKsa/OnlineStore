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

            // التحقق من الحقول

            if (string.IsNullOrEmpty(email) ||

                string.IsNullOrEmpty(pass) ||

                string.IsNullOrEmpty(confirm))

            {

                MessageBox.Show("الرجاء تعبئة جميع الحقول");

                return;

            }

            // التحقق من البريد الإلكتروني

            if (!email.Contains("@"))
            {
                MessageBox.Show("البريد الإلكتروني غير صحيح");
                return;
            }

            // التحقق من كلمة المرور

            if (pass != confirm)
            {
                MessageBox.Show("كلمة المرور وتأكيدها غير متطابقتين");
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    // التحقق من عدم تكرار البريد

                    string checkQuery =
                        "SELECT COUNT(*) FROM Users WHERE Email = @email";

                    using (SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con))

                    {

                        checkCmd.Parameters.AddWithValue("@email", email);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("البريد الإلكتروني مسجل مسبقاً");
                            return;
                        }
                    }

                    string fullName = email.Split('@')[0];
                    string role = sellerRadioButton.Checked ? "Seller" : "Buyer";
                    string query = @"INSERT INTO Users (FullName, Email, PasswordHash, Role) VALUES (@name, @email, @pass, @role)";


                    using (SqlCommand cmd =
                        new SqlCommand(query, con))

                    {
                        cmd.Parameters.AddWithValue("@name", fullName);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@role", role);

                        // يجب استبدال pass بهاش آمن قبل التخزين

                        cmd.Parameters.AddWithValue("@pass", pass);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم إنشاء الحساب بنجاح!");
                loginLink_LinkClicked(this, null);
            }

            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التسجيل: " + ex.Message);
            }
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

        private void Register_Load(object sender, EventArgs e)
        {

        }
    }


}


