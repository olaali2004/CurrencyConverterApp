using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesForm : Form
    {
        private readonly IRateRepository _repository;

        private ComboBox _cmbDates;
        private Button _btnImport;
        private Label _lblCount;
        private Label _lblStatus;
        private DataGridView _dgvRates;

        public RatesForm()
        {
            
        }

        public RatesForm(IRateRepository repository) : this()
        {
            _repository = repository;
            BuildUi();
            RefreshDates(selectLatest: true);
        }

        private void BuildUi()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.White;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(16) };

            var lblTitle = new Label
            {
                Text = "أسعار العملات اليومية",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold)
            };

            var lblDate = new Label { Text = "التاريخ:", Location = new Point(820, 48), AutoSize = true };
            _cmbDates = new ComboBox
            {
                Location = new Point(640, 44),
                Size = new Size(170, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbDates.SelectedIndexChanged += (s, e) => BindSelectedDate();

            _btnImport = new Button
            {
                Text = "استيراد JSON",
                Location = new Point(500, 42),
                Size = new Size(125, 32),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnImport.Click += BtnImport_Click;

            _lblCount = new Label { Text = "عدد العملات: 0", Location = new Point(340, 48), AutoSize = true };
            _lblStatus = new Label { Text = "", Location = new Point(20, 48), AutoSize = true, ForeColor = Color.FromArgb(185, 28, 28) };

            pnlTop.Controls.AddRange(new Control[] { lblTitle, lblDate, _cmbDates, _btnImport, _lblCount, _lblStatus });

            _dgvRates = new DataGridView
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing,
                ColumnHeadersHeight = 36,
                RowTemplate = { Height = 30 },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
             

            _dgvRates.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الرمز", DataPropertyName = "Code", Width = 140 });
            _dgvRates.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "العملة", DataPropertyName = "Name", Width = 280 });
            var colRate = new DataGridViewTextBoxColumn
            {
                HeaderText = "لكل دولار",
                DataPropertyName = "RatePerUsd",
                Width = 180,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleLeft }
            };
            _dgvRates.Columns.Add(colRate);

            Controls.Add(_dgvRates);
            Controls.Add(pnlTop);
        }

        private void RefreshDates(bool selectLatest)
        {
            _cmbDates.Items.Clear();
            foreach (var dt in _repository.AvailableDates)
            {
                _cmbDates.Items.Add(dt.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
            }

            if (_cmbDates.Items.Count > 0)
            {
                _cmbDates.SelectedIndex = selectLatest ? _cmbDates.Items.Count - 1 : 0;
            }
            else
            {
                _dgvRates.DataSource = null;
                _lblCount.Text = "عدد العملات: 0";
                _lblStatus.Text = "لا توجد بيانات أسعار متاحة.";
            }
        }

        private void BindSelectedDate()
        {
            if (_cmbDates.SelectedItem == null)
                return;

            if (!DateTime.TryParseExact(
                    _cmbDates.SelectedItem.ToString(),
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime selectedDate))
            {
                return;
            }

            var rows = _repository.GetTableRows(selectedDate);
            _dgvRates.DataSource = rows;
            _lblCount.Text = $"عدد العملات: {rows.Count}";
            _lblStatus.Text = rows.Count == 0 ? "لا توجد أسعار لهذا التاريخ." : string.Empty;
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog
            {
                Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
                Multiselect = true,
                Title = "اختر ملفات أسعار JSON"
            })
            {
                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                int imported = _repository.ImportFiles(ofd.FileNames, out var errors);
                RefreshDates(selectLatest: true);

                if (errors.Count > 0)
                {
                    MessageBox.Show(
                        $"تم استيراد {imported} ملف بنجاح، مع وجود أخطاء:\n" + string.Join("\n", errors),
                        "نتيجة الاستيراد",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"تم استيراد {imported} ملف بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}