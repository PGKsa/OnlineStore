namespace OnlineStore
{
    partial class Register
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
            passwordTextLable = new Label();
            emailTextLable = new Label();
            passwordTextBox = new TextBox();
            emailTextBox = new TextBox();
            registerButton = new Button();
            confirmPasswordTextLable = new Label();
            cutomerRadioButton = new RadioButton();
            sellerRadioButton = new RadioButton();
            confirmPasswordTextBox = new TextBox();
            loginLink = new LinkLabel();
            SuspendLayout();
            // 
            // passwordTextLable
            // 
            passwordTextLable.AutoSize = true;
            passwordTextLable.Location = new Point(10, 46);
            passwordTextLable.Name = "passwordTextLable";
            passwordTextLable.Size = new Size(57, 15);
            passwordTextLable.TabIndex = 10;
            passwordTextLable.Text = "Password";
            // 
            // emailTextLable
            // 
            emailTextLable.AutoSize = true;
            emailTextLable.Location = new Point(10, 7);
            emailTextLable.Name = "emailTextLable";
            emailTextLable.Size = new Size(36, 15);
            emailTextLable.TabIndex = 9;
            emailTextLable.Text = "Email";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(10, 59);
            passwordTextBox.Margin = new Padding(3, 2, 3, 2);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(158, 23);
            passwordTextBox.TabIndex = 8;
            passwordTextBox.TextChanged += textBox_TextChanged;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(10, 20);
            emailTextBox.Margin = new Padding(3, 2, 3, 2);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(158, 23);
            emailTextBox.TabIndex = 7;
            emailTextBox.TextChanged += textBox_TextChanged;
            // 
            // registerButton
            // 
            registerButton.Enabled = false;
            registerButton.Location = new Point(10, 158);
            registerButton.Margin = new Padding(3, 2, 3, 2);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(66, 25);
            registerButton.TabIndex = 6;
            registerButton.Text = "Register";
            registerButton.UseVisualStyleBackColor = true;
            registerButton.Click += registerButton_Click;
            // 
            // confirmPasswordTextLable
            // 
            confirmPasswordTextLable.AutoSize = true;
            confirmPasswordTextLable.Location = new Point(10, 85);
            confirmPasswordTextLable.Name = "confirmPasswordTextLable";
            confirmPasswordTextLable.Size = new Size(104, 15);
            confirmPasswordTextLable.TabIndex = 13;
            confirmPasswordTextLable.Text = "Confirm Password";
            // 
            // cutomerRadioButton
            // 
            cutomerRadioButton.AutoSize = true;
            cutomerRadioButton.Location = new Point(10, 120);
            cutomerRadioButton.Margin = new Padding(3, 2, 3, 2);
            cutomerRadioButton.Name = "cutomerRadioButton";
            cutomerRadioButton.Size = new Size(77, 19);
            cutomerRadioButton.TabIndex = 14;
            cutomerRadioButton.TabStop = true;
            cutomerRadioButton.Text = "Customer";
            cutomerRadioButton.UseVisualStyleBackColor = true;
            cutomerRadioButton.CheckedChanged += radioButtons_CheckedChanged;
            // 
            // sellerRadioButton
            // 
            sellerRadioButton.AutoSize = true;
            sellerRadioButton.Location = new Point(10, 139);
            sellerRadioButton.Margin = new Padding(3, 2, 3, 2);
            sellerRadioButton.Name = "sellerRadioButton";
            sellerRadioButton.Size = new Size(53, 19);
            sellerRadioButton.TabIndex = 15;
            sellerRadioButton.TabStop = true;
            sellerRadioButton.Text = "Seller";
            sellerRadioButton.UseVisualStyleBackColor = true;
            sellerRadioButton.CheckedChanged += radioButtons_CheckedChanged;
            // 
            // confirmPasswordTextBox
            // 
            confirmPasswordTextBox.Location = new Point(10, 98);
            confirmPasswordTextBox.Margin = new Padding(3, 2, 3, 2);
            confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            confirmPasswordTextBox.Size = new Size(158, 23);
            confirmPasswordTextBox.TabIndex = 16;
            confirmPasswordTextBox.TextChanged += textBox_TextChanged;
            // 
            // loginLink
            // 
            loginLink.AutoSize = true;
            loginLink.Location = new Point(82, 163);
            loginLink.Name = "loginLink";
            loginLink.Size = new Size(89, 15);
            loginLink.TabIndex = 17;
            loginLink.TabStop = true;
            loginLink.Text = "Trying to login?";
            loginLink.LinkClicked += loginLink_LinkClicked;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(192, 190);
            Controls.Add(loginLink);
            Controls.Add(confirmPasswordTextBox);
            Controls.Add(sellerRadioButton);
            Controls.Add(cutomerRadioButton);
            Controls.Add(confirmPasswordTextLable);
            Controls.Add(passwordTextLable);
            Controls.Add(emailTextLable);
            Controls.Add(passwordTextBox);
            Controls.Add(emailTextBox);
            Controls.Add(registerButton);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Register";
            Text = "Register";
            FormClosed += Register_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label passwordTextLable;
        private TextBox passwordTextBox;
        private Label emailTextLable;
        private TextBox emailTextBox;
        private Label confirmPasswordTextLable;
        private Button registerButton;
        private RadioButton cutomerRadioButton;
        private RadioButton sellerRadioButton;
        private TextBox confirmPasswordTextBox;
        private LinkLabel loginLink;
    }
}