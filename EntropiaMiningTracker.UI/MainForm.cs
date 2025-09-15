using System;
using System.Drawing;
using System.Windows.Forms;
using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Services;
using EntropiaMiningTracker.Database.Data;
using EntropiaMiningTracker.Maps.Services;
using EntropiaMiningTracker.OCR.Services;
using EntropiaMiningTracker.Windows.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EntropiaMiningTracker.UI
{
    public partial class MainForm : Form
    {
        private readonly IMapService _mapService;
        private readonly IOcrService _ocrService;
        private readonly MiningTrackerDbContext _dbContext;
        private readonly PositionDetectionService _positionDetectionService;
        private MiningSession? _currentSession;
        private System.Windows.Forms.Timer _positionTimer = new();
        private System.Windows.Forms.Timer _screenshotTimer = new();

        public MainForm(IServiceProvider serviceProvider)
        {
            _mapService = serviceProvider.GetRequiredService<IMapService>();
            _ocrService = serviceProvider.GetRequiredService<IOcrService>();
            _dbContext = serviceProvider.GetRequiredService<MiningTrackerDbContext>();
            _positionDetectionService = serviceProvider.GetRequiredService<PositionDetectionService>();

            InitializeComponent();
            InitializeTimers();
            InitializeEventHandlers();
        }

        private void InitializeComponent()
        {
            // Window properties
            this.Text = "Entropia Mining Tracker";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Main layout
            var mainTableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 2
            };

            // Map panel
            MapPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Stats panel
            StatsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Controls panel
            var controlsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Session panel
            var sessionPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Add buttons to controls panel
            StartSessionButton = new Button
            {
                Text = "Start Session",
                Dock = DockStyle.Top,
                Height = 30
            };

            StopSessionButton = new Button
            {
                Text = "Stop Session",
                Dock = DockStyle.Top,
                Height = 30,
                Enabled = false
            };

            // Add labels to stats panel
            var statsLabel = new Label
            {
                Text = "Session Statistics",
                Dock = DockStyle.Top,
                Height = 30
            };

            // Layout setup
            mainTableLayout.Controls.Add(MapPanel, 0, 0);
            mainTableLayout.Controls.Add(StatsPanel, 1, 0);
            mainTableLayout.Controls.Add(controlsPanel, 0, 1);
            mainTableLayout.Controls.Add(sessionPanel, 1, 1);

            mainTableLayout.SetRowSpan(MapPanel, 1);
            mainTableLayout.SetColumnSpan(MapPanel, 1);

            // Add controls to panels
            controlsPanel.Controls.Add(StopSessionButton);
            controlsPanel.Controls.Add(StartSessionButton);
            StatsPanel.Controls.Add(statsLabel);

            // Set column and row styles
            mainTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            mainTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));

            // Add layout to form
            this.Controls.Add(mainTableLayout);
        }

        private void InitializeTimers()
        {
            _positionTimer.Interval = 1000; // Update position every second
            _positionTimer.Tick += OnPositionTimerTick!;

            _screenshotTimer.Interval = 500; // Check for claims every 500ms
            _screenshotTimer.Tick += OnScreenshotTimerTick!;
        }

        private void InitializeEventHandlers()
        {
            StartSessionButton.Click += OnStartSessionClick!;
            StopSessionButton.Click += OnStopSessionClick!;
            this.FormClosing += OnFormClosing!;
        }

        private void OnStartSessionClick(object sender, EventArgs e)
        {
            _currentSession = new MiningSession
            {
                StartTime = DateTime.Now,
                Planet = "Calypso", // TODO: Make this configurable
                TotalCost = 0,
                TotalValue = 0
            };

            _dbContext.MiningSessions.Add(_currentSession);
            _dbContext.SaveChanges();

            StartSessionButton.Enabled = false;
            StopSessionButton.Enabled = true;

            _positionTimer.Start();
            _screenshotTimer.Start();
        }

        private void OnStopSessionClick(object sender, EventArgs e)
        {
            if (_currentSession != null)
            {
                _currentSession.EndTime = DateTime.Now;
                _dbContext.SaveChanges();
            }

            StopSession();
        }

        private async void OnPositionTimerTick(object sender, EventArgs e)
        {
            var position = await _positionDetectionService.DetectPositionAsync();
            if (position.HasValue)
            {
                _mapService.UpdatePlayerPosition(position.Value);
                
                // Update current drop location if we're in a mining session
                if (_currentSession != null)
                {
                    var dropLocation = new DropLocation
                    {
                        XCoordinate = (decimal)position.Value.X,
                        YCoordinate = (decimal)position.Value.Y,
                        Planet = _currentSession.Planet,
                        Timestamp = DateTime.Now,
                        MiningSessionId = _currentSession.Id,
                        IsActive = true
                    };
                    
                    _currentSession.DropLocations.Add(dropLocation);
                    await _dbContext.SaveChangesAsync();
                }
            }
        }

        private async void OnScreenshotTimerTick(object sender, EventArgs e)
        {
            // TODO: Implement claim detection
            // This would involve capturing the screen and using OCR to detect claims
        }

        private void StopSession()
        {
            _positionTimer.Stop();
            _screenshotTimer.Stop();

            StartSessionButton.Enabled = true;
            StopSessionButton.Enabled = false;

            _currentSession = null;
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (_currentSession != null)
            {
                if (MessageBox.Show("You have an active mining session. Do you want to stop it before closing?",
                    "Active Session", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    OnStopSessionClick(sender, e);
                }
            }

            _positionTimer.Dispose();
            _screenshotTimer.Dispose();
        }

        // Control properties
        public required Panel MapPanel { get; private set; }
        public required Panel StatsPanel { get; private set; }
        public required Button StartSessionButton { get; private set; }
        public required Button StopSessionButton { get; private set; }
    }
}