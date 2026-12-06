namespace OnlineStore
{
    partial class SellerCatalog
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
            productListBox = new ListBox();
            label1 = new Label();
            newProductButton = new Button();
            removeProductButton = new Button();
            label3 = new Label();
            productIdTextBox = new TextBox();
            productTitleTextBox = new TextBox();
            label4 = new Label();
            label5 = new Label();
            productDescriptionTextBox = new TextBox();
            productIdDeleteTextBox = new TextBox();
            label6 = new Label();
            productPriceTextBox = new TextBox();
            label7 = new Label();
            productQuantityTextBox = new TextBox();
            updateProductButton = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 12);
            label2.Name = "label2";
            label2.Size = new Size(135, 37);
            label2.TabIndex = 16;
            label2.Text = "Welcome!";
            // 
            // productListBox
            // 
            productListBox.FormattingEnabled = true;
            productListBox.Location = new Point(176, 59);
            productListBox.Margin = new Padding(3, 4, 3, 4);
            productListBox.Name = "productListBox";
            productListBox.Size = new Size(724, 524);
            productListBox.TabIndex = 17;
            productListBox.SelectedIndexChanged += productListBox_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(176, 24);
            label1.Name = "label1";
            label1.Size = new Size(164, 28);
            label1.TabIndex = 18;
            label1.Text = "Your products list";
            // 
            // newProductButton
            // 
            newProductButton.Location = new Point(14, 356);
            newProductButton.Margin = new Padding(3, 4, 3, 4);
            newProductButton.Name = "newProductButton";
            newProductButton.Size = new Size(128, 31);
            newProductButton.TabIndex = 19;
            newProductButton.Text = "New Product";
            newProductButton.UseVisualStyleBackColor = true;
            newProductButton.Click += newProductButton_Click;
            // 
            // removeProductButton
            // 
            removeProductButton.Location = new Point(14, 555);
            removeProductButton.Margin = new Padding(3, 4, 3, 4);
            removeProductButton.Name = "removeProductButton";
            removeProductButton.Size = new Size(128, 31);
            removeProductButton.TabIndex = 20;
            removeProductButton.Text = "Remove Product";
            removeProductButton.UseVisualStyleBackColor = true;
            removeProductButton.Click += removeProductButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 59);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 21;
            label3.Text = "Product id";
            // 
            // productIdTextBox
            // 
            productIdTextBox.Location = new Point(14, 83);
            productIdTextBox.Margin = new Padding(3, 4, 3, 4);
            productIdTextBox.Name = "productIdTextBox";
            productIdTextBox.Size = new Size(127, 27);
            productIdTextBox.TabIndex = 22;
            // 
            // productTitleTextBox
            // 
            productTitleTextBox.Location = new Point(14, 141);
            productTitleTextBox.Margin = new Padding(3, 4, 3, 4);
            productTitleTextBox.Name = "productTitleTextBox";
            productTitleTextBox.Size = new Size(127, 27);
            productTitleTextBox.TabIndex = 23;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 117);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 24;
            label4.Text = "Product Title";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 176);
            label5.Name = "label5";
            label5.Size = new Size(140, 20);
            label5.TabIndex = 26;
            label5.Text = "Product Description";
            // 
            // productDescriptionTextBox
            // 
            productDescriptionTextBox.Location = new Point(14, 200);
            productDescriptionTextBox.Margin = new Padding(3, 4, 3, 4);
            productDescriptionTextBox.Name = "productDescriptionTextBox";
            productDescriptionTextBox.Size = new Size(127, 27);
            productDescriptionTextBox.TabIndex = 25;
            // 
            // productIdDeleteTextBox
            // 
            productIdDeleteTextBox.Location = new Point(14, 516);
            productIdDeleteTextBox.Margin = new Padding(3, 4, 3, 4);
            productIdDeleteTextBox.Name = "productIdDeleteTextBox";
            productIdDeleteTextBox.Size = new Size(127, 27);
            productIdDeleteTextBox.TabIndex = 27;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 235);
            label6.Name = "label6";
            label6.Size = new Size(96, 20);
            label6.TabIndex = 28;
            label6.Text = "Product Price";
            // 
            // productPriceTextBox
            // 
            productPriceTextBox.Location = new Point(14, 259);
            productPriceTextBox.Margin = new Padding(3, 4, 3, 4);
            productPriceTextBox.Name = "productPriceTextBox";
            productPriceTextBox.Size = new Size(127, 27);
            productPriceTextBox.TabIndex = 29;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 293);
            label7.Name = "label7";
            label7.Size = new Size(120, 20);
            label7.TabIndex = 30;
            label7.Text = "Product Quantity";
            // 
            // productQuantityTextBox
            // 
            productQuantityTextBox.Location = new Point(14, 317);
            productQuantityTextBox.Margin = new Padding(3, 4, 3, 4);
            productQuantityTextBox.Name = "productQuantityTextBox";
            productQuantityTextBox.Size = new Size(127, 27);
            productQuantityTextBox.TabIndex = 31;
            // 
            // updateProductButton
            // 
            updateProductButton.Location = new Point(14, 395);
            updateProductButton.Margin = new Padding(3, 4, 3, 4);
            updateProductButton.Name = "updateProductButton";
            updateProductButton.Size = new Size(128, 31);
            updateProductButton.TabIndex = 32;
            updateProductButton.Text = "Update Product";
            updateProductButton.UseVisualStyleBackColor = true;
            updateProductButton.Click += updateProductButton_Click;
            // 
            // SellerCatalog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1344, 628);
            Controls.Add(updateProductButton);
            Controls.Add(productQuantityTextBox);
            Controls.Add(label7);
            Controls.Add(productPriceTextBox);
            Controls.Add(label6);
            Controls.Add(productIdDeleteTextBox);
            Controls.Add(label5);
            Controls.Add(productDescriptionTextBox);
            Controls.Add(label4);
            Controls.Add(productTitleTextBox);
            Controls.Add(productIdTextBox);
            Controls.Add(label3);
            Controls.Add(removeProductButton);
            Controls.Add(newProductButton);
            Controls.Add(label1);
            Controls.Add(productListBox);
            Controls.Add(label2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "SellerCatalog";
            Text = "Seller";
            Load += SellerCatalog_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;

        private ListBox productListBox;

        private Button newProductButton;
        private Button updateProductButton;
        private Button removeProductButton;

        private TextBox productIdTextBox;
        private TextBox productTitleTextBox;
        private TextBox productDescriptionTextBox;
        private TextBox productIdDeleteTextBox;
        private TextBox productPriceTextBox;
        private TextBox productQuantityTextBox;
    }
}