using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterForm : Form
    {
        private readonly IRateRepository _repository;
        private readonly IConverterService _converterService;
        private readonly IFavoritesService _favoritesService;

        private DailyRateRecord _latestRecord;
        private Label _lblLatestDate;
        private ComboBox _cmbFrom;
        private ComboBox _cmbTo;
        private TextBox _txtAmount;
        private TextBox _txtResult;
        private Label _lblUnitRate;
        private bool _isUpdating;

        public ConverterForm()
        {
           
        }

        public ConverterForm(
            IRateRepository repository,
            IConverterService converterService,
            IFavoritesService favoritesService) : this()
        {
            _repository = repository;
            _converterService = converterService;
            _favoritesService = favoritesService;

            BuildUi();
            LoadLatestCurrencies();
        }

        private void BuildUi()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.White;

            _lblLatestDate = new Label
            {
                Text = "أحدث تاريخ للأسعار: غير متوفر",
                Location = new Point(24, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            var lblFrom = new Label { Text = "من عملة", Location = new Point(520, 75), AutoSize = true };
            _cmbFrom = new ComboBox { Location = new Point(360, 70), Size = new Size(145, 30), DropDownStyle = ComboBoxStyle.DropDownList };

            var btnSwap = new Button { Text = "تبديل العملات", Location = new Point(235, 69), Size = new Size(110, 32) };
            btnSwap.Click += (s, e) =>
            {
                if (_cmbFrom.SelectedItem == null || _cmbTo.SelectedItem == null) return;
                _isUpdating = true;
                var tmp = _cmbFrom.SelectedItem;
                _cmbFrom.SelectedItem = _cmbTo.SelectedItem;
                _cmbTo.SelectedItem = tmp;
                _isUpdating = false;
                Recalculate();
            };

            var lblTo = new Label { Text = "إلى عملة", Location = new Point(170, 75), AutoSize = true };
            _cmbTo = new ComboBox { Location = new Point(24, 70), Size = new Size(135, 30), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblAmount = new Label { Text = "المبلغ", Location = new Point(520, 130), AutoSize = true };
            _txtAmount = new TextBox { Location = new Point(360, 125), Size = new Size(145, 30), Text = "100" };

            var lblResult = new Label { Text = "المبلغ بعد التحويل", Location = new Point(520, 180), AutoSize = true };
            _txtResult = new TextBox { Location = new Point(360, 175), Size = new Size(200, 30), ReadOnly = true };

            var btnConvert = new Button
            {
                Text = "تحويل",
                Location = new Point(235, 174),
                Size = new Size(110, 32),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConvert.Click += (s, e) => Recalculate();

            var btnAddFav = new Button
            {
                Text = "إضافة للمفضلة",
                Location = new Point(24, 174),
                Size = new Size(195, 32),
                BackColor = Color.FromArgb(15, 118, 110),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddFav.Click += BtnAddFav_Click;

            _lblUnitRate = new Label { Text = "", Location = new Point(24, 235), AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };

            _cmbFrom.SelectedIndexChanged += (s, e) => { if (!_isUpdating) Recalculate(); };
            _cmbTo.SelectedIndexChanged += (s, e) => { if (!_isUpdating) Recalculate(); };
            _txtAmount.TextChanged += (s, e) => { if (!_isUpdating) Recalculate(); };

            Controls.AddRange(new Control[]
            {
                _lblLatestDate, lblFrom, _cmbFrom, btnSwap, lblTo, _cmbTo,
                lblAmount, _txtAmount, lblResult, _txtResult, btnConvert, btnAddFav, _lblUnitRate
            });
        }

        private void LoadLatestCurrencies()
        {
            if (!_repository.LatestDate.HasValue ||
                !_repository.TryGetRecord(_repository.LatestDate.Value, out _latestRecord))
            {
                _lblLatestDate.Text = "أحدث تاريخ للأسعار: لا توجد بيانات";
                return;
            }

            _lblLatestDate.Text = "أحدث تاريخ للأسعار: " + _latestRecord.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

            var codes = _latestRecord.Rates.Keys.OrderBy(k => k).ToArray();
            _isUpdating = true;
            _cmbFrom.Items.Clear();
            _cmbTo.Items.Clear();
            _cmbFrom.Items.AddRange(codes);
            _cmbTo.Items.AddRange(codes);

            if (codes.Contains("USD")) _cmbFrom.SelectedItem = "USD";
            else if (codes.Length > 0) _cmbFrom.SelectedIndex = 0;

            if (codes.Contains("ILS")) _cmbTo.SelectedItem = "ILS";
            else if (codes.Length > 1) _cmbTo.SelectedIndex = 1;
            _isUpdating = false;

            Recalculate();
        }

        public void SetPair(string fromCurrency, string toCurrency)
        {
            if (_cmbFrom.Items.Contains(fromCurrency) && _cmbTo.Items.Contains(toCurrency))
            {
                _isUpdating = true;
                _cmbFrom.SelectedItem = fromCurrency;
                _cmbTo.SelectedItem = toCurrency;
                _isUpdating = false;
                Recalculate();
            }
        }

        private void Recalculate()
        {
            if (_latestRecord == null || _cmbFrom.SelectedItem == null || _cmbTo.SelectedItem == null)
                return;

            if (!decimal.TryParse(_txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) &&
                !decimal.TryParse(_txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                _txtResult.Text = string.Empty;
                _lblUnitRate.Text = "يرجى إدخال مبلغ رقمي صحيح.";
                return;
            }

            if (amount < 0m)
            {
                _txtResult.Text = string.Empty;
                _lblUnitRate.Text = "المبلغ يجب أن يكون غير سالب.";
                return;
            }

            string from = _cmbFrom.SelectedItem.ToString();
            string to = _cmbTo.SelectedItem.ToString();

            decimal unitRate = _converterService.GetUnitRate(from, to, _latestRecord);
            decimal result = _converterService.Convert(amount, from, to, _latestRecord);

            _txtResult.Text = result.ToString("N4", CultureInfo.InvariantCulture);
            _lblUnitRate.Text = $"1 {from} = {unitRate.ToString("N6", CultureInfo.InvariantCulture)} {to}";
        }

        private void BtnAddFav_Click(object sender, EventArgs e)
        {
            if (_cmbFrom.SelectedItem == null || _cmbTo.SelectedItem == null)
                return;

            string from = _cmbFrom.SelectedItem.ToString();
            string to = _cmbTo.SelectedItem.ToString();

            if (from == to)
            {
                MessageBox.Show("يرجى اختيار عملتين مختلفتين.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool added = _favoritesService.Add(from, to);
            MessageBox.Show(
                added ? "تمت إضافة الزوج إلى المفضلة." : "هذا الزوج موجود مسبقاً في المفضلة.",
                "المفضلة",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}