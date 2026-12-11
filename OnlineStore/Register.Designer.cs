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
            lblsignup = new Label();
            PicAmazon1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)PicAmazon1).BeginInit();
            SuspendLayout();
            // 
            // passwordTextLable
            // 
            passwordTextLable.AutoSize = true;
            passwordTextLable.Location = new Point(56, 207);
            passwordTextLable.Margin = new Padding(4, 0, 4, 0);
            passwordTextLable.Name = "passwordTextLable";
            passwordTextLable.Size = new Size(57, 15);
            passwordTextLable.TabIndex = 10;
            passwordTextLable.Text = "Password";
            // 
            // emailTextLable
            // 
            emailTextLable.AutoSize = true;
            emailTextLable.Location = new Point(56, 165);
            emailTextLable.Margin = new Padding(4, 0, 4, 0);
            emailTextLable.Name = "emailTextLable";
            emailTextLable.Size = new Size(36, 15);
            emailTextLable.TabIndex = 9;
            emailTextLable.Text = "Email";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(56, 224);
            passwordTextBox.Margin = new Padding(4, 2, 4, 2);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PlaceholderText = "Enter password";
            passwordTextBox.Size = new Size(186, 23);
            passwordTextBox.TabIndex = 1;
            passwordTextBox.UseSystemPasswordChar = true;
            passwordTextBox.TextChanged += textBox_TextChanged;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(56, 182);
            emailTextBox.Margin = new Padding(4, 2, 4, 2);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.PlaceholderText = "name@example.com";
            emailTextBox.Size = new Size(186, 23);
            emailTextBox.TabIndex = 0;
            emailTextBox.TextChanged += textBox_TextChanged;
            // 
            // registerButton
            // 
            registerButton.BackColor = Color.FromArgb(250, 180, 80);
            registerButton.Enabled = false;
            registerButton.Font = new Font("Segoe UI", 11F);
            registerButton.Location = new Point(111, 316);
            registerButton.Margin = new Padding(4, 2, 4, 2);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(74, 33);
            registerButton.TabIndex = 5;
            registerButton.Text = "Sign up";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += registerButton_Click;
            // 
            // confirmPasswordTextLable
            // 
            confirmPasswordTextLable.AutoSize = true;
            confirmPasswordTextLable.Location = new Point(56, 249);
            confirmPasswordTextLable.Margin = new Padding(4, 0, 4, 0);
            confirmPasswordTextLable.Name = "confirmPasswordTextLable";
            confirmPasswordTextLable.Size = new Size(104, 15);
            confirmPasswordTextLable.TabIndex = 13;
            confirmPasswordTextLable.Text = "Confirm Password";
            // 
            // cutomerRadioButton
            // 
            cutomerRadioButton.AutoSize = true;
            cutomerRadioButton.Location = new Point(56, 293);
            cutomerRadioButton.Margin = new Padding(4, 2, 4, 2);
            cutomerRadioButton.Name = "cutomerRadioButton";
            cutomerRadioButton.Size = new Size(77, 19);
            cutomerRadioButton.TabIndex = 3;
            cutomerRadioButton.TabStop = true;
            cutomerRadioButton.Text = "Customer";
            cutomerRadioButton.UseVisualStyleBackColor = true;
            cutomerRadioButton.CheckedChanged += radioButtons_CheckedChanged;
            // 
            // sellerRadioButton
            // 
            sellerRadioButton.AutoSize = true;
            sellerRadioButton.Location = new Point(189, 293);
            sellerRadioButton.Margin = new Padding(4, 2, 4, 2);
            sellerRadioButton.Name = "sellerRadioButton";
            sellerRadioButton.Size = new Size(53, 19);
            sellerRadioButton.TabIndex = 4;
            sellerRadioButton.TabStop = true;
            sellerRadioButton.Text = "Seller";
            sellerRadioButton.UseVisualStyleBackColor = true;
            sellerRadioButton.CheckedChanged += radioButtons_CheckedChanged;
            // 
            // confirmPasswordTextBox
            // 
            confirmPasswordTextBox.Location = new Point(56, 266);
            confirmPasswordTextBox.Margin = new Padding(4, 2, 4, 2);
            confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            confirmPasswordTextBox.PlaceholderText = "Re-enter password";
            confirmPasswordTextBox.Size = new Size(186, 23);
            confirmPasswordTextBox.TabIndex = 2;
            confirmPasswordTextBox.UseSystemPasswordChar = true;
            confirmPasswordTextBox.TextChanged += textBox_TextChanged;
            // 
            // loginLink
            // 
            loginLink.AutoSize = true;
            loginLink.LinkColor = Color.FromArgb(0, 120, 200);
            loginLink.Location = new Point(71, 357);
            loginLink.Margin = new Padding(4, 0, 4, 0);
            loginLink.Name = "loginLink";
            loginLink.Size = new Size(148, 30);
            loginLink.TabIndex = 6;
            loginLink.TabStop = true;
            loginLink.Text = "Already Have An Account?\r\nClick here to sign in";
            loginLink.TextAlign = ContentAlignment.MiddleCenter;
            loginLink.LinkClicked += loginLink_LinkClicked;
            // 
            // lblsignup
            // 
            lblsignup.AutoSize = true;
            lblsignup.Font = new Font("Segoe UI", 17F);
            lblsignup.Location = new Point(93, 134);
            lblsignup.Margin = new Padding(1, 0, 1, 0);
            lblsignup.Name = "lblsignup";
            lblsignup.Size = new Size(92, 31);
            lblsignup.TabIndex = 15;
            lblsignup.Text = "Sign up";
            // 
            // PicAmazon1
            // 
            PicAmazon1.BackColor = Color.Transparent;
            PicAmazon1.Image = Properties.Resources.Amazon_icon;
            PicAmazon1.Location = new Point(39, -3);
            PicAmazon1.Margin = new Padding(1);
            PicAmazon1.Name = "PicAmazon1";
            PicAmazon1.Size = new Size(225, 225);
            PicAmazon1.SizeMode = PictureBoxSizeMode.AutoSize;
            PicAmazon1.TabIndex = 16;
            PicAmazon1.TabStop = false;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(295, 414);
            Controls.Add(lblsignup);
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
            Controls.Add(PicAmazon1);
            Margin = new Padding(4, 2, 4, 2);
            Name = "Register";
            Text = "Register";
            FormClosed += Register_FormClosed;
            ((System.ComponentModel.ISupportInitialize)PicAmazon1).EndInit();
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
        private Label lblsignup;
        private PictureBox PicAmazon1;
    }
}