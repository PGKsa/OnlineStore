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
            SuspendLayout();
            // 
            // loginButton
            // 
            loginButton.Enabled = false;
            loginButton.Location = new Point(12, 109);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(75, 23);
            loginButton.TabIndex = 0;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(12, 28);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(180, 23);
            emailTextBox.TabIndex = 1;
            emailTextBox.TextChanged += textBox_TextChanged;
            // 
            // emailTextLable
            // 
            emailTextLable.AutoSize = true;
            emailTextLable.Location = new Point(12, 10);
            emailTextLable.Name = "emailTextLable";
            emailTextLable.Size = new Size(36, 15);
            emailTextLable.TabIndex = 3;
            emailTextLable.Text = "Email";
            // 
            // passwordTextLable
            // 
            passwordTextLable.AutoSize = true;
            passwordTextLable.Location = new Point(12, 62);
            passwordTextLable.Name = "passwordTextLable";
            passwordTextLable.Size = new Size(57, 15);
            passwordTextLable.TabIndex = 4;
            passwordTextLable.Text = "Password";
            // 
            // registerLink
            // 
            registerLink.AutoSize = true;
            registerLink.Location = new Point(93, 113);
            registerLink.Name = "registerLink";
            registerLink.Size = new Size(80, 15);
            registerLink.TabIndex = 5;
            registerLink.TabStop = true;
            registerLink.Text = "new account?";
            registerLink.LinkClicked += registerLink_LinkClicked;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(12, 80);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(180, 23);
            passwordTextBox.TabIndex = 2;
            passwordTextBox.TextChanged += textBox_TextChanged;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(208, 140);
            Controls.Add(registerLink);
            Controls.Add(passwordTextLable);
            Controls.Add(emailTextLable);
            Controls.Add(passwordTextBox);
            Controls.Add(emailTextBox);
            Controls.Add(loginButton);
            Name = "Login";
            Text = "Login";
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
    }
}