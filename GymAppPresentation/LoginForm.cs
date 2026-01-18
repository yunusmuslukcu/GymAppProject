using System;
using System.Drawing;
using System.Windows.Forms;
using GymAppBusiness.Abstract;
using System.IO;

namespace GymAppPresentation
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;
        
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;

        public LoginForm(IAuthService authService)
        {
            _authService = authService;
            InitializeComponent();
            SetupForm();
            SetupControls();
        }

        private void SetupForm()
        {
            this.Text = "GymApp - Giris";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 245, 250);
        }

        private void SetupControls()
        {
            // Header Panel
            var headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(450, 80),
                BackColor = Color.FromArgb(63, 81, 181)
            };

            // Logo Icon - Sol tarafta
            try
            {
                string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gym_icon.png");
                if (File.Exists(iconPath))
                {
                    var picLogo = new PictureBox
                    {
                        Image = Image.FromFile(iconPath),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Size = new Size(60, 60),
                        Location = new Point(140, 10),
                        BackColor = Color.Transparent
                    };
                    headerPanel.Controls.Add(picLogo);
                }
            }
            catch { /* Icon yüklenemezse devam et */ }

            // GymApp Title - Ortada
            var lblTitle = new Label
            {
                Text = "GymApp",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(210, 22),
                AutoSize = true
            };
            headerPanel.Controls.Add(lblTitle);
            this.Controls.Add(headerPanel);

            // Form alanlari - Header ALTINDA basla
            int startY = 100;

            // Username
            var lblUsername = new Label
            {
                Text = "Kullanıcı Adı",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(75, startY),
                AutoSize = true
            };
            this.Controls.Add(lblUsername);

            txtUsername = new TextBox
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(75, startY + 25),
                Size = new Size(300, 30),
                MaxLength = 50
            };
            UIHelper.StyleTextBox(txtUsername);
            this.Controls.Add(txtUsername);

            // Password
            var lblPassword = new Label
            {
                Text = "Şifre",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(75, startY + 65),
                AutoSize = true
            };
            this.Controls.Add(lblPassword);

            txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(75, startY + 90),
                Size = new Size(300, 30),
                UseSystemPasswordChar = true,
                MaxLength = 100
            };
            UIHelper.StyleTextBox(txtPassword);
            this.Controls.Add(txtPassword);

            // Login Button
            btnLogin = new Button
            {
                Text = "Giris Yap",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(75, startY + 135),
                Size = new Size(300, 45),
                BackColor = Color.FromArgb(63, 81, 181),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            UIHelper.StyleButton(btnLogin, Color.FromArgb(63, 81, 181), Color.White);
            this.Controls.Add(btnLogin);

            // Error Label
            lblError = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(211, 47, 47),
                Font = new Font("Segoe UI", 9),
                Location = new Point(75, startY + 185),
                Size = new Size(300, 40),
                TextAlign = ContentAlignment.TopCenter,
                Visible = false
            };
            this.Controls.Add(lblError);

            this.AcceptButton = btnLogin;
            txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Kullanici adi bos olamaz.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Sifre bos olamaz.");
                txtPassword.Focus();
                return;
            }

            var result = _authService.Login(username, password);

            if (result.Success)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                ShowError(result.Message);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
