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
            Register screen = new Register(); screen.Dock = DockStyle.Fill; this.Controls.Add(screen);
        }
    }
}
        
