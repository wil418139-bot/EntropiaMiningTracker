namespace EntropiaMiningTracker.UI.Forms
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
            components = new System.ComponentModel.Container();
            mainMenuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            mnuSettings = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            mainTableLayoutPanel = new TableLayoutPanel();
            MapPanel = new Panel();
            rightPanel = new Panel();
            StatsPanel = new Panel();
            controlsPanel = new Panel();
            StopSessionButton = new Button();
            StartSessionButton = new Button();
            mainMenuStrip.SuspendLayout();
            mainTableLayoutPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            controlsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenuStrip
            // 
            mainMenuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            mainMenuStrip.Location = new Point(0, 0);
            mainMenuStrip.Name = "mainMenuStrip";
            mainMenuStrip.Size = new Size(1184, 24);
            mainMenuStrip.TabIndex = 0;
            mainMenuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuSettings, toolStripSeparator1, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // mnuSettings
            // 
            mnuSettings.Name = "mnuSettings";
            mnuSettings.Size = new Size(116, 22);
            mnuSettings.Text = "&Settings";
            mnuSettings.Click += mnuSettings_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(113, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(116, 22);
            exitToolStripMenuItem.Text = "E&xit";
            // 
            // mainTableLayoutPanel
            // 
            mainTableLayoutPanel.ColumnCount = 2;
            mainTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            mainTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            mainTableLayoutPanel.Controls.Add(MapPanel, 0, 0);
            mainTableLayoutPanel.Controls.Add(rightPanel, 1, 0);
            mainTableLayoutPanel.Dock = DockStyle.Fill;
            mainTableLayoutPanel.Location = new Point(0, 24);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 1;
            mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTableLayoutPanel.Size = new Size(1184, 737);
            mainTableLayoutPanel.TabIndex = 1;
            // 
            // MapPanel
            // 
            MapPanel.Dock = DockStyle.Fill;
            MapPanel.Location = new Point(3, 3);
            MapPanel.Name = "MapPanel";
            MapPanel.Size = new Size(822, 731);
            MapPanel.TabIndex = 0;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(StatsPanel);
            rightPanel.Controls.Add(controlsPanel);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(831, 3);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(350, 731);
            rightPanel.TabIndex = 1;
            // 
            // StatsPanel
            // 
            StatsPanel.Dock = DockStyle.Fill;
            StatsPanel.Location = new Point(0, 44);
            StatsPanel.Name = "StatsPanel";
            StatsPanel.Size = new Size(350, 687);
            StatsPanel.TabIndex = 1;
            // 
            // controlsPanel
            // 
            controlsPanel.Controls.Add(StopSessionButton);
            controlsPanel.Controls.Add(StartSessionButton);
            controlsPanel.Dock = DockStyle.Top;
            controlsPanel.Location = new Point(0, 0);
            controlsPanel.Name = "controlsPanel";
            controlsPanel.Size = new Size(350, 44);
            controlsPanel.TabIndex = 0;
            // 
            // StopSessionButton
            // 
            StopSessionButton.Location = new Point(177, 8);
            StopSessionButton.Name = "StopSessionButton";
            StopSessionButton.Size = new Size(165, 28);
            StopSessionButton.TabIndex = 1;
            StopSessionButton.Text = "Stop Mining Session";
            StopSessionButton.UseVisualStyleBackColor = true;
            StopSessionButton.Click += StopSessionButton_Click;
            // 
            // StartSessionButton
            // 
            StartSessionButton.Location = new Point(6, 8);
            StartSessionButton.Name = "StartSessionButton";
            StartSessionButton.Size = new Size(165, 28);
            StartSessionButton.TabIndex = 0;
            StartSessionButton.Text = "Start Mining Session";
            StartSessionButton.UseVisualStyleBackColor = true;
            StartSessionButton.Click += StartSessionButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(mainTableLayoutPanel);
            Controls.Add(mainMenuStrip);
            MainMenuStrip = mainMenuStrip;
            Name = "MainForm";
            Text = "Entropia Universe Mining Tracker";
            mainMenuStrip.ResumeLayout(false);
            mainMenuStrip.PerformLayout();
            mainTableLayoutPanel.ResumeLayout(false);
            rightPanel.ResumeLayout(false);
            controlsPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mainMenuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem mnuSettings;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private TableLayoutPanel mainTableLayoutPanel;
        private Panel rightPanel;
        private Panel controlsPanel;
    }
}