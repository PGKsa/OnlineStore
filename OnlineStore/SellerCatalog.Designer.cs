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
            productTitleTextBox = new TextBox();
            label4 = new Label();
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
            productListBox.Location = new Point(385, 63);
            productListBox.Margin = new Padding(4, 3, 4, 3);
            productListBox.Name = "productListBox";
            productListBox.Size = new Size(483, 379);
            productListBox.TabIndex = 17;
            productListBox.TabStop = false;
            productListBox.SelectedIndexChanged += productListBox_SelectedIndexChanged_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(431, 26);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(188, 37);
            label1.TabIndex = 18;
            label1.Text = "Your products ";
            // 
            // newProductButton
            // 
            newProductButton.AccessibleName = "";
            newProductButton.BackColor = Color.FromArgb(250, 180, 80);
            newProductButton.Location = new Point(6, 223);
            newProductButton.Margin = new Padding(4, 3, 4, 3);
            newProductButton.Name = "newProductButton";
            newProductButton.Size = new Size(118, 23);
            newProductButton.TabIndex = 5;
            newProductButton.Text = "New Product";
            newProductButton.UseVisualStyleBackColor = false;
            newProductButton.Click += newProductButton_Click_1;
            // 
            // removeProductButton
            // 
            removeProductButton.Location = new Point(12, 410);
            removeProductButton.Margin = new Padding(4, 3, 4, 3);
            removeProductButton.Name = "removeProductButton";
            removeProductButton.Size = new Size(231, 29);
            removeProductButton.TabIndex = 8;
            removeProductButton.Text = "Remove Product";
            removeProductButton.UseVisualStyleBackColor = true;
            removeProductButton.Click += removeProductButton_Click_1;
            // 
            // productTitleTextBox
            // 
            productTitleTextBox.AccessibleDescription = "";
            productTitleTextBox.Location = new Point(6, 104);
            productTitleTextBox.Margin = new Padding(4, 3, 4, 3);
            productTitleTextBox.Name = "productTitleTextBox";
            productTitleTextBox.PlaceholderText = "Enter product title";
            productTitleTextBox.Size = new Size(239, 23);
            productTitleTextBox.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 86);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(75, 15);
            label4.TabIndex = 24;
            label4.Text = "Product Title";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 133);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(78, 15);
            label6.TabIndex = 28;
            label6.Text = "Product Price";
            // 
            // productPriceTextBox
            // 
            productPriceTextBox.Location = new Point(6, 151);
            productPriceTextBox.Margin = new Padding(4, 3, 4, 3);
            productPriceTextBox.Name = "productPriceTextBox";
            productPriceTextBox.PlaceholderText = "Enter product price";
            productPriceTextBox.Size = new Size(239, 23);
            productPriceTextBox.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 177);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(98, 15);
            label7.TabIndex = 30;
            label7.Text = "Product Quantity";
            // 
            // productQuantityTextBox
            // 
            productQuantityTextBox.Location = new Point(6, 195);
            productQuantityTextBox.Margin = new Padding(4, 3, 4, 3);
            productQuantityTextBox.Name = "productQuantityTextBox";
            productQuantityTextBox.PlaceholderText = "Enter product quantity";
            productQuantityTextBox.Size = new Size(239, 23);
            productQuantityTextBox.TabIndex = 4;
            // 
            // updateProductButton
            // 
            updateProductButton.Location = new Point(125, 223);
            updateProductButton.Margin = new Padding(4, 3, 4, 3);
            updateProductButton.Name = "updateProductButton";
            updateProductButton.Size = new Size(118, 23);
            updateProductButton.TabIndex = 6;
            updateProductButton.Text = "Update Product";
            updateProductButton.UseVisualStyleBackColor = true;
            updateProductButton.Click += updateProductButton_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._109905_amazon_logo1;
            pictureBox1.Location = new Point(5, 4);
            pictureBox1.Margin = new Padding(1, 1, 1, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(238, 73);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.products_list_img;
            pictureBox2.Location = new Point(385, 19);
            pictureBox2.Margin = new Padding(1, 1, 1, 1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(46, 39);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 34;
            pictureBox2.TabStop = false;
            // 
            // SellerCatalog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(897, 494);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(updateProductButton);
            Controls.Add(productQuantityTextBox);
            Controls.Add(label7);
            Controls.Add(productPriceTextBox);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(productTitleTextBox);
            Controls.Add(removeProductButton);
            Controls.Add(newProductButton);
            Controls.Add(label1);
            Controls.Add(productListBox);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SellerCatalog";
            Text = "Seller Catalog";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label4;
        private Label label6;
        private Label label7;

        private ListBox productListBox;

        private Button newProductButton;
        private Button updateProductButton;
        private Button removeProductButton;
        private TextBox productTitleTextBox;
        private TextBox productPriceTextBox;
        private TextBox productQuantityTextBox;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}