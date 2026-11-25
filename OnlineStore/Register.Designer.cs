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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            linkLabel2 = new LinkLabel();
            label5 = new Label();
            textBox5 = new TextBox();
            button3 = new Button();
            label3 = new Label();
            label4 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            ErrorMessage = new Label();
            SuspendLayout();
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.Location = new Point(35, 164);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(142, 15);
            linkLabel2.TabIndex = 31;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Already have an account?";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 92);
            label5.Name = "label5";
            label5.Size = new Size(104, 15);
            label5.TabIndex = 30;
            label5.Text = "Confirm Password";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(3, 109);
            textBox5.Name = "textBox5";
            textBox5.PasswordChar = '*';
            textBox5.Size = new Size(204, 23);
            textBox5.TabIndex = 29;
            // 
            // button3
            // 
            button3.Location = new Point(66, 138);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 28;
            button3.Text = "Register";
            button3.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 48);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 27;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 4);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 26;
            label4.Text = "Email";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(3, 65);
            textBox3.Name = "textBox3";
            textBox3.PasswordChar = '*';
            textBox3.Size = new Size(204, 23);
            textBox3.TabIndex = 25;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(3, 22);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(204, 23);
            textBox4.TabIndex = 24;
            // 
            // ErrorMessage
            // 
            ErrorMessage.Location = new Point(3, 179);
            ErrorMessage.Name = "ErrorMessage";
            ErrorMessage.Size = new Size(200, 16);
            ErrorMessage.TabIndex = 32;
            ErrorMessage.Text = "Error Message";
            ErrorMessage.TextAlign = ContentAlignment.TopCenter;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ErrorMessage);
            Controls.Add(linkLabel2);
            Controls.Add(label5);
            Controls.Add(textBox5);
            Controls.Add(button3);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(textBox3);
            Controls.Add(textBox4);
            Name = "Register";
            Size = new Size(211, 197);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkLabel2;
        private Label label5;
        private TextBox textBox5;
        private Button button3;
        private Label label3;
        private Label label4;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label ErrorMessage;
    }
}
