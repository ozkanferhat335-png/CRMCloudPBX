using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Business.Services;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.Telephony;
using CrmPbxSuite.UI.Forms.Call;
using CrmPbxSuite.UI.Forms.Customer;
using CrmPbxSuite.UI.Forms.Sales;
using CrmPbxSuite.UI.Forms.Settings;
using CrmPbxSuite.UI.Forms.Task;
using CrmPbxSuite.UI.Forms.Report;
using CrmPbxSuite.UI.Forms.User;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms
{
    public class MainForm : Form
    {
        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlContent;
        private Panel pnlStatusBar;
        private Label lblCurrentPage;
        private Label lblUserInfo;
        private Label lblClock;
        private Label lblTelephonyStatus;
        private System.Windows.Forms.Timer clockTimer;
        private System.Windows.Forms.Timer reminderTimer;
        private TelephonyManager _telephonyManager;
        private Button _activeMenuButton;

        public MainForm()
        {
            InitializeComponent();
            InitializeTelephony();
            StartTimers();
            ShowDashboard();
        }

        private void InitializeComponent()
        {
            this.Text = "CRM PBX Desktop Suite";
            this.Size = new Size(1400, 850);
            this.MinimumSize = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = UITheme.Background;

            // Header
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = UITheme.HeaderHeight,
                BackColor = UITheme.SidebarBg,
                Padding = new Padding(10, 0, 10, 0)
            };

            var lblAppName = new Label
            {
                Text = "CRM PBX Desktop Suite",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(UITheme.SidebarWidth + 20, 18)
            };

            lblCurrentPage = new Label
            {
                Text = "Dashboard",
                Font = UITheme.FontNormal,
                ForeColor = UITheme.TextMuted,
                AutoSize = true,
                Location = new Point(UITheme.SidebarWidth + 20, 40)
            };

            lblTelephonyStatus = new Label
            {
                Text = "● Telefon: Bağlı Değil",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.Danger,
                AutoSize = true,
                Location = new Point(UITheme.SidebarWidth + 300, 22)
            };

            var currentUser = ServiceLocator.Get<IAuthService>().GetCurrentUser();
            lblUserInfo = new Label
            {
                Text = $"👤 {currentUser?.FullName} ({currentUser?.Role})",
                Font = UITheme.FontNormal,
                ForeColor = Color.White,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            lblUserInfo.Location = new Point(pnlHeader.Width - 250, 15);

            lblClock = new Label
            {
                Text = DateTime.Now.ToString("HH:mm:ss"),
                Font = UITheme.FontBold,
                ForeColor = UITheme.PrimaryLight,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            lblClock.Location = new Point(pnlHeader.Width - 100, 15);

            var btnLogout = new Button
            {
                Text = "Çıkış",
                Size = new Size(70, 28),
                BackColor = UITheme.Danger,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = UITheme.FontSmall,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatAppearance = { BorderSize = 0 }
            };
            btnLogout.Location = new Point(pnlHeader.Width - 90, 16);
            btnLogout.Click += (s, e) => Logout();

            pnlHeader.Controls.AddRange(new Control[]
            { lblAppName, lblCurrentPage, lblTelephonyStatus, lblUserInfo, lblClock, btnLogout });

            // Sidebar
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = UITheme.SidebarWidth,
                BackColor = UITheme.SidebarBg
            };

            BuildSidebar();

            // Content area
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.Background,
                Padding = new Padding(20)
            };

            // Status bar
            pnlStatusBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = UITheme.StatusBarHeight,
                BackColor = UITheme.SidebarBg,
                Padding = new Padding(10, 0, 10, 0)
            };

            var lblStatus = new Label
            {
                Text = $"CRM PBX Desktop Suite v1.0.0 | {DateTime.Now:dd.MM.yyyy}",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.TextMuted,
                AutoSize = true,
                Location = new Point(10, 5)
            };
            pnlStatusBar.Controls.Add(lblStatus);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlStatusBar);
        }

        private void BuildSidebar()
        {
            pnlSidebar.Controls.Clear();

            // Logo area
            var pnlLogo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = UITheme.PrimaryDark
            };
            var lblLogo = new Label
            {
                Text = "📞 CRM PBX Suite",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLogo.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(pnlLogo);

            // Menu items
            int yPos = 80;
            AddMenuSection("ANA MENÜ", ref yPos);
            AddMenuButton("🏠  Dashboard", yPos, ShowDashboard); yPos += 42;
            AddMenuButton("👥  Müşteriler", yPos, ShowCustomers); yPos += 42;
            AddMenuButton("📞  Çağrılar", yPos, ShowCalls); yPos += 42;
            AddMenuButton("💼  Satış Pipeline", yPos, ShowSales); yPos += 42;
            AddMenuButton("✅  Görevler", yPos, ShowTasks); yPos += 42;
            AddMenuButton("📄  Teklifler", yPos, ShowOffers); yPos += 42;

            yPos += 10;
            AddMenuSection("RAPORLAR", ref yPos);
            AddMenuButton("📊  Raporlar", yPos, ShowReports); yPos += 42;

            yPos += 10;
            AddMenuSection("YÖNETİM", ref yPos);
            AddMenuButton("👤  Kullanıcılar", yPos, ShowUsers); yPos += 42;
            AddMenuButton("⚙️  Ayarlar", yPos, ShowSettings); yPos += 42;
        }

        private void AddMenuSection(string title, ref int yPos)
        {
            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 7f, FontStyle.Bold),
                ForeColor = UITheme.TextMuted,
                Location = new Point(15, yPos),
                AutoSize = true
            };
            pnlSidebar.Controls.Add(lbl);
            yPos += 20;
        }

        private void AddMenuButton(string text, int yPos, Action clickAction)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(0, yPos),
                Size = new Size(UITheme.SidebarWidth, 40),
                BackColor = UITheme.SidebarBg,
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                FlatStyle = FlatStyle.Flat,
                Font = UITheme.FontSidebar,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = UITheme.SidebarHover }
            };

            btn.Click += (s, e) =>
            {
                SetActiveMenuButton(btn);
                clickAction?.Invoke();
            };

            btn.MouseEnter += (s, e) =>
            {
                if (btn != _activeMenuButton)
                    btn.BackColor = UITheme.SidebarHover;
            };
            btn.MouseLeave += (s, e) =>
            {
                if (btn != _activeMenuButton)
                    btn.BackColor = UITheme.SidebarBg;
            };

            pnlSidebar.Controls.Add(btn);
        }

        private void SetActiveMenuButton(Button btn)
        {
            if (_activeMenuButton != null)
            {
                _activeMenuButton.BackColor = UITheme.SidebarBg;
                _activeMenuButton.ForeColor = Color.FromArgb(200, 255, 255, 255);
            }
            _activeMenuButton = btn;
            btn.BackColor = UITheme.SidebarActive;
            btn.ForeColor = Color.White;
        }

        private void ShowPage(Control page, string title)
        {
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            lblCurrentPage.Text = title;
        }

        private void ShowDashboard() => ShowPage(new DashboardPanel(), "Dashboard");
        private void ShowCustomers() => ShowPage(new CustomerListPanel(), "Müşteriler");
        private void ShowCalls() => ShowPage(new CallListPanel(), "Çağrı Yönetimi");
        private void ShowSales() => ShowPage(new SalesPipelinePanel(), "Satış Pipeline");
        private void ShowTasks() => ShowPage(new TaskListPanel(), "Görev Yönetimi");
        private void ShowOffers() => ShowPage(new OfferListPanel(), "Teklifler");
        private void ShowReports() => ShowPage(new ReportPanel(), "Raporlar");
        private void ShowUsers() => ShowPage(new UserListPanel(), "Kullanıcı Yönetimi");
        private void ShowSettings() => ShowPage(new SettingsPanel(), "Ayarlar");

        private void InitializeTelephony()
        {
            try
            {
                var callService = ServiceLocator.Get<ICallService>();
                _telephonyManager = new TelephonyManager(callService);

                // Subscribe to incoming call event from CallService
                var callServiceImpl = ServiceLocator.Get<CallService>();
                callServiceImpl.IncomingCallDetected += OnIncomingCall;

                // Try to connect based on settings
                var settingRepo = ServiceLocator.Get<Data.Repositories.SettingRepository>();
                var telephonyTypeStr = settingRepo.GetValue("TelephonyType", "5");
                if (int.TryParse(telephonyTypeStr, out int typeInt))
                {
                    var type = (Core.Enums.TelephonyType)typeInt;
                    var comPort = settingRepo.GetValue("ComPort", "COM1");
                    var sipServer = settingRepo.GetValue("SipServer", "");
                    var sipPortStr = settingRepo.GetValue("SipPort", "5060");
                    var sipUser = settingRepo.GetValue("SipUsername", "");
                    var sipPass = settingRepo.GetValue("SipPassword", "");

                    if (!string.IsNullOrEmpty(comPort) || !string.IsNullOrEmpty(sipServer))
                    {
                        _telephonyManager.Initialize(type, sipServer,
                            int.Parse(sipPortStr), sipUser, sipPass, comPort);
                        _telephonyManager.ConnectionStatusChanged += (s, e) =>
                        {
                            this.Invoke((Action)(() =>
                            {
                                lblTelephonyStatus.Text = e.IsConnected
                                    ? $"● Telefon: {_telephonyManager.ProviderName}"
                                    : "● Telefon: Bağlı Değil";
                                lblTelephonyStatus.ForeColor = e.IsConnected
                                    ? UITheme.Secondary : UITheme.Danger;
                            }));
                        };
                        _telephonyManager.Connect();
                    }
                }
            }
            catch (Exception)
            {
                // Telephony is optional - continue without it
            }
        }

        private void OnIncomingCall(object sender, IncomingCallEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.Invoke((Action)(() => OnIncomingCall(sender, e)));
                return;
            }

            // Show call popup
            var popup = new CallPopupForm(e.CallerNumber, e.Customer, e.CallLogId);
            popup.Show(this);
        }

        private void StartTimers()
        {
            // Clock timer
            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
            };
            clockTimer.Start();

            // Reminder timer - check every minute
            reminderTimer = new System.Windows.Forms.Timer { Interval = 60000 };
            reminderTimer.Tick += CheckReminders;
            reminderTimer.Start();
        }

        private void CheckReminders(object sender, EventArgs e)
        {
            try
            {
                var taskService = ServiceLocator.Get<ITaskService>();
                var pendingReminders = taskService.GetPendingReminders();
                foreach (var task in pendingReminders)
                {
                    MessageBox.Show(
                        $"Görev Hatırlatması:\n\n{task.Title}\n\nMüşteri: {task.CustomerName}\nSon Tarih: {task.DueDate:dd.MM.yyyy HH:mm}",
                        "Görev Hatırlatması", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    taskService.MarkReminderSent(task.Id);
                }
            }
            catch { }
        }

        private void Logout()
        {
            if (UIHelper.Confirm("Sistemden çıkmak istediğinize emin misiniz?", "Çıkış"))
            {
                _telephonyManager?.Dispose();
                clockTimer?.Stop();
                reminderTimer?.Stop();
                ServiceLocator.Get<IAuthService>().Logout();
                this.Hide();
                using (var loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() == DialogResult.OK)
                        this.Show();
                    else
                        Application.Exit();
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _telephonyManager?.Dispose();
            clockTimer?.Stop();
            reminderTimer?.Stop();
            base.OnFormClosing(e);
        }
    }
}
