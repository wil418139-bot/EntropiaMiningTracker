using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Services;

namespace EntropiaMiningTracker.UI.Controls
{
    public partial class ClaimInfoControl : UserControl
    {
        private readonly ILocalizationService _localizationService;
        private ClaimInfo? _currentClaim;

        public ClaimInfoControl(ILocalizationService localizationService)
        {
            InitializeComponent();
            _localizationService = localizationService;
            InitializeLabels();
        }

        private void InitializeLabels()
        {
            lblResourceTitle.Text = _localizationService.GetString("Resource");
            lblSizeTitle.Text = _localizationService.GetString("Size");
            lblPositionTitle.Text = _localizationService.GetString("Position");
            lblDetectedTitle.Text = _localizationService.GetString("DetectedAt");
            lblVerifiedTitle.Text = _localizationService.GetString("Verified");
            btnVerify.Text = _localizationService.GetString("Verify");
        }

        public void UpdateClaimInfo(ClaimInfo claim)
        {
            _currentClaim = claim;

            lblResourceValue.Text = claim.Resource;
            lblSizeValue.Text = claim.Size.ToString("F2");
            lblPositionValue.Text = $"({claim.Location.X:F2}, {claim.Location.Y:F2}, {claim.Location.Z:F2})";
            lblDetectedValue.Text = claim.DetectedAt.ToLocalTime().ToString("g");
            lblVerifiedValue.Text = claim.IsVerified ? "✓" : "✗";
            
            if (claim.IsVerified)
            {
                btnVerify.Enabled = false;
            }

            picClaimImage.ImageLocation = claim.ImagePath;
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (_currentClaim != null)
            {
                _currentClaim.IsVerified = true;
                lblVerifiedValue.Text = "✓";
                btnVerify.Enabled = false;
            }
        }
    }
}