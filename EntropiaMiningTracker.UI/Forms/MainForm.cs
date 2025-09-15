using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Services;
using EntropiaMiningTracker.Maps.Services;
using EntropiaMiningTracker.Windows.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EntropiaMiningTracker.UI.Forms
{
    public partial class MainForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapService _mapService;
        private readonly PositionDetectionService _positionService;
        private readonly ILocalizationService _localizationService;
        private readonly ISettingsService _settingsService;
        private bool _isMiningSessionActive;

        public required Panel MapPanel { get; init; }
        public required Panel StatsPanel { get; init; }
        public required Button StartSessionButton { get; init; }
        public required Button StopSessionButton { get; init; }

        public MainForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _mapService = serviceProvider.GetRequiredService<IMapService>();
            _positionService = serviceProvider.GetRequiredService<PositionDetectionService>();
            _localizationService = serviceProvider.GetRequiredService<ILocalizationService>();
            _settingsService = serviceProvider.GetRequiredService<ISettingsService>();

            InitializeUI();
            SetupMapControl();
            SetupPositionDetection();
        }

        private void InitializeUI()
        {
            Text = "Entropia Universe Mining Tracker";
            StartSessionButton.Text = _localizationService.GetString("StartMining");
            StopSessionButton.Text = _localizationService.GetString("StopMining");
            StopSessionButton.Enabled = false;
        }

        private void SetupMapControl()
        {
            var mapControl = _mapService.CreateMapControl();
            mapControl.Dock = DockStyle.Fill;
            MapPanel.Controls.Add(mapControl);
        }

        private void SetupPositionDetection()
        {
            _positionService.PositionDetected += (s, position) =>
            {
                if (_isMiningSessionActive)
                {
                    BeginInvoke(() =>
                    {
                        UpdatePosition(position);
                    });
                }
            };
        }

        private void UpdatePosition(Position position)
        {
            // Update map marker and stats
        }

        private void StartSessionButton_Click(object sender, EventArgs e)
        {
            _isMiningSessionActive = true;
            StartSessionButton.Enabled = false;
            StopSessionButton.Enabled = true;
            _positionService.StartDetection();
            MessageBox.Show(
                _localizationService.GetString("MiningSessionStarted"),
                _localizationService.GetString("Success"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void StopSessionButton_Click(object sender, EventArgs e)
        {
            _isMiningSessionActive = false;
            StartSessionButton.Enabled = true;
            StopSessionButton.Enabled = false;
            _positionService.StopDetection();
            MessageBox.Show(
                _localizationService.GetString("MiningSessionStopped"),
                _localizationService.GetString("Success"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void mnuSettings_Click(object sender, EventArgs e)
        {
            var settingsForm = new SettingsForm(_settingsService, _localizationService);
            if (settingsForm.ShowDialog(this) == DialogResult.OK)
            {
                InitializeUI();
            }
        }
    }
}