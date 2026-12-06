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
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // productListBox
            // 
            productListBox.FormattingEnabled = true;
            productListBox.Location = new Point(440, 84);
            productListBox.Margin = new Padding(4);
            productListBox.Name = "productListBox";
            productListBox.Size = new Size(551, 504);
            productListBox.TabIndex = 17;
            productListBox.TabStop = false;
            productListBox.SelectedIndexChanged += productListBox_SelectedIndexChanged_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(493, 34);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(238, 46);
            label1.TabIndex = 18;
            label1.Text = "Your products ";
            // 
            // newProductButton
            // 
            newProductButton.AccessibleName = "";
            newProductButton.BackColor = Color.FromArgb(250, 180, 80);
            newProductButton.Location = new Point(7, 405);
            newProductButton.Margin = new Padding(4);
            newProductButton.Name = "newProductButton";
            newProductButton.Size = new Size(135, 31);
            newProductButton.TabIndex = 5;
            newProductButton.Text = "New Product";
            newProductButton.UseVisualStyleBackColor = false;
            newProductButton.Click += newProductButton_Click_1;
            // 
            // removeProductButton
            // 
            removeProductButton.Location = new Point(14, 555);
            removeProductButton.Margin = new Padding(4);
            removeProductButton.Name = "removeProductButton";
            removeProductButton.Size = new Size(264, 31);
            removeProductButton.TabIndex = 8;
            removeProductButton.Text = "Remove Product";
            removeProductButton.UseVisualStyleBackColor = true;
            removeProductButton.Click += removeProductButton_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 108);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 21;
            label3.Text = "Product id";
            // 
            // productIdTextBox
            // 
            productIdTextBox.AccessibleName = "";
            productIdTextBox.Location = new Point(7, 132);
            productIdTextBox.Margin = new Padding(4);
            productIdTextBox.Name = "productIdTextBox";
            productIdTextBox.PlaceholderText = "Enter product id";
            productIdTextBox.Size = new Size(273, 27);
            productIdTextBox.TabIndex = 0;
            productIdTextBox.TextChanged += productIdTextBox_TextChanged;
            // 
            // productTitleTextBox
            // 
            productTitleTextBox.AccessibleDescription = "";
            productTitleTextBox.Location = new Point(7, 191);
            productTitleTextBox.Margin = new Padding(4);
            productTitleTextBox.Name = "productTitleTextBox";
            productTitleTextBox.PlaceholderText = "Enter product title";
            productTitleTextBox.Size = new Size(273, 27);
            productTitleTextBox.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 167);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 24;
            label4.Text = "Product Title";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 225);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(140, 20);
            label5.TabIndex = 26;
            label5.Text = "Product Description";
            // 
            // productDescriptionTextBox
            // 
            productDescriptionTextBox.AccessibleDescription = "";
            productDescriptionTextBox.Location = new Point(7, 250);
            productDescriptionTextBox.Margin = new Padding(4);
            productDescriptionTextBox.Name = "productDescriptionTextBox";
            productDescriptionTextBox.PlaceholderText = "Enter product description";
            productDescriptionTextBox.Size = new Size(273, 27);
            productDescriptionTextBox.TabIndex = 2;
            // 
            // productIdDeleteTextBox
            // 
            productIdDeleteTextBox.Location = new Point(14, 523);
            productIdDeleteTextBox.Margin = new Padding(4);
            productIdDeleteTextBox.Name = "productIdDeleteTextBox";
            productIdDeleteTextBox.PlaceholderText = "Enter product id to remove";
            productIdDeleteTextBox.Size = new Size(267, 27);
            productIdDeleteTextBox.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(7, 284);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(96, 20);
            label6.TabIndex = 28;
            label6.Text = "Product Price";
            // 
            // productPriceTextBox
            // 
            productPriceTextBox.Location = new Point(7, 308);
            productPriceTextBox.Margin = new Padding(4);
            productPriceTextBox.Name = "productPriceTextBox";
            productPriceTextBox.PlaceholderText = "Enter product price";
            productPriceTextBox.Size = new Size(273, 27);
            productPriceTextBox.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(7, 343);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(120, 20);
            label7.TabIndex = 30;
            label7.Text = "Product Quantity";
            // 
            // productQuantityTextBox
            // 
            productQuantityTextBox.Location = new Point(7, 367);
            productQuantityTextBox.Margin = new Padding(4);
            productQuantityTextBox.Name = "productQuantityTextBox";
            productQuantityTextBox.PlaceholderText = "Enter product quantity";
            productQuantityTextBox.Size = new Size(273, 27);
            productQuantityTextBox.TabIndex = 4;
            // 
            // updateProductButton
            // 
            updateProductButton.Location = new Point(143, 405);
            updateProductButton.Margin = new Padding(4);
            updateProductButton.Name = "updateProductButton";
            updateProductButton.Size = new Size(135, 31);
            updateProductButton.TabIndex = 6;
            updateProductButton.Text = "Update Product";
            updateProductButton.UseVisualStyleBackColor = true;
            updateProductButton.Click += updateProductButton_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._109905_amazon_logo1;
            pictureBox1.Location = new Point(6, 5);
            pictureBox1.Margin = new Padding(1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(272, 98);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.products_list_img;
            pictureBox2.Location = new Point(440, 26);
            pictureBox2.Margin = new Padding(1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(53, 52);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 34;
            pictureBox2.TabStop = false;
            // 
            // SellerCatalog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1243, 736);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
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
            Margin = new Padding(4);
            Name = "SellerCatalog";
            Text = "Seller Catalog";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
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
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}