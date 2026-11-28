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
    }
}
