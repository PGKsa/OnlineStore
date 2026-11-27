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
    public partial class Login : UserControl
    {
        public Login()
        {
            InitializeComponent();

            // ربط الزر والرابط برمجياً لضمان عملهما فوراً عند الضغط

            button1.Click += button1_Click;

            linkLabel1.LinkClicked += linkLabel1_LinkClicked;

        }

        private void button1_Click(object sender, EventArgs e)

        {

            string email = textBox1.Text.Trim();

            string pass = textBox2.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))

            {

                MessageBox.Show("الرجاء إدخال البريد الإلكتروني وكلمة المرور");

                return;

            }

            try

            {

                using (SqlConnection con = Db.GetConnection())

                {

                    con.Open();

                    string query = "SELECT Role FROM Users WHERE Email = @email AND PasswordHash = @pass";

                    using (SqlCommand cmd = new SqlCommand(query, con))

                    {

                        cmd.Parameters.AddWithValue("@email", email);

                        cmd.Parameters.AddWithValue("@pass", pass);

                        object roleObj = cmd.ExecuteScalar();

                        if (roleObj != null)

                        {

                            string role = roleObj.ToString();

                            MessageBox.Show("تم تسجيل الدخول بنجاح!");

                            if (role == "Seller")

                            {

                                new SellerCatalog().Show();

                            }

                            else

                            {

                                new Catalog().Show();

                            }

                            this.FindForm()?.Hide();

                        }

                        else

                        {

                            MessageBox.Show("البريد الإلكتروني أو كلمة المرور غير صحيحة");

                        }

                    }

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show("خطأ في الاتصال: " + ex.Message);

            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)

        {

            Form parentForm = this.FindForm();

            if (parentForm != null)

            {

                parentForm.Controls.Clear();

                Register regScreen = new Register { Dock = DockStyle.Fill };

                parentForm.Controls.Add(regScreen);

            }

        }
    }
}




