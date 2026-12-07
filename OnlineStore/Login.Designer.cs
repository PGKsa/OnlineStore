namespace OnlineStore
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            loginButton = new Button();
            emailTextBox = new TextBox();
            emailTextLable = new Label();
            passwordTextLable = new Label();
            registerLink = new LinkLabel();
            passwordTextBox = new TextBox();
            PicAmazon2 = new PictureBox();
            lblLog = new Label();
            ((System.ComponentModel.ISupportInitialize)PicAmazon2).BeginInit();
            SuspendLayout();
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.FromArgb(250, 180, 80);
            loginButton.Enabled = false;
            loginButton.Font = new Font("Segoe UI", 11F);
            loginButton.Location = new Point(317, 1010);
            loginButton.Margin = new Padding(10, 10, 10, 10);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(210, 106);
            loginButton.TabIndex = 2;
            loginButton.Text = "Log in";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(160, 550);
            emailTextBox.Margin = new Padding(10, 10, 10, 10);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.PlaceholderText = "Enter your email";
            emailTextBox.Size = new Size(524, 55);
            emailTextBox.TabIndex = 0;
            emailTextBox.TextChanged += textBox_TextChanged;
            // 
            // emailTextLable
            // 
            emailTextLable.AutoSize = true;
            emailTextLable.Location = new Point(160, 490);
            emailTextLable.Margin = new Padding(10, 0, 10, 0);
            emailTextLable.Name = "emailTextLable";
            emailTextLable.Size = new Size(105, 48);
            emailTextLable.TabIndex = 4;
            emailTextLable.Text = "Email";
            // 
            // passwordTextLable
            // 
            passwordTextLable.AutoSize = true;
            passwordTextLable.Location = new Point(160, 653);
            passwordTextLable.Margin = new Padding(10, 0, 10, 0);
            passwordTextLable.Name = "passwordTextLable";
            passwordTextLable.Size = new Size(168, 48);
            passwordTextLable.TabIndex = 5;
            passwordTextLable.Text = "Password";
            // 
            // registerLink
            // 
            registerLink.AutoSize = true;
            registerLink.LinkColor = Color.FromArgb(0, 120, 200);
            registerLink.Location = new Point(288, 1140);
            registerLink.Margin = new Padding(10, 0, 10, 0);
            registerLink.Name = "registerLink";
            registerLink.Size = new Size(269, 96);
            registerLink.TabIndex = 3;
            registerLink.TabStop = true;
            registerLink.Text = "A new account?\r\nSign up here";
            registerLink.TextAlign = ContentAlignment.TopCenter;
            registerLink.LinkClicked += registerLink_LinkClicked;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(160, 711);
            passwordTextBox.Margin = new Padding(10, 10, 10, 10);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PlaceholderText = "Enter your password";
            passwordTextBox.Size = new Size(524, 55);
            passwordTextBox.TabIndex = 1;
            passwordTextBox.UseSystemPasswordChar = true;
            passwordTextBox.TextChanged += textBox_TextChanged;
            // 
            // PicAmazon2
            // 
            PicAmazon2.BackColor = Color.Transparent;
            PicAmazon2.Image = Properties.Resources.Amazon_icon;
            PicAmazon2.Location = new Point(310, 65);
            PicAmazon2.Margin = new Padding(2, 2, 2, 2);
            PicAmazon2.Name = "PicAmazon2";
            PicAmazon2.Size = new Size(225, 225);
            PicAmazon2.SizeMode = PictureBoxSizeMode.AutoSize;
            PicAmazon2.TabIndex = 17;
            PicAmazon2.TabStop = false;
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Font = new Font("Segoe UI", 17F);
            lblLog.Location = new Point(308, 313);
            lblLog.Margin = new Padding(2, 0, 2, 0);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(226, 91);
            lblLog.TabIndex = 6;
            lblLog.Text = "Log In";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(844, 1325);
            Controls.Add(lblLog);
            Controls.Add(PicAmazon2);
            Controls.Add(registerLink);
            Controls.Add(passwordTextLable);
            Controls.Add(emailTextLable);
            Controls.Add(passwordTextBox);
            Controls.Add(emailTextBox);
            Controls.Add(loginButton);
            Margin = new Padding(10, 10, 10, 10);
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)PicAmazon2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginButton;
        private TextBox emailTextBox;
        private Label emailTextLable;
        private Label passwordTextLable;
        private LinkLabel registerLink;
        private TextBox passwordTextBox;
        private TextBox textBox2;
        private PictureBox PicAmazon2;
        private Label lblLog;
    }
}