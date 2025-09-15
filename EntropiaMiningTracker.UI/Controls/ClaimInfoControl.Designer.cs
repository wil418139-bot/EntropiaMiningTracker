namespace EntropiaMiningTracker.UI.Controls
{
    partial class ClaimInfoControl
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
            tableLayoutPanel = new TableLayoutPanel();
            lblResourceTitle = new Label();
            lblResourceValue = new Label();
            lblSizeTitle = new Label();
            lblSizeValue = new Label();
            lblPositionTitle = new Label();
            lblPositionValue = new Label();
            lblDetectedTitle = new Label();
            lblDetectedValue = new Label();
            lblVerifiedTitle = new Label();
            lblVerifiedValue = new Label();
            btnVerify = new Button();
            picClaimImage = new PictureBox();
            tableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picClaimImage).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.ColumnCount = 2;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel.Controls.Add(lblResourceTitle, 0, 0);
            tableLayoutPanel.Controls.Add(lblResourceValue, 1, 0);
            tableLayoutPanel.Controls.Add(lblSizeTitle, 0, 1);
            tableLayoutPanel.Controls.Add(lblSizeValue, 1, 1);
            tableLayoutPanel.Controls.Add(lblPositionTitle, 0, 2);
            tableLayoutPanel.Controls.Add(lblPositionValue, 1, 2);
            tableLayoutPanel.Controls.Add(lblDetectedTitle, 0, 3);
            tableLayoutPanel.Controls.Add(lblDetectedValue, 1, 3);
            tableLayoutPanel.Controls.Add(lblVerifiedTitle, 0, 4);
            tableLayoutPanel.Controls.Add(lblVerifiedValue, 1, 4);
            tableLayoutPanel.Controls.Add(btnVerify, 1, 5);
            tableLayoutPanel.Dock = DockStyle.Top;
            tableLayoutPanel.Location = new Point(0, 0);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 6;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel.Size = new Size(300, 160);
            tableLayoutPanel.TabIndex = 0;
            // 
            // lblResourceTitle
            // 
            lblResourceTitle.AutoSize = true;
            lblResourceTitle.Location = new Point(3, 0);
            lblResourceTitle.Name = "lblResourceTitle";
            lblResourceTitle.Size = new Size(58, 15);
            lblResourceTitle.TabIndex = 0;
            lblResourceTitle.Text = "Resource:";
            // 
            // lblResourceValue
            // 
            lblResourceValue.AutoSize = true;
            lblResourceValue.Location = new Point(93, 0);
            lblResourceValue.Name = "lblResourceValue";
            lblResourceValue.Size = new Size(0, 15);
            lblResourceValue.TabIndex = 1;
            // 
            // lblSizeTitle
            // 
            lblSizeTitle.AutoSize = true;
            lblSizeTitle.Location = new Point(3, 25);
            lblSizeTitle.Name = "lblSizeTitle";
            lblSizeTitle.Size = new Size(30, 15);
            lblSizeTitle.TabIndex = 2;
            lblSizeTitle.Text = "Size:";
            // 
            // lblSizeValue
            // 
            lblSizeValue.AutoSize = true;
            lblSizeValue.Location = new Point(93, 25);
            lblSizeValue.Name = "lblSizeValue";
            lblSizeValue.Size = new Size(0, 15);
            lblSizeValue.TabIndex = 3;
            // 
            // lblPositionTitle
            // 
            lblPositionTitle.AutoSize = true;
            lblPositionTitle.Location = new Point(3, 50);
            lblPositionTitle.Name = "lblPositionTitle";
            lblPositionTitle.Size = new Size(53, 15);
            lblPositionTitle.TabIndex = 4;
            lblPositionTitle.Text = "Position:";
            // 
            // lblPositionValue
            // 
            lblPositionValue.AutoSize = true;
            lblPositionValue.Location = new Point(93, 50);
            lblPositionValue.Name = "lblPositionValue";
            lblPositionValue.Size = new Size(0, 15);
            lblPositionValue.TabIndex = 5;
            // 
            // lblDetectedTitle
            // 
            lblDetectedTitle.AutoSize = true;
            lblDetectedTitle.Location = new Point(3, 75);
            lblDetectedTitle.Name = "lblDetectedTitle";
            lblDetectedTitle.Size = new Size(59, 15);
            lblDetectedTitle.TabIndex = 6;
            lblDetectedTitle.Text = "Detected:";
            // 
            // lblDetectedValue
            // 
            lblDetectedValue.AutoSize = true;
            lblDetectedValue.Location = new Point(93, 75);
            lblDetectedValue.Name = "lblDetectedValue";
            lblDetectedValue.Size = new Size(0, 15);
            lblDetectedValue.TabIndex = 7;
            // 
            // lblVerifiedTitle
            // 
            lblVerifiedTitle.AutoSize = true;
            lblVerifiedTitle.Location = new Point(3, 100);
            lblVerifiedTitle.Name = "lblVerifiedTitle";
            lblVerifiedTitle.Size = new Size(50, 15);
            lblVerifiedTitle.TabIndex = 8;
            lblVerifiedTitle.Text = "Verified:";
            // 
            // lblVerifiedValue
            // 
            lblVerifiedValue.AutoSize = true;
            lblVerifiedValue.Location = new Point(93, 100);
            lblVerifiedValue.Name = "lblVerifiedValue";
            lblVerifiedValue.Size = new Size(0, 15);
            lblVerifiedValue.TabIndex = 9;
            // 
            // btnVerify
            // 
            btnVerify.Location = new Point(93, 128);
            btnVerify.Name = "btnVerify";
            btnVerify.Size = new Size(75, 23);
            btnVerify.TabIndex = 10;
            btnVerify.Text = "Verify";
            btnVerify.UseVisualStyleBackColor = true;
            btnVerify.Click += btnVerify_Click;
            // 
            // picClaimImage
            // 
            picClaimImage.Dock = DockStyle.Fill;
            picClaimImage.Location = new Point(0, 160);
            picClaimImage.Name = "picClaimImage";
            picClaimImage.Size = new Size(300, 200);
            picClaimImage.SizeMode = PictureBoxSizeMode.Zoom;
            picClaimImage.TabIndex = 1;
            picClaimImage.TabStop = false;
            // 
            // ClaimInfoControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(picClaimImage);
            Controls.Add(tableLayoutPanel);
            Name = "ClaimInfoControl";
            Size = new Size(300, 360);
            tableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picClaimImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel;
        private Label lblResourceTitle;
        private Label lblResourceValue;
        private Label lblSizeTitle;
        private Label lblSizeValue;
        private Label lblPositionTitle;
        private Label lblPositionValue;
        private Label lblDetectedTitle;
        private Label lblDetectedValue;
        private Label lblVerifiedTitle;
        private Label lblVerifiedValue;
        private Button btnVerify;
        private PictureBox picClaimImage;
    }
}