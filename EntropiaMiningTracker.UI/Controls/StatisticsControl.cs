using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Services;
using ScottPlot;
using System.Data;

namespace EntropiaMiningTracker.UI.Controls
{
    public partial class StatisticsControl : UserControl
    {
        private readonly IStatisticsService _statisticsService;
        private readonly ILocalizationService _localizationService;
        private readonly Plot _resourcePlot;
        private readonly Plot _sizePlot;
        private DateTime? _startDate;
        private DateTime? _endDate;

        public StatisticsControl(IStatisticsService statisticsService, ILocalizationService localizationService)
        {
            InitializeComponent();
            _statisticsService = statisticsService;
            _localizationService = localizationService;

            _resourcePlot = new Plot();
            _sizePlot = new Plot();

            InitializeControls();
            InitializePlots();
        }

        private void InitializeControls()
        {
            lblDateRange.Text = _localizationService.GetString("DateRange");
            btnRefresh.Text = _localizationService.GetString("Refresh");
            lblStartDate.Text = _localizationService.GetString("StartDate");
            lblEndDate.Text = _localizationService.GetString("EndDate");

            // Set up date pickers
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.ValueChanged += DatePicker_ValueChanged;
            dtpEndDate.ValueChanged += DatePicker_ValueChanged;

            // Set up data grid
            dgvStatistics.AutoGenerateColumns = false;
            dgvStatistics.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Resource",
                HeaderText = _localizationService.GetString("Resource"),
                DataPropertyName = "Resource"
            });
            dgvStatistics.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Frequency",
                HeaderText = _localizationService.GetString("Frequency"),
                DataPropertyName = "Frequency"
            });
            dgvStatistics.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AverageSize",
                HeaderText = _localizationService.GetString("AverageSize"),
                DataPropertyName = "AverageSize"
            });
            dgvStatistics.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalSize",
                HeaderText = _localizationService.GetString("TotalSize"),
                DataPropertyName = "TotalSize"
            });
        }

        private void InitializePlots()
        {
            // Configure resource distribution plot
            _resourcePlot.Title(_localizationService.GetString("ResourceDistribution"));
            _resourcePlot.YLabel(_localizationService.GetString("Frequency"));
            _resourcePlot.XLabel(_localizationService.GetString("Resource"));

            // Configure size distribution plot
            _sizePlot.Title(_localizationService.GetString("SizeDistribution"));
            _sizePlot.YLabel(_localizationService.GetString("Size"));
            _sizePlot.XLabel(_localizationService.GetString("Resource"));

            // Add plots to form
            formsPlotResource.Plot = _resourcePlot;
            formsPlotSize.Plot = _sizePlot;
        }

        private async void RefreshStatistics()
        {
            try
            {
                var stats = await _statisticsService.GetClaimStatisticsAsync(_startDate, _endDate);
                UpdateUI(stats);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    _localizationService.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateUI(ClaimStatistics stats)
        {
            // Update data grid
            var data = stats.ResourceFrequency.Keys.Select(resource => new
            {
                Resource = resource,
                Frequency = stats.ResourceFrequency[resource],
                AverageSize = stats.AverageSizeByResource[resource].ToString("F2"),
                TotalSize = stats.TotalSizeByResource[resource].ToString("F2")
            }).ToList();

            dgvStatistics.DataSource = data;

            // Update summary labels
            lblTotalClaims.Text = $"{_localizationService.GetString("TotalClaims")}: {stats.TotalClaimCount}";
            lblTotalSize.Text = $"{_localizationService.GetString("TotalSize")}: {stats.TotalClaimSize:F2}";
            lblAverageTime.Text = $"{_localizationService.GetString("AverageTimeBetweenClaims")}: {stats.AverageTimeBetweenClaims.ToString(@"hh\:mm\:ss")}";

            // Update resource distribution plot
            _resourcePlot.Clear();
            var resources = stats.ResourceFrequency.Keys.ToArray();
            var frequencies = stats.ResourceFrequency.Values.Select(v => (double)v).ToArray();
            _resourcePlot.AddBar(frequencies);
            _resourcePlot.XTicks(Enumerable.Range(0, resources.Length).Select(i => (double)i).ToArray(), resources);
            formsPlotResource.Refresh();

            // Update size distribution plot
            _sizePlot.Clear();
            var sizes = stats.AverageSizeByResource.Values.Select(v => (double)v).ToArray();
            _sizePlot.AddBar(sizes);
            _sizePlot.XTicks(Enumerable.Range(0, resources.Length).Select(i => (double)i).ToArray(), resources);
            formsPlotSize.Refresh();
        }

        private void DatePicker_ValueChanged(object? sender, EventArgs e)
        {
            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                if (sender == dtpStartDate)
                    dtpStartDate.Value = dtpEndDate.Value;
                else
                    dtpEndDate.Value = dtpStartDate.Value;
            }

            _startDate = dtpStartDate.Value;
            _endDate = dtpEndDate.Value;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshStatistics();
        }
    }
}