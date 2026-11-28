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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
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

        private void registerButton_Click(object sender, EventArgs e)
        {
            if (passwordTextBox.Text != confirmPasswordTextBox.Text)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }

            //todo : register user and add it to the database.
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            new Login().Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string email = textBox4.Text.Trim();

            string pass = textBox3.Text;

            string confirm = textBox5.Text;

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

                    string query = @"INSERT INTO Users

                    (FullName, Email, PasswordHash, Role)

                    VALUES (@name, @email, @pass, 'Buyer')";

                    using (SqlCommand cmd =

                        new SqlCommand(query, con))

                    {

                        cmd.Parameters.AddWithValue("@name", fullName);

                        cmd.Parameters.AddWithValue("@email", email);

                        // يجب استبدال pass بهاش آمن قبل التخزين

                        cmd.Parameters.AddWithValue("@pass", pass);

                        cmd.ExecuteNonQuery();

                    }

                }

                MessageBox.Show("تم إنشاء الحساب بنجاح!");

                GoToLogin();

            }

            catch (Exception ex)

            {

                MessageBox.Show("خطأ أثناء التسجيل: " + ex.Message);

            }

        }

        private void linkLabel1_LinkClicked(

            object sender,

            LinkLabelLinkClickedEventArgs e)

        {

            GoToLogin();

        }

        private void GoToLogin()

        {

            Form parentForm = this.FindForm();

            if (parentForm != null)

            {

                parentForm.Controls.Clear();

                Login loginScreen = new Login

                {

                    Dock = DockStyle.Fill

                };

                parentForm.Controls.Add(loginScreen);

            }

        }

    }


}
    

