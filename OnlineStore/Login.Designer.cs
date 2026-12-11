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
            loginButton.Location = new Point(111, 316);
            loginButton.Margin = new Padding(4, 3, 4, 3);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(74, 33);
            loginButton.TabIndex = 2;
            loginButton.Text = "Log in";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(56, 243);
            emailTextBox.Margin = new Padding(4, 3, 4, 3);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.PlaceholderText = "Enter your email";
            emailTextBox.Size = new Size(186, 23);
            emailTextBox.TabIndex = 0;
            emailTextBox.TextChanged += textBox_TextChanged;
            // 
            // emailTextLable
            // 
            emailTextLable.AutoSize = true;
            emailTextLable.Location = new Point(56, 225);
            emailTextLable.Margin = new Padding(4, 0, 4, 0);
            emailTextLable.Name = "emailTextLable";
            emailTextLable.Size = new Size(36, 15);
            emailTextLable.TabIndex = 4;
            emailTextLable.Text = "Email";
            // 
            // passwordTextLable
            // 
            passwordTextLable.AutoSize = true;
            passwordTextLable.Location = new Point(56, 269);
            passwordTextLable.Margin = new Padding(4, 0, 4, 0);
            passwordTextLable.Name = "passwordTextLable";
            passwordTextLable.Size = new Size(57, 15);
            passwordTextLable.TabIndex = 5;
            passwordTextLable.Text = "Password";
            // 
            // registerLink
            // 
            registerLink.AutoSize = true;
            registerLink.LinkColor = Color.FromArgb(0, 120, 200);
            registerLink.Location = new Point(101, 356);
            registerLink.Margin = new Padding(4, 0, 4, 0);
            registerLink.Name = "registerLink";
            registerLink.Size = new Size(91, 30);
            registerLink.TabIndex = 3;
            registerLink.TabStop = true;
            registerLink.Text = "A new account?\r\nSign up here";
            registerLink.TextAlign = ContentAlignment.TopCenter;
            registerLink.LinkClicked += registerLink_LinkClicked;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(56, 287);
            passwordTextBox.Margin = new Padding(4, 3, 4, 3);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PlaceholderText = "Enter your password";
            passwordTextBox.Size = new Size(186, 23);
            passwordTextBox.TabIndex = 1;
            passwordTextBox.UseSystemPasswordChar = true;
            passwordTextBox.TextChanged += textBox_TextChanged;
            // 
            // PicAmazon2
            // 
            PicAmazon2.BackColor = Color.Transparent;
            PicAmazon2.Image = Properties.Resources.Amazon_icon;
            PicAmazon2.Location = new Point(31, 0);
            PicAmazon2.Margin = new Padding(1);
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
            lblLog.Location = new Point(56, 194);
            lblLog.Margin = new Padding(1, 0, 1, 0);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(77, 31);
            lblLog.TabIndex = 6;
            lblLog.Text = "Log In";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(295, 414);
            Controls.Add(lblLog);
            Controls.Add(PicAmazon2);
            Controls.Add(registerLink);
            Controls.Add(passwordTextLable);
            Controls.Add(emailTextLable);
            Controls.Add(passwordTextBox);
            Controls.Add(emailTextBox);
            Controls.Add(loginButton);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Login";
            Text = "Login";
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