using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlLeft;
        private Panel pnlRight;
        private CheckBox chkRemember;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "CRM PBX Desktop Suite - Giriş";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = UITheme.SidebarBg;

            // Left panel - branding
            pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 380,
                BackColor = UITheme.Primary
            };

            var lblBrand = new Label
            {
                Text = "CRM PBX\nDesktop Suite",
                Font = new Font("Segoe UI", 28f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            var lblVersion = new Label
            {
                Text = "v1.0.0 | Akıllı CRM ve Telefon Entegrasyon Platformu",
                Font = UITheme.FontSmall,
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                AutoSize = false,
                TextAlign = ContentAlignment.BottomCenter,
                Dock = DockStyle.Bottom,
                Height = 40
            };

            pnlLeft.Controls.Add(lblBrand);
            pnlLeft.Controls.Add(lblVersion);

            // Right panel - login form
            pnlRight = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(50, 40, 50, 40)
            };

            lblTitle = new Label
            {
                Text = "Hoş Geldiniz",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(50, 60)
            };

            lblSubtitle = new Label
            {
                Text = "Devam etmek için giriş yapın",
                Font = UITheme.FontNormal,
                ForeColor = UITheme.TextSecondary,
                AutoSize = true,
                Location = new Point(50, 100)
            };

            var lblUser = new Label
            {
                Text = "Kullanıcı Adı",
                Font = UITheme.FontBold,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(50, 150)
            };

            txtUsername = new TextBox
            {
                Location = new Point(50, 175),
                Size = new Size(300, 35),
                Font = UITheme.FontNormal,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "admin"
            };

            var lblPass = new Label
            {
                Text = "Şifre",
                Font = UITheme.FontBold,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(50, 225)
            };

            txtPassword = new TextBox
            {
                Location = new Point(50, 250),
                Size = new Size(300, 35),
                Font = UITheme.FontNormal,
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●',
                Text = "Admin123!"
            };

            chkRemember = new CheckBox
            {
                Text = "Beni Hatırla",
                Font = UITheme.FontNormal,
                ForeColor = UITheme.TextSecondary,
                Location = new Point(50, 300),
                AutoSize = true
            };

            lblError = new Label
            {
                Text = "",
                Font = UITheme.FontNormal,
                ForeColor = UITheme.Danger,
                AutoSize = true,
                Location = new Point(50, 330)
            };

            btnLogin = new Button
            {
                Text = "GİRİŞ YAP",
                Location = new Point(50, 360),
                Size = new Size(300, 45),
                BackColor = UITheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnLogin.Click += BtnLogin_Click;

            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e); };

            pnlRight.Controls.AddRange(new Control[]
            {
                lblTitle, lblSubtitle, lblUser, txtUsername,
                lblPass, txtPassword, chkRemember, lblError, btnLogin
            });

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            btnLogin.Enabled = false;
            btnLogin.Text = "Giriş yapılıyor...";

            try
            {
                var authService = ServiceLocator.Get<IAuthService>();
                authService.Login(txtUsername.Text.Trim(), txtPassword.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                btnLogin.Enabled = true;
                btnLogin.Text = "GİRİŞ YAP";
                txtPassword.Focus();
                txtPassword.SelectAll();
            }
        }
    }
}
