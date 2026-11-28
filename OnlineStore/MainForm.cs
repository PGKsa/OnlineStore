using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OnlineStore
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            ShowLoginPanel();
        }

        private void loginPanel_Paint(object sender, PaintEventArgs e)
        {

        }
        public void ShowLoginPanel()
        {
            login1.Show();
            register1.Hide();
        }

        public void ShowRegisterPanel()
        {
            register1.Show();
            login1.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowLoginPanel();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowRegisterPanel();
        }
    }
}
