using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly IRateRepository _repository;
        private readonly IConverterService _converterService;
        private readonly IFavoritesService _favoritesService;
        private readonly IHistoryService _historyService;

        private Panel _pnlSidebar;
        private Panel _pnlContent;
        private Panel _pnlWelcome;
        private Form _activeChildForm;
        private bool _sidebarExpanded = true;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(
            IRateRepository repository,
            IConverterService converterService,
            IFavoritesService favoritesService,
            IHistoryService historyService) : this()
        {
            _repository = repository;
            _converterService = converterService;
            _favoritesService = favoritesService;
            _historyService = historyService;

            BuildShellUi();
            ShowWelcome();
        }

        private void BuildShellUi()
        {
            Text = "Currency Converter Application - نظام تحويل العملات";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Size = new Size(1050, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(26, 54, 93)
            };

            var btnToggle = new Button
            {
                Text = "القائمة",
                Dock = DockStyle.Right,
                Width = 110,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(30, 64, 110)
            };
            btnToggle.Click += (s, e) =>
            {
                _sidebarExpanded = !_sidebarExpanded;
                _pnlSidebar.Width = _sidebarExpanded ? 220 : 68;
            };

            var lblHeader = new Label
            {
                Text = "نظام تحويل العملات",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };

            pnlTop.Controls.Add(lblHeader);
            pnlTop.Controls.Add(btnToggle);

            _pnlSidebar = new Panel
            {
                Dock = DockStyle.Right,
                Width = 220,
                BackColor = Color.FromArgb(241, 245, 249)
            };

            var btnHome = CreateNavButton("الرئيسية", 0);
            var btnRates = CreateNavButton("أسعار العملات", 1);
            var btnConvert = CreateNavButton("تحويل العملات", 2);
            var btnFavorites = CreateNavButton("المفضلة", 3);
            var btnHistory = CreateNavButton("التحليل التاريخي", 4);

            var btnLogout = new Button
            {
                Text = "تسجيل الخروج",
                Dock = DockStyle.Bottom,
                Height = 48,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White
            };
            btnLogout.Click += (s, e) =>
            {
                _favoritesService?.Clear();
                DialogResult = DialogResult.Retry;
                Close();
            };

            _pnlSidebar.Controls.AddRange(new Control[]
            {
                btnHistory, btnFavorites, btnConvert, btnRates, btnHome, btnLogout
            });

            btnHome.Click += (s, e) => ShowWelcome();
            btnRates.Click += (s, e) => OpenChildForm(new RatesForm(_repository));
            btnConvert.Click += (s, e) => OpenConverter(null, null);
            btnFavorites.Click += (s, e) => OpenChildForm(new FavoritesForm(_favoritesService, OpenConverter));
            btnHistory.Click += (s, e) => OpenChildForm(new HistoryForm(_repository, _historyService));

            _pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            _pnlWelcome = new Panel { Dock = DockStyle.Fill };
            var lblWelcome = new Label
            {
                Text = "مرحباً بك في نظام تحويل العملات\nإدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً\nاختر إحدى الوظائف من القائمة الجانبية",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            _pnlWelcome.Controls.Add(lblWelcome);
            _pnlContent.Controls.Add(_pnlWelcome);

            Controls.Add(_pnlContent);
            Controls.Add(_pnlSidebar);
            Controls.Add(pnlTop);
        }

        private Button CreateNavButton(string text, int index)
        {
            return new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 14, 0),
                BackColor = index == 0 ? Color.FromArgb(219, 234, 254) : Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(15, 23, 42)
            };
        }

        private void ShowWelcome()
        {
            if (_activeChildForm != null)
            {
                _activeChildForm.Hide();
            }
            _pnlWelcome.Visible = true;
            _pnlWelcome.BringToFront();
        }

        public void OpenConverter(string fromCurrency, string toCurrency)
        {
            var form = new ConverterForm(_repository, _converterService, _favoritesService);
            if (!string.IsNullOrWhiteSpace(fromCurrency) && !string.IsNullOrWhiteSpace(toCurrency))
            {
                form.SetPair(fromCurrency, toCurrency);
            }
            OpenChildForm(form);
        }

        private void OpenChildForm(Form child)
        {
            _pnlWelcome.Visible = false;

            if (_activeChildForm != null)
            {
                _pnlContent.Controls.Remove(_activeChildForm);
                _activeChildForm.Dispose();
            }

            _activeChildForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            _pnlContent.Controls.Add(child);
            child.Show();
        }
    }
}