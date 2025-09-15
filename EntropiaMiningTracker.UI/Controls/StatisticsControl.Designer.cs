namespace EntropiaMiningTracker.UI.Controls
{
    partial class StatisticsControl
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
            panelDateRange = new Panel();
            btnRefresh = new Button();
            dtpEndDate = new DateTimePicker();
            dtpStartDate = new DateTimePicker();
            lblEndDate = new Label();
            lblStartDate = new Label();
            lblDateRange = new Label();
            dgvStatistics = new DataGridView();
            panelSummary = new Panel();
            lblAverageTime = new Label();
            lblTotalSize = new Label();
            lblTotalClaims = new Label();
            formsPlotResource = new ScottPlot.FormsPlot();
            formsPlotSize = new ScottPlot.FormsPlot();
            tableLayoutPanel.SuspendLayout();
            panelDateRange.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).BeginInit();
            panelSummary.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.ColumnCount = 2;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel.Controls.Add(panelDateRange, 0, 0);
            tableLayoutPanel.Controls.Add(dgvStatistics, 0, 1);
            tableLayoutPanel.Controls.Add(panelSummary, 1, 1);
            tableLayoutPanel.Controls.Add(formsPlotResource, 0, 2);
            tableLayoutPanel.Controls.Add(formsPlotSize, 1, 2);
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Location = new Point(0, 0);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 3;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableLayoutPanel.Size = new Size(800, 600);
            tableLayoutPanel.TabIndex = 0;
            // 
            // panelDateRange
            // 
            tableLayoutPanel.SetColumnSpan(panelDateRange, 2);
            panelDateRange.Controls.Add(btnRefresh);
            panelDateRange.Controls.Add(dtpEndDate);
            panelDateRange.Controls.Add(dtpStartDate);
            panelDateRange.Controls.Add(lblEndDate);
            panelDateRange.Controls.Add(lblStartDate);
            panelDateRange.Controls.Add(lblDateRange);
            panelDateRange.Dock = DockStyle.Fill;
            panelDateRange.Location = new Point(3, 3);
            panelDateRange.Name = "panelDateRange";
            panelDateRange.Size = new Size(794, 54);
            panelDateRange.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(716, 16);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(510, 16);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(200, 23);
            dtpEndDate.TabIndex = 4;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(204, 16);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(200, 23);
            dtpStartDate.TabIndex = 3;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(442, 20);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(62, 15);
            lblEndDate.TabIndex = 2;
            lblEndDate.Text = "End Date:";
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(133, 20);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(65, 15);
            lblStartDate.TabIndex = 1;
            lblStartDate.Text = "Start Date:";
            // 
            // lblDateRange
            // 
            lblDateRange.AutoSize = true;
            lblDateRange.Location = new Point(3, 20);
            lblDateRange.Name = "lblDateRange";
            lblDateRange.Size = new Size(76, 15);
            lblDateRange.TabIndex = 0;
            lblDateRange.Text = "Date Range:";
            // 
            // dgvStatistics
            // 
            dgvStatistics.AllowUserToAddRows = false;
            dgvStatistics.AllowUserToDeleteRows = false;
            dgvStatistics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStatistics.Dock = DockStyle.Fill;
            dgvStatistics.Location = new Point(3, 63);
            dgvStatistics.Name = "dgvStatistics";
            dgvStatistics.ReadOnly = true;
            dgvStatistics.Size = new Size(394, 210);
            dgvStatistics.TabIndex = 1;
            // 
            // panelSummary
            // 
            panelSummary.Controls.Add(lblAverageTime);
            panelSummary.Controls.Add(lblTotalSize);
            panelSummary.Controls.Add(lblTotalClaims);
            panelSummary.Dock = DockStyle.Fill;
            panelSummary.Location = new Point(403, 63);
            panelSummary.Name = "panelSummary";
            panelSummary.Size = new Size(394, 210);
            panelSummary.TabIndex = 2;
            // 
            // lblAverageTime
            // 
            lblAverageTime.AutoSize = true;
            lblAverageTime.Location = new Point(3, 60);
            lblAverageTime.Name = "lblAverageTime";
            lblAverageTime.Size = new Size(85, 15);
            lblAverageTime.TabIndex = 2;
            lblAverageTime.Text = "Average Time:";
            // 
            // lblTotalSize
            // 
            lblTotalSize.AutoSize = true;
            lblTotalSize.Location = new Point(3, 30);
            lblTotalSize.Name = "lblTotalSize";
            lblTotalSize.Size = new Size(63, 15);
            lblTotalSize.TabIndex = 1;
            lblTotalSize.Text = "Total Size:";
            // 
            // lblTotalClaims
            // 
            lblTotalClaims.AutoSize = true;
            lblTotalClaims.Location = new Point(3, 0);
            lblTotalClaims.Name = "lblTotalClaims";
            lblTotalClaims.Size = new Size(80, 15);
            lblTotalClaims.TabIndex = 0;
            lblTotalClaims.Text = "Total Claims:";
            // 
            // formsPlotResource
            // 
            formsPlotResource.Dock = DockStyle.Fill;
            formsPlotResource.Location = new Point(3, 279);
            formsPlotResource.Name = "formsPlotResource";
            formsPlotResource.Size = new Size(394, 318);
            formsPlotResource.TabIndex = 3;
            // 
            // formsPlotSize
            // 
            formsPlotSize.Dock = DockStyle.Fill;
            formsPlotSize.Location = new Point(403, 279);
            formsPlotSize.Name = "formsPlotSize";
            formsPlotSize.Size = new Size(394, 318);
            formsPlotSize.TabIndex = 4;
            // 
            // StatisticsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel);
            Name = "StatisticsControl";
            Size = new Size(800, 600);
            tableLayoutPanel.ResumeLayout(false);
            panelDateRange.ResumeLayout(false);
            panelDateRange.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).EndInit();
            panelSummary.ResumeLayout(false);
            panelSummary.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel;
        private Panel panelDateRange;
        private Button btnRefresh;
        private DateTimePicker dtpEndDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private Label lblStartDate;
        private Label lblDateRange;
        private DataGridView dgvStatistics;
        private Panel panelSummary;
        private Label lblAverageTime;
        private Label lblTotalSize;
        private Label lblTotalClaims;
        private ScottPlot.FormsPlot formsPlotResource;
        private ScottPlot.FormsPlot formsPlotSize;
    }
}