namespace OnlineStore
{
    partial class Catalog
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
            label2 = new Label();
            purchaseButton = new Button();
            catalogListBox = new ListBox();
            cartListBox = new ListBox();
            addProductButton = new Button();
            removeProductButton = new Button();
            clearCartButton = new Button();
            label1 = new Label();
            label3 = new Label();
            totalAmount = new Label();
            label5 = new Label();
            label4 = new Label();
            addProductIdTextBox = new TextBox();
            addQuantityTextBox = new TextBox();
            label6 = new Label();
            removeProductTextBox = new TextBox();
            label7 = new Label();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(11, 12);
            label2.Name = "label2";
            label2.Size = new Size(196, 54);
            label2.TabIndex = 2;
            label2.Text = "Welcome!";
            // 
            // purchaseButton
            // 
            purchaseButton.Location = new Point(11, 551);
            purchaseButton.Margin = new Padding(3, 4, 3, 4);
            purchaseButton.Name = "purchaseButton";
            purchaseButton.Size = new Size(128, 31);
            purchaseButton.TabIndex = 17;
            purchaseButton.Text = "Purchase";
            purchaseButton.UseVisualStyleBackColor = true;
            purchaseButton.Click += purchaseButton_Click;
            // 
            // catalogListBox
            // 
            catalogListBox.FormattingEnabled = true;
            catalogListBox.Location = new Point(203, 45);
            catalogListBox.Margin = new Padding(3, 4, 3, 4);
            catalogListBox.Name = "catalogListBox";
            catalogListBox.Size = new Size(462, 524);
            catalogListBox.TabIndex = 18;
            // 
            // cartListBox
            // 
            cartListBox.FormattingEnabled = true;
            cartListBox.Location = new Point(673, 45);
            cartListBox.Margin = new Padding(3, 4, 3, 4);
            cartListBox.Name = "cartListBox";
            cartListBox.Size = new Size(227, 524);
            cartListBox.TabIndex = 19;
            // 
            // addProductButton
            // 
            addProductButton.Location = new Point(11, 193);
            addProductButton.Margin = new Padding(3, 4, 3, 4);
            addProductButton.Name = "addProductButton";
            addProductButton.Size = new Size(128, 31);
            addProductButton.TabIndex = 20;
            addProductButton.Text = "Add product";
            addProductButton.UseVisualStyleBackColor = true;
            addProductButton.Click += addProductButton_Click;
            // 
            // removeProductButton
            // 
            removeProductButton.Location = new Point(11, 301);
            removeProductButton.Margin = new Padding(3, 4, 3, 4);
            removeProductButton.Name = "removeProductButton";
            removeProductButton.Size = new Size(128, 31);
            removeProductButton.TabIndex = 21;
            removeProductButton.Text = "remove product";
            removeProductButton.UseVisualStyleBackColor = true;
            removeProductButton.Click += removeProductButton_Click;
            // 
            // clearCartButton
            // 
            clearCartButton.Location = new Point(11, 383);
            clearCartButton.Margin = new Padding(3, 4, 3, 4);
            clearCartButton.Name = "clearCartButton";
            clearCartButton.Size = new Size(128, 31);
            clearCartButton.TabIndex = 22;
            clearCartButton.Text = "Clear cart";
            clearCartButton.UseVisualStyleBackColor = true;
            clearCartButton.Click += clearCartButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(673, 21);
            label1.Name = "label1";
            label1.Size = new Size(36, 20);
            label1.TabIndex = 24;
            label1.Text = "Cart";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(203, 21);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 25;
            label3.Text = "Catalog";
            // 
            // totalAmount
            // 
            totalAmount.AutoSize = true;
            totalAmount.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totalAmount.Location = new Point(11, 504);
            totalAmount.Name = "totalAmount";
            totalAmount.Size = new Size(121, 41);
            totalAmount.TabIndex = 26;
            totalAmount.Text = "100.68$";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 484);
            label5.Name = "label5";
            label5.Size = new Size(97, 20);
            label5.TabIndex = 27;
            label5.Text = "Total amount";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 72);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 28;
            label4.Text = "Product id";
            // 
            // addProductIdTextBox
            // 
            addProductIdTextBox.Location = new Point(11, 93);
            addProductIdTextBox.Margin = new Padding(3, 4, 3, 4);
            addProductIdTextBox.Name = "addProductIdTextBox";
            addProductIdTextBox.Size = new Size(127, 27);
            addProductIdTextBox.TabIndex = 29;
            // 
            // addQuantityTextBox
            // 
            addQuantityTextBox.Location = new Point(11, 155);
            addQuantityTextBox.Margin = new Padding(3, 4, 3, 4);
            addQuantityTextBox.Name = "addQuantityTextBox";
            addQuantityTextBox.Size = new Size(127, 27);
            addQuantityTextBox.TabIndex = 31;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(11, 131);
            label6.Name = "label6";
            label6.Size = new Size(65, 20);
            label6.TabIndex = 30;
            label6.Text = "Quantity";
            // 
            // removeProductTextBox
            // 
            removeProductTextBox.Location = new Point(11, 263);
            removeProductTextBox.Margin = new Padding(3, 4, 3, 4);
            removeProductTextBox.Name = "removeProductTextBox";
            removeProductTextBox.Size = new Size(127, 27);
            removeProductTextBox.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(11, 239);
            label7.Name = "label7";
            label7.Size = new Size(77, 20);
            label7.TabIndex = 32;
            label7.Text = "Product id";
            // 
            // Catalog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1177, 600);
            Controls.Add(removeProductTextBox);
            Controls.Add(label7);
            Controls.Add(addQuantityTextBox);
            Controls.Add(label6);
            Controls.Add(addProductIdTextBox);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(totalAmount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(clearCartButton);
            Controls.Add(removeProductButton);
            Controls.Add(addProductButton);
            Controls.Add(cartListBox);
            Controls.Add(catalogListBox);
            Controls.Add(purchaseButton);
            Controls.Add(label2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Catalog";
            Text = "Catalog";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Button purchaseButton;
        private ListBox catalogListBox;
        private ListBox cartListBox;
        private Button removeProductButton;
        private Button addProductButton;
        private Button clearCartButton;
        private Label label1;
        private Label label3;
        private Label totalAmount;
        private Label label5;
        private Label label4;
        private TextBox addQuantityTextBox;
        private TextBox addProductIdTextBox;
        private Label label6;
        private TextBox removeProductTextBox;
        private Label label7;
    }
}