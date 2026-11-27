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
            linkLabel2.Location = new Point(40, 219);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(178, 20);
            linkLabel2.TabIndex = 31;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Already have an account?";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 123);
            label5.Name = "label5";
            label5.Size = new Size(127, 20);
            label5.TabIndex = 30;
            label5.Text = "Confirm Password";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(3, 145);
            textBox5.Margin = new Padding(3, 4, 3, 4);
            textBox5.Name = "textBox5";
            textBox5.PasswordChar = '*';
            textBox5.Size = new Size(233, 27);
            textBox5.TabIndex = 29;
            // 
            // button3
            // 
            button3.Location = new Point(75, 184);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(86, 31);
            button3.TabIndex = 28;
            button3.Text = "Register";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 64);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 27;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 5);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 26;
            label4.Text = "Email";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(3, 87);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Name = "textBox3";
            textBox3.PasswordChar = '*';
            textBox3.Size = new Size(233, 27);
            textBox3.TabIndex = 25;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(3, 29);
            textBox4.Margin = new Padding(3, 4, 3, 4);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(233, 27);
            textBox4.TabIndex = 24;
            // 
            // ErrorMessage
            // 
            ErrorMessage.Location = new Point(3, 239);
            ErrorMessage.Name = "ErrorMessage";
            ErrorMessage.Size = new Size(229, 21);
            ErrorMessage.TabIndex = 32;
            ErrorMessage.Text = "Error Message";
            ErrorMessage.TextAlign = ContentAlignment.TopCenter;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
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
            Margin = new Padding(3, 4, 3, 4);
            Name = "Register";
            Size = new Size(783, 511);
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
