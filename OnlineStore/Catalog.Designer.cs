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
            this.purchaseButton = new Button();
            catalogListBox = new ListBox();
            cartListBox = new ListBox();
            this.addProductButton = new Button();
            this.removeProductButton = new Button();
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
            label2.Location = new Point(10, 9);
            label2.Name = "label2";
            label2.Size = new Size(162, 45);
            label2.TabIndex = 2;
            label2.Text = "Welcome!";
            // 
            // purchaseButton
            // 
            this.purchaseButton.Location = new Point(10, 413);
            this.purchaseButton.Name = "purchaseButton";
            this.purchaseButton.Size = new Size(112, 23);
            this.purchaseButton.TabIndex = 17;
            this.purchaseButton.Text = "Purchase";
            this.purchaseButton.UseVisualStyleBackColor = true;
            // 
            // catalogListBox
            // 
            catalogListBox.FormattingEnabled = true;
            catalogListBox.Location = new Point(178, 42);
            catalogListBox.Name = "catalogListBox";
            catalogListBox.Size = new Size(405, 394);
            catalogListBox.TabIndex = 18;
            // 
            // cartListBox
            // 
            cartListBox.FormattingEnabled = true;
            cartListBox.Location = new Point(589, 42);
            cartListBox.Name = "cartListBox";
            cartListBox.Size = new Size(199, 394);
            cartListBox.TabIndex = 19;
            // 
            // addProductButton
            // 
            this.addProductButton.Location = new Point(10, 145);
            this.addProductButton.Name = "addProductButton";
            this.addProductButton.Size = new Size(112, 23);
            this.addProductButton.TabIndex = 20;
            this.addProductButton.Text = "Add product";
            this.addProductButton.UseVisualStyleBackColor = true;
            // 
            // removeProductButton
            // 
            this.removeProductButton.Location = new Point(10, 226);
            this.removeProductButton.Name = "removeProductButton";
            this.removeProductButton.Size = new Size(112, 23);
            this.removeProductButton.TabIndex = 21;
            this.removeProductButton.Text = "remove product";
            this.removeProductButton.UseVisualStyleBackColor = true;
            // 
            // clearCartButton
            // 
            clearCartButton.Location = new Point(10, 287);
            clearCartButton.Name = "clearCartButton";
            clearCartButton.Size = new Size(112, 23);
            clearCartButton.TabIndex = 22;
            clearCartButton.Text = "Clear cart";
            clearCartButton.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(589, 24);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 24;
            label1.Text = "Cart";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(178, 24);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 25;
            label3.Text = "Catalog";
            // 
            // totalAmount
            // 
            totalAmount.AutoSize = true;
            totalAmount.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totalAmount.Location = new Point(10, 378);
            totalAmount.Name = "totalAmount";
            totalAmount.Size = new Size(97, 32);
            totalAmount.TabIndex = 26;
            totalAmount.Text = "100.68$";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 363);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 27;
            label5.Text = "Total amount";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 54);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 28;
            label4.Text = "Product id";
            // 
            // addProductIdTextBox
            // 
            addProductIdTextBox.Location = new Point(10, 70);
            addProductIdTextBox.Name = "addProductIdTextBox";
            addProductIdTextBox.Size = new Size(112, 23);
            addProductIdTextBox.TabIndex = 29;
            // 
            // addQuantityTextBox
            // 
            addQuantityTextBox.Location = new Point(10, 116);
            addQuantityTextBox.Name = "addQuantityTextBox";
            addQuantityTextBox.Size = new Size(112, 23);
            addQuantityTextBox.TabIndex = 31;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 98);
            label6.Name = "label6";
            label6.Size = new Size(53, 15);
            label6.TabIndex = 30;
            label6.Text = "Quantity";
            // 
            // removeProductTextBox
            // 
            removeProductTextBox.Location = new Point(10, 197);
            removeProductTextBox.Name = "removeProductTextBox";
            removeProductTextBox.Size = new Size(112, 23);
            removeProductTextBox.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(10, 179);
            label7.Name = "label7";
            label7.Size = new Size(62, 15);
            label7.TabIndex = 32;
            label7.Text = "Product id";
            // 
            // Catalog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
            Controls.Add(this.removeProductButton);
            Controls.Add(this.addProductButton);
            Controls.Add(cartListBox);
            Controls.Add(catalogListBox);
            Controls.Add(this.purchaseButton);
            Controls.Add(label2);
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