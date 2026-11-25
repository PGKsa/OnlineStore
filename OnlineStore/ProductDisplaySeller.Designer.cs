namespace OnlineStore
{
    partial class ProductDisplaySeller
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
            addCartButton = new Button();
            viewButton = new Button();
            productTitle = new Label();
            productDiscription = new Label();
            SuspendLayout();
            // 
            // addCartButton
            // 
            addCartButton.Location = new Point(429, 32);
            addCartButton.Name = "addCartButton";
            addCartButton.Size = new Size(75, 23);
            addCartButton.TabIndex = 7;
            addCartButton.Text = "Remove";
            addCartButton.UseVisualStyleBackColor = true;
            // 
            // viewButton
            // 
            viewButton.Location = new Point(429, 3);
            viewButton.Name = "viewButton";
            viewButton.Size = new Size(75, 23);
            viewButton.TabIndex = 6;
            viewButton.Text = "Edit";
            viewButton.UseVisualStyleBackColor = true;
            // 
            // productTitle
            // 
            productTitle.Location = new Point(3, 3);
            productTitle.Name = "productTitle";
            productTitle.Size = new Size(157, 55);
            productTitle.TabIndex = 5;
            productTitle.Text = "Title";
            // 
            // productDiscription
            // 
            productDiscription.Location = new Point(163, 3);
            productDiscription.Name = "productDiscription";
            productDiscription.Size = new Size(260, 55);
            productDiscription.TabIndex = 8;
            productDiscription.Text = "Discription";
            // 
            // ProductDisplaySeller
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(productDiscription);
            Controls.Add(addCartButton);
            Controls.Add(viewButton);
            Controls.Add(productTitle);
            Name = "ProductDisplaySeller";
            Size = new Size(507, 61);
            ResumeLayout(false);
        }

        #endregion

        private Button addCartButton;
        private Button viewButton;
        private Label productTitle;
        private Label productDiscription;
    }
}
