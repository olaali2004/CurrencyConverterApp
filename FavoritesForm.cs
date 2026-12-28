using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : Form
    {
        private readonly IFavoritesService _favoritesService;
        private readonly Action<string, string> _onUsePair;

        private DataGridView _dgvFavorites;
        private Button _btnUse;
        private Button _btnDelete;

        public FavoritesForm()
        {
            
        }

        public FavoritesForm(IFavoritesService favoritesService, Action<string, string> onUsePair) : this()
        {
            _favoritesService = favoritesService;
            _onUsePair = onUsePair;
            BuildUi();
            BindGrid();
        }

        private void BuildUi()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.White;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 76, Padding = new Padding(16) };
            var lblTitle = new Label
            {
                Text = "التحويلات المفضلة (مؤقتة خلال الجلسة)",
                Location = new Point(16, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold)
            };

            _btnUse = new Button { Text = "استخدام الزوج", Location = new Point(440, 38), Size = new Size(130, 32) };
            _btnDelete = new Button { Text = "حذف المحدد", Location = new Point(300, 38), Size = new Size(130, 32) };

            _btnUse.Click += (s, e) => UseSelectedPair();
            _btnDelete.Click += (s, e) => DeleteSelectedPair();

            pnlTop.Controls.AddRange(new Control[] { lblTitle, _btnUse, _btnDelete });

            _dgvFavorites = new DataGridView
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                ReadOnly = true,
                MultiSelect = false,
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
                RowTemplate = { Height = 32 },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };

            _dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "من عملة", Name = "FromCol", Width = 200 });
            _dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "إلى عملة", Name = "ToCol", Width = 200 });
            _dgvFavorites.CellDoubleClick += DgvFavorites_CellDoubleClick;

            Controls.Add(_dgvFavorites);
            Controls.Add(pnlTop);
        }

        private void BindGrid()
        {
            _dgvFavorites.Rows.Clear();
            foreach (var item in _favoritesService.Items)
            {
                _dgvFavorites.Rows.Add(item.From, item.To);
            }
        }

        private void DgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            _dgvFavorites.ClearSelection();
            _dgvFavorites.Rows[e.RowIndex].Selected = true;
            UseSelectedPair();
        }

        private void UseSelectedPair()
        {
            if (_dgvFavorites.SelectedRows.Count == 0)
                return;

            var row = _dgvFavorites.SelectedRows[0];
            string from = row.Cells["FromCol"].Value?.ToString();
            string to = row.Cells["ToCol"].Value?.ToString();

            if (!string.IsNullOrWhiteSpace(from) && !string.IsNullOrWhiteSpace(to))
            {
                _onUsePair?.Invoke(from, to);
            }
        }

        private void DeleteSelectedPair()
        {
            if (_dgvFavorites.SelectedRows.Count == 0)
                return;

            int index = _dgvFavorites.SelectedRows[0].Index;
            if (_favoritesService.RemoveAt(index))
            {
                BindGrid();
            }
        }
    }
}