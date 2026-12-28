using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox _txtUsername;
        private TextBox _txtPassword;
        private Button _btnLogin;

        public LoginForm()
        {
            InitializeComponent();
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "تسجيل الدخول - نظام تحويل العملات";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 270);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "Currency Converter Application\nنظام تحويل العملات",
                Dock = DockStyle.Top,
                Height = 68,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                BackColor = Color.FromArgb(26, 54, 93),
                ForeColor = Color.White
            };

            var lblUser = new Label { Text = "اسم المستخدم", Location = new Point(280, 92), AutoSize = true };
            _txtUsername = new TextBox { Location = new Point(50, 88), Size = new Size(215, 28), Text = "Admin" };

            var lblPass = new Label { Text = "كلمة المرور", Location = new Point(280, 134), AutoSize = true };
            _txtPassword = new TextBox
            {
                Location = new Point(50, 130),
                Size = new Size(215, 28),
                UseSystemPasswordChar = true
            };

            _btnLogin = new Button
            {
                Text = "تسجيل الدخول",
                Location = new Point(50, 185),
                Size = new Size(320, 42),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnLogin.Click += BtnLogin_Click;

            AcceptButton = _btnLogin;
            Controls.AddRange(new Control[] { lblTitle, lblUser, _txtUsername, lblPass, _txtPassword, _btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = (_txtUsername.Text ?? string.Empty).Trim();
            string password = _txtPassword.Text ?? string.Empty;

            if (string.Equals(username, "Admin", StringComparison.OrdinalIgnoreCase) && password == "123")
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة.",
                    "فشل تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                _txtPassword.Clear();
                _txtPassword.Focus();
            }
        }
    }
}