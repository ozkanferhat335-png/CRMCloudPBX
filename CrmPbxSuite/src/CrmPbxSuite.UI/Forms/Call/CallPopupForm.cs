using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Forms.Customer;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Call
{
    /// <summary>
    /// Gelen arama popup ekranı - ekranın sağ alt köşesinde gösterilir.
    /// </summary>
    public class CallPopupForm : Form
    {
        private readonly string _callerNumber;
        private readonly Customer _customer;
        private readonly int _callLogId;
        private System.Windows.Forms.Timer _autoCloseTimer;
        private int _autoCloseSeconds = 30;
        private Label lblCountdown;

        public CallPopupForm(string callerNumber, Customer customer, int callLogId)
        {
            _callerNumber = callerNumber;
            _customer = customer;
            _callLogId = callLogId;
            InitializeComponent();
            StartAutoClose();
        }

        private void InitializeComponent()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(340, 280);
            this.BackColor = UITheme.SidebarBg;
            this.TopMost = true;
            this.ShowInTaskbar = false;

            // Position at bottom-right
            var screen = Screen.PrimaryScreen.WorkingArea;
            this.Location = new Point(screen.Right - this.Width - 10, screen.Bottom - this.Height - 10);

            // Animate in
            this.Opacity = 0;
            var fadeTimer = new System.Windows.Forms.Timer { Interval = 30 };
            fadeTimer.Tick += (s, e) =>
            {
                this.Opacity += 0.1;
                if (this.Opacity >= 1) fadeTimer.Stop();
            };
            fadeTimer.Start();

            // Header
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = UITheme.Primary
            };

            var lblIncoming = new Label
            {
                Text = "📞 Gelen Arama",
                Font = UITheme.FontSubHeader,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            lblCountdown = new Label
            {
                Text = $"{_autoCloseSeconds}s",
                Font = UITheme.FontSmall,
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                AutoSize = true,
                Location = new Point(270, 18)
            };

            var btnClose = new Button
            {
                Text = "✕",
                Size = new Size(25, 25),
                Location = new Point(310, 12),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnClose.Click += (s, e) => this.Close();

            pnlHeader.Controls.AddRange(new Control[] { lblIncoming, lblCountdown, btnClose });

            // Content
            var pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.SidebarBg,
                Padding = new Padding(15)
            };

            // Caller number
            var lblNumber = new Label
            {
                Text = _callerNumber,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 60)
            };

            // Customer info
            string customerName = _customer != null ? _customer.DisplayName : "Bilinmeyen Arayan";
            string companyName = _customer?.CompanyName ?? "";
            string lastContact = _customer?.LastContactDate.HasValue == true
                ? _customer.LastContactDate.Value.ToString("dd.MM.yyyy")
                : "İlk Arama";

            var lblCustomer = new Label
            {
                Text = customerName,
                Font = UITheme.FontSubHeader,
                ForeColor = _customer != null ? UITheme.PrimaryLight : UITheme.Warning,
                AutoSize = true,
                Location = new Point(15, 100)
            };

            var lblCompany = new Label
            {
                Text = string.IsNullOrEmpty(companyName) ? "" : $"🏢 {companyName}",
                Font = UITheme.FontNormal,
                ForeColor = UITheme.TextMuted,
                AutoSize = true,
                Location = new Point(15, 125)
            };

            var lblLastContact = new Label
            {
                Text = $"📅 Son Görüşme: {lastContact}",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.TextMuted,
                AutoSize = true,
                Location = new Point(15, 148)
            };

            // Action buttons
            var btnOpenCard = new Button
            {
                Text = _customer != null ? "Müşteri Kartı" : "Yeni Müşteri",
                Location = new Point(15, 185),
                Size = new Size(140, 35),
                BackColor = UITheme.Secondary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = UITheme.FontBold,
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnOpenCard.Click += BtnOpenCard_Click;

            var btnAddNote = new Button
            {
                Text = "Not Ekle",
                Location = new Point(165, 185),
                Size = new Size(80, 35),
                BackColor = UITheme.Warning,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = UITheme.FontBold,
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnAddNote.Click += BtnAddNote_Click;

            var btnAddTask = new Button
            {
                Text = "Görev",
                Location = new Point(255, 185),
                Size = new Size(70, 35),
                BackColor = UITheme.Info,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = UITheme.FontBold,
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnAddTask.Click += BtnAddTask_Click;

            pnlContent.Controls.AddRange(new Control[]
            { lblNumber, lblCustomer, lblCompany, lblLastContact, btnOpenCard, btnAddNote, btnAddTask });

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
        }

        private void StartAutoClose()
        {
            _autoCloseTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _autoCloseTimer.Tick += (s, e) =>
            {
                _autoCloseSeconds--;
                lblCountdown.Text = $"{_autoCloseSeconds}s";
                if (_autoCloseSeconds <= 0)
                {
                    _autoCloseTimer.Stop();
                    this.Close();
                }
            };
            _autoCloseTimer.Start();
        }

        private void BtnOpenCard_Click(object sender, EventArgs e)
        {
            _autoCloseTimer?.Stop();
            if (_customer != null)
            {
                var form = new CustomerDetailForm(_customer.Id);
                form.Show();
            }
            else
            {
                var form = new CustomerEditForm(null, _callerNumber);
                form.Show();
            }
            this.Close();
        }

        private void BtnAddNote_Click(object sender, EventArgs e)
        {
            if (_customer == null) { BtnOpenCard_Click(sender, e); return; }
            var note = Microsoft.VisualBasic.Interaction.InputBox(
                "Çağrı notunu girin:", "Not Ekle", "");
            if (!string.IsNullOrEmpty(note))
            {
                var customerService = ServiceLocator.Get<ICustomerService>();
                customerService.AddNote(new Core.Entities.CustomerNote
                {
                    CustomerId = _customer.Id,
                    NoteText = note,
                    NoteType = "Çağrı"
                });
                UIHelper.ShowSuccess("Not eklendi.");
            }
        }

        private void BtnAddTask_Click(object sender, EventArgs e)
        {
            if (_customer == null) { BtnOpenCard_Click(sender, e); return; }
            var taskForm = new Task.TaskEditForm(null, _customer.Id, _customer.DisplayName);
            taskForm.Show();
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _autoCloseTimer?.Stop();
            base.OnFormClosing(e);
        }
    }
}
