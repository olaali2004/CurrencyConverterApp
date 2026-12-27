using System;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            var culture = new System.Globalization.CultureInfo("en-GB");
            culture.DateTimeFormat.Calendar = new System.Globalization.GregorianCalendar();
            System.Threading.Thread.CurrentThread.CurrentCulture = culture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IRateRepository repository = new JsonRateRepository();
            IConverterService converterService = new CurrencyConverterService();
            IFavoritesService favoritesService = new MemoryFavoritesService();
            IHistoryService historyService = new HistoryAnalysisService();

            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            repository.LoadDirectory(dataFolder, out _);

            while (true)
            {
                using (var loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                        break;
                }

                favoritesService.Clear();

                using (var mainForm = new MainForm(repository, converterService, favoritesService, historyService))
                {
                    DialogResult result = mainForm.ShowDialog();
                    if (result != DialogResult.Retry) // Retry = تسجيل خروج والعودة للدخول
                        break;
                }
            }
        }
    }
}