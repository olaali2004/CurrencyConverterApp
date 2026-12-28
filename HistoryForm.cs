using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly IRateRepository _repository;
        private readonly IHistoryService _historyService;

        private DateTimePicker _dtpFrom;
        private DateTimePicker _dtpTo;
        private ComboBox _cmbCurrency;
        private Button _btnPlot;
        private Chart _chart;
        private Label _lblStats;

        public HistoryForm()
        {

        }

        public HistoryForm(IRateRepository repository, IHistoryService historyService) : this()
        {
            _repository = repository;
            _historyService = historyService;

            BuildUi();
            PopulateDefaults();
        }

        private void BuildUi()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.White;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 86, Padding = new Padding(12) };

            var lblFrom = new Label { Text = "من تاريخ", Location = new Point(780, 24), AutoSize = true };
            _dtpFrom = new DateTimePicker { Location = new Point(630, 20), Size = new Size(140, 28), Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy" };

            var lblTo = new Label { Text = "إلى تاريخ", Location = new Point(555, 24), AutoSize = true };
            _dtpTo = new DateTimePicker { Location = new Point(405, 20), Size = new Size(140, 28), Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy" };

            var lblCur = new Label { Text = "العملة", Location = new Point(345, 24), AutoSize = true };
            _cmbCurrency = new ComboBox { Location = new Point(235, 20), Size = new Size(100, 28), DropDownStyle = ComboBoxStyle.DropDownList };

            _btnPlot = new Button
            {
                Text = "عرض الرسم",
                Location = new Point(105, 19),
                Size = new Size(115, 30),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnPlot.Click += (s, e) => PlotHistory();

            pnlTop.Controls.AddRange(new Control[] { lblFrom, _dtpFrom, lblTo, _dtpTo, lblCur, _cmbCurrency, _btnPlot });

            _chart = new Chart { Dock = DockStyle.Fill };
            var area = new ChartArea("MainArea");
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "لكل دولار";
            _chart.ChartAreas.Add(area);

            var series = new Series("Rate")
            {
                ChartType = SeriesChartType.Line,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 7,
                BorderWidth = 3
            };
            _chart.Series.Add(series);

            _lblStats = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(241, 245, 249)
            };

            Controls.Add(_chart);
            Controls.Add(_lblStats);
            Controls.Add(pnlTop);
        }

        private void PopulateDefaults()
        {
            var dates = _repository.AvailableDates;
            if (dates.Count > 0)
            {
                _dtpFrom.Format = DateTimePickerFormat.Custom;
                _dtpFrom.CustomFormat = "dd-MM-yyyy";
                _dtpFrom.Value = dates[0];

                _dtpTo.Format = DateTimePickerFormat.Custom;
                _dtpTo.CustomFormat = "dd-MM-yyyy";
                _dtpTo.Value = dates[dates.Count - 1];

                if (_repository.TryGetRecord(dates[dates.Count - 1], out var rec))
                {
                    var codes = rec.Rates.Keys
                        .Where(k => !string.Equals(k, "USD", StringComparison.OrdinalIgnoreCase))
                        .OrderBy(k => k)
                        .ToArray();
                    _cmbCurrency.Items.AddRange(codes);
                    if (codes.Contains("ILS")) _cmbCurrency.SelectedItem = "ILS";
                    else if (codes.Length > 0) _cmbCurrency.SelectedIndex = 0;
                }
            }
        }

        private void PlotHistory()
        {
            if (_cmbCurrency.SelectedItem == null)
                return;

            var records = new List<DailyRateRecord>();
            foreach (var dt in _repository.AvailableDates)
            {
                if (_repository.TryGetRecord(dt, out var rec))
                    records.Add(rec);
            }

            try
            {
                var summary = _historyService.Analyze(
                    records,
                    _cmbCurrency.SelectedItem.ToString(),
                    _dtpFrom.Value.Date,
                    _dtpTo.Value.Date);

                var series = _chart.Series["Rate"];
                series.Points.Clear();

                if (summary.DaysCount == 0)
                {
                    _lblStats.Text = "لا توجد بيانات ضمن الفترة المحددة.";
                    MessageBox.Show("لا توجد بيانات ضمن الفترة المحددة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (var pt in summary.Points)
                {
                    series.Points.AddXY(pt.Date.ToString("dd-MM", CultureInfo.InvariantCulture), (double)pt.Rate);
                }
                var area = _chart.ChartAreas[0];
                area.AxisY.IsStartedFromZero = false;

                if (summary.Points != null && summary.Points.Count > 0)
                {
                    double minVal = (double)summary.MinRate;
                    double maxVal = (double)summary.MaxRate;
                    double padding = Math.Max((maxVal - minVal) * 0.25, 0.01);

                    area.AxisY.Minimum = Math.Floor((minVal - padding) * 100) / 100.0;
                    area.AxisY.Maximum = Math.Ceiling((maxVal + padding) * 100) / 100.0;
                    area.AxisY.Interval = Math.Round((area.AxisY.Maximum - area.AxisY.Minimum) / 3.0, 2);
                }

                area.AxisY.LabelStyle.Format = "0.00";
                _lblStats.Text =
                    $"عدد الأيام: {summary.DaysCount}  |  " +
                    $"أدنى: {summary.MinRate.ToString("N4", CultureInfo.InvariantCulture)}  |  " +
                    $"أعلى: {summary.MaxRate.ToString("N4", CultureInfo.InvariantCulture)}  |  " +
                    $"المتوسط: {summary.AverageRate.ToString("N4", CultureInfo.InvariantCulture)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}   