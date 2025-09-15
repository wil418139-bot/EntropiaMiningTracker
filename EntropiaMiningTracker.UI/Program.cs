using System;
using System.Windows.Forms;
using System.Drawing;
using EntropiaMiningTracker.Core.Services;
using EntropiaMiningTracker.Database.Data;
using EntropiaMiningTracker.Database.Repositories;
using EntropiaMiningTracker.Maps.Services;
using EntropiaMiningTracker.OCR.Services;
using EntropiaMiningTracker.UI.Services;
using EntropiaMiningTracker.Windows.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EntropiaMiningTracker.UI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();
            ConfigureServices(services);

            using (var serviceProvider = services.BuildServiceProvider())
            {
                try
                {
                    // Ensure database is created
                    DbConfiguration.EnsureDatabaseCreated(serviceProvider);

                    // Run the application
                    var mainForm = new MainForm(serviceProvider);
                    Application.Run(mainForm);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while starting the application: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            // Configure database
            services.AddMiningTrackerDatabase("miningtracker.db");

            // Configure OCR service
            services.AddSingleton<IOcrService>(sp => new TesseractOcrService(new OcrConfiguration
            {
                Language = "eng",
                TessdataPath = "tessdata",
                ScaleFactor = 1.0f
            }));

            // Configure screen capture service
            services.AddSingleton<IScreenCaptureService>(sp => new WindowsScreenCaptureService(
                new ScreenCaptureConfiguration
                {
                    GameWindowTitle = "Entropia Universe",
                    MinimumGameWindowSize = new Size(800, 600),
                    CoordinatesRegionOffset = new Rectangle(10, 10, 200, 30)
                }));

            // Configure position detection service
            services.AddSingleton<PositionDetectionService>();

            // Configure map service
            services.AddSingleton<IMapService>(sp => new CustomMapService(new MapConfiguration
            {
                DefaultZoomLevel = 1.0f,
                MapImagesPath = "maps"
            }));

            // Configure localization service
            services.AddSingleton<ILocalizationService, LocalizationService>();

            // Configure settings service
            services.AddSingleton<ISettingsService, SettingsService>();

            // Configure claim service
            services.AddScoped<IClaimRepository, ClaimRepository>();
            services.AddSingleton<ClaimDetectionService>();
            services.AddSingleton<IClaimService, ClaimService>();
        }
    }
}