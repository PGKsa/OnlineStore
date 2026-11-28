namespace OnlineStore
{
    partial class MainForm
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
            topBar = new Panel();
            panel2 = new Panel();
            sideBar = new Panel();
            mainPanel = new Panel();
            topBar.SuspendLayout();
            SuspendLayout();
            // 
            // topBar
            // 
            topBar.Controls.Add(panel2);
            topBar.Location = new Point(2, 1);
            topBar.Name = "topBar";
            topBar.Size = new Size(580, 53);
            topBar.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Location = new Point(590, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(211, 193);
            panel2.TabIndex = 1;
            // 
            // sideBar
            // 
            sideBar.Location = new Point(588, 1);
            sideBar.Name = "sideBar";
            sideBar.Size = new Size(212, 449);
            sideBar.TabIndex = 1;
            // 
            // mainPanel
            // 
            mainPanel.Location = new Point(2, 60);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(580, 390);
            mainPanel.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(mainPanel);
            Controls.Add(sideBar);
            Controls.Add(topBar);
            Name = "MainForm";
            Text = "MainForm";
            topBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel sideBar;
        private Panel panel3;
        private Panel mainPanel;
        private Panel topBar;
    }
}