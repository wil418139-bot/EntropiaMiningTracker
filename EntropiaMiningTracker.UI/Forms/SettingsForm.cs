namespace EntropiaMiningTracker.UI.Forms
{
    public partial class SettingsForm : Form
    {
        private readonly ISettingsService _settingsService;
        private readonly ILocalizationService _localizationService;

        public SettingsForm(ISettingsService settingsService, ILocalizationService localizationService)
        {
            InitializeComponent();
            _settingsService = settingsService;
            _localizationService = localizationService;
            InitializeForm();
        }

        private void InitializeForm()
        {
            Text = _localizationService.GetString("Settings");
            lblLanguage.Text = _localizationService.GetString("Language");
            lblTheme.Text = _localizationService.GetString("Theme");
            btnSave.Text = _localizationService.GetString("Save");
            btnCancel.Text = _localizationService.GetString("Cancel");

            cboLanguage.Items.AddRange(_localizationService.AvailableCultures);
            cboLanguage.SelectedItem = _settingsService.Language;

            cboTheme.Items.AddRange(new[] { "Light", "Dark" });
            cboTheme.SelectedItem = _settingsService.Theme;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _settingsService.Language = cboLanguage.SelectedItem.ToString()!;
            _settingsService.Theme = cboTheme.SelectedItem.ToString()!;
            _settingsService.SaveSettings();
            MessageBox.Show(
                _localizationService.GetString("SettingsSaved"),
                _localizationService.GetString("Success"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}