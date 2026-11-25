namespace OnlineStore
{
    partial class ProductDisplay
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
            pictureBox = new PictureBox();
            productTitle = new Label();
            viewButton = new Button();
            addCartButton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(3, 3);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(230, 129);
            pictureBox.TabIndex = 0;
            pictureBox.TabStop = false;
            // 
            // productTitle
            // 
            productTitle.Location = new Point(3, 138);
            productTitle.Name = "productTitle";
            productTitle.Size = new Size(152, 41);
            productTitle.TabIndex = 1;
            productTitle.Text = "label1";
            // 
            // viewButton
            // 
            viewButton.Location = new Point(161, 134);
            viewButton.Name = "viewButton";
            viewButton.Size = new Size(75, 23);
            viewButton.TabIndex = 2;
            viewButton.Text = "View";
            viewButton.UseVisualStyleBackColor = true;
            // 
            // addCartButton
            // 
            addCartButton.Location = new Point(161, 156);
            addCartButton.Name = "addCartButton";
            addCartButton.Size = new Size(75, 23);
            addCartButton.TabIndex = 3;
            addCartButton.Text = "Add cart";
            addCartButton.UseVisualStyleBackColor = true;
            // 
            // ItemDisplay
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(addCartButton);
            Controls.Add(viewButton);
            Controls.Add(productTitle);
            Controls.Add(pictureBox);
            Name = "ItemDisplay";
            Size = new Size(239, 182);
            Load += ItemDisplay_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox;
        private Label productTitle;
        private Button viewButton;
        private Button addCartButton;
    }
}
