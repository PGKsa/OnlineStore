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
            picamazon3 = new PictureBox();
            pictureBoxCart = new PictureBox();
            picCatalog = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picamazon3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCatalog).BeginInit();
            SuspendLayout();
            // 
            // purchaseButton
            // 
            purchaseButton.BackColor = Color.FromArgb(250, 180, 80);
            purchaseButton.Location = new Point(17, 1233);
            purchaseButton.Margin = new Padding(8, 10, 8, 10);
            purchaseButton.Name = "purchaseButton";
            purchaseButton.Size = new Size(678, 74);
            purchaseButton.TabIndex = 5;
            purchaseButton.Text = "Purchase";
            purchaseButton.UseVisualStyleBackColor = false;
            purchaseButton.Click += purchaseButton_Click;
            // 
            // catalogListBox
            // 
            catalogListBox.FormattingEnabled = true;
            catalogListBox.Location = new Point(750, 134);
            catalogListBox.Margin = new Padding(8, 10, 8, 10);
            catalogListBox.Name = "catalogListBox";
            catalogListBox.Size = new Size(859, 1252);
            catalogListBox.TabIndex = 18;
            catalogListBox.TabStop = false;
            // 
            // cartListBox
            // 
            cartListBox.FormattingEnabled = true;
            cartListBox.Location = new Point(1662, 134);
            cartListBox.Margin = new Padding(8, 10, 8, 10);
            cartListBox.Name = "cartListBox";
            cartListBox.Size = new Size(784, 1252);
            cartListBox.TabIndex = 19;
            cartListBox.TabStop = false;
            // 
            // addProductButton
            // 
            addProductButton.BackColor = Color.FromArgb(250, 180, 80);
            addProductButton.Location = new Point(15, 403);
            addProductButton.Margin = new Padding(8, 10, 8, 10);
            addProductButton.Name = "addProductButton";
            addProductButton.Size = new Size(679, 74);
            addProductButton.TabIndex = 2;
            addProductButton.Text = "Add product";
            addProductButton.UseVisualStyleBackColor = false;
            addProductButton.Click += addProductButton_Click;
            // 
            // removeProductButton
            // 
            removeProductButton.Location = new Point(17, 659);
            removeProductButton.Margin = new Padding(8, 10, 8, 10);
            removeProductButton.Name = "removeProductButton";
            removeProductButton.Size = new Size(677, 74);
            removeProductButton.TabIndex = 4;
            removeProductButton.Text = "remove product";
            removeProductButton.UseVisualStyleBackColor = true;
            removeProductButton.Click += removeProductButton_Click;
            // 
            // clearCartButton
            // 
            clearCartButton.Location = new Point(17, 1312);
            clearCartButton.Margin = new Padding(8, 10, 8, 10);
            clearCartButton.Name = "clearCartButton";
            clearCartButton.Size = new Size(678, 74);
            clearCartButton.TabIndex = 6;
            clearCartButton.Text = "Clear cart";
            clearCartButton.UseVisualStyleBackColor = true;
            clearCartButton.Click += clearCartButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(1759, 20);
            label1.Margin = new Padding(8, 0, 8, 0);
            label1.Name = "label1";
            label1.Size = new Size(191, 106);
            label1.TabIndex = 24;
            label1.Text = "Cart";
            label1.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(827, 20);
            label3.Margin = new Padding(8, 0, 8, 0);
            label3.Name = "label3";
            label3.Size = new Size(317, 106);
            label3.TabIndex = 25;
            label3.Text = "Catalog";
            // 
            // totalAmount
            // 
            totalAmount.AutoSize = true;
            totalAmount.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totalAmount.Location = new Point(17, 1127);
            totalAmount.Margin = new Padding(8, 0, 8, 0);
            totalAmount.Name = "totalAmount";
            totalAmount.Size = new Size(118, 96);
            totalAmount.TabIndex = 26;
            totalAmount.Text = "$0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(17, 1073);
            label5.Margin = new Padding(8, 0, 8, 0);
            label5.Name = "label5";
            label5.Size = new Size(255, 54);
            label5.TabIndex = 27;
            label5.Text = "Total amount";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 276);
            label4.Margin = new Padding(8, 0, 8, 0);
            label4.Name = "label4";
            label4.Size = new Size(184, 48);
            label4.TabIndex = 28;
            label4.Text = "Product id";
            // 
            // addProductIdTextBox
            // 
            addProductIdTextBox.Location = new Point(16, 328);
            addProductIdTextBox.Margin = new Padding(8, 10, 8, 10);
            addProductIdTextBox.Name = "addProductIdTextBox";
            addProductIdTextBox.PlaceholderText = "Enter Product id";
            addProductIdTextBox.Size = new Size(312, 55);
            addProductIdTextBox.TabIndex = 0;
            // 
            // addQuantityTextBox
            // 
            addQuantityTextBox.Location = new Point(382, 328);
            addQuantityTextBox.Margin = new Padding(8, 10, 8, 10);
            addQuantityTextBox.Name = "addQuantityTextBox";
            addQuantityTextBox.PlaceholderText = "Enter quantity";
            addQuantityTextBox.Size = new Size(312, 55);
            addQuantityTextBox.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(382, 275);
            label6.Margin = new Padding(8, 0, 8, 0);
            label6.Name = "label6";
            label6.Size = new Size(155, 48);
            label6.TabIndex = 30;
            label6.Text = "Quantity";
            // 
            // removeProductTextBox
            // 
            removeProductTextBox.Location = new Point(15, 584);
            removeProductTextBox.Margin = new Padding(8, 10, 8, 10);
            removeProductTextBox.Name = "removeProductTextBox";
            removeProductTextBox.PlaceholderText = "Enter Product id";
            removeProductTextBox.Size = new Size(679, 55);
            removeProductTextBox.TabIndex = 3;
            removeProductTextBox.TextChanged += removeProductTextBox_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 526);
            label7.Margin = new Padding(8, 0, 8, 0);
            label7.Name = "label7";
            label7.Size = new Size(288, 48);
            label7.TabIndex = 32;
            label7.Text = "Current Products";
            label7.Click += label7_Click;
            // 
            // picamazon3
            // 
            picamazon3.BackColor = Color.Transparent;
            picamazon3.Image = Properties.Resources._109905_amazon_logo1;
            picamazon3.Location = new Point(16, 12);
            picamazon3.Name = "picamazon3";
            picamazon3.Size = new Size(679, 236);
            picamazon3.SizeMode = PictureBoxSizeMode.Zoom;
            picamazon3.TabIndex = 34;
            picamazon3.TabStop = false;
            // 
            // pictureBoxCart
            // 
            pictureBoxCart.Image = Properties.Resources.CART2;
            pictureBoxCart.Location = new Point(1663, 36);
            pictureBoxCart.Name = "pictureBoxCart";
            pictureBoxCart.Size = new Size(85, 85);
            pictureBoxCart.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCart.TabIndex = 35;
            pictureBoxCart.TabStop = false;
           // pictureBoxCart.Click += this.pictureBoxCart_Click;
            // 
            // picCatalog
            // 
            picCatalog.Image = Properties.Resources.catalogue;
            picCatalog.Location = new Point(750, 28);
            picCatalog.Name = "picCatalog";
            picCatalog.Size = new Size(66, 96);
            picCatalog.SizeMode = PictureBoxSizeMode.Zoom;
            picCatalog.TabIndex = 36;
            picCatalog.TabStop = false;
            // 
            // Catalog
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(2514, 1447);
            Controls.Add(picCatalog);
            Controls.Add(pictureBoxCart);
            Controls.Add(picamazon3);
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
            Margin = new Padding(8, 10, 8, 10);
            Name = "Catalog";
            Text = "Catalog";
            Load += Catalog_Load;
            ((System.ComponentModel.ISupportInitialize)picamazon3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCatalog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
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
        private PictureBox picamazon3;
        private PictureBox pictureBoxCart;
        private PictureBox picCatalog;
    }
}