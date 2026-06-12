using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms
{
    public class DashboardPanel : UserControl
    {
        public DashboardPanel()
        {
            this.BackColor = UITheme.Background;
            this.Padding = new Padding(10);
            BuildUI();
        }

        private void BuildUI()
        {
            var callService = ServiceLocator.Get<ICallService>();
            var taskService = ServiceLocator.Get<ITaskService>();
            var opportunityService = ServiceLocator.Get<IOpportunityService>();
            var customerService = ServiceLocator.Get<ICustomerService>();
            var offerService = ServiceLocator.Get<IOfferService>();
            var currentUser = ServiceLocator.Get<IAuthService>().GetCurrentUser();

            // Title
            var lblTitle = new Label
            {
                Text = $"Hoş Geldiniz, {currentUser?.FirstName}!",
                Font = UITheme.FontTitle,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", new System.Globalization.CultureInfo("tr-TR")),
                Font = UITheme.FontNormal,
                ForeColor = UITheme.TextSecondary,
                AutoSize = true,
                Location = new Point(0, 40)
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblDate);

            // KPI Cards Row
            int cardY = 80;
            int cardWidth = 200;
            int cardHeight = 110;
            int cardSpacing = 220;

            var todayCalls = callService.GetTodayCallCount();
            var missedCalls = callService.GetMissedCallCountToday();
            var pendingTasks = taskService.GetPendingCount(currentUser?.Id);
            var activeOpps = opportunityService.GetActiveCount();
            var pipelineValue = opportunityService.GetTotalPipelineValue();
            var todaySales = offerService.GetTotalSalesAmount(DateTime.Today, DateTime.Today);

            AddKpiCard("📞 Bugünkü Çağrılar", todayCalls.ToString(), UITheme.Primary, 0, cardY, cardWidth, cardHeight);
            AddKpiCard("📵 Kaçırılan Çağrılar", missedCalls.ToString(), UITheme.Danger, cardSpacing, cardY, cardWidth, cardHeight);
            AddKpiCard("✅ Bekleyen Görevler", pendingTasks.ToString(), UITheme.Warning, cardSpacing * 2, cardY, cardWidth, cardHeight);
            AddKpiCard("💼 Aktif Fırsatlar", activeOpps.ToString(), UITheme.Secondary, cardSpacing * 3, cardY, cardWidth, cardHeight);
            AddKpiCard("💰 Pipeline Değeri", $"{pipelineValue:N0} ₺", UITheme.Info, cardSpacing * 4, cardY, cardWidth, cardHeight);

            // Recent Calls
            int tableY = cardY + cardHeight + 30;
            AddSectionTitle("Son Çağrılar", 0, tableY);
            var recentCallsGrid = CreateRecentCallsGrid(callService);
            recentCallsGrid.Location = new Point(0, tableY + 30);
            recentCallsGrid.Size = new Size(600, 200);
            this.Controls.Add(recentCallsGrid);

            // Recent Customers
            AddSectionTitle("Son Müşteriler", 630, tableY);
            var recentCustomersGrid = CreateRecentCustomersGrid(customerService);
            recentCustomersGrid.Location = new Point(630, tableY + 30);
            recentCustomersGrid.Size = new Size(500, 200);
            this.Controls.Add(recentCustomersGrid);

            // Today's Tasks
            int tasksY = tableY + 250;
            AddSectionTitle("Bugünkü Görevler", 0, tasksY);
            var todayTasksGrid = CreateTodayTasksGrid(taskService, currentUser?.Id);
            todayTasksGrid.Location = new Point(0, tasksY + 30);
            todayTasksGrid.Size = new Size(600, 180);
            this.Controls.Add(todayTasksGrid);

            // Active Opportunities
            AddSectionTitle("Aktif Fırsatlar", 630, tasksY);
            var oppsGrid = CreateOpportunitiesGrid(opportunityService);
            oppsGrid.Location = new Point(630, tasksY + 30);
            oppsGrid.Size = new Size(500, 180);
            this.Controls.Add(oppsGrid);
        }

        private void AddKpiCard(string title, string value, Color color, int x, int y, int w, int h)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = color,
                Cursor = Cursors.Default
            };

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 28f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 20)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = UITheme.FontNormal,
                ForeColor = Color.FromArgb(220, 255, 255, 255),
                AutoSize = true,
                Location = new Point(15, 70)
            };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            this.Controls.Add(card);
        }

        private void AddSectionTitle(string title, int x, int y)
        {
            var lbl = new Label
            {
                Text = title,
                Font = UITheme.FontSubHeader,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(x, y)
            };
            this.Controls.Add(lbl);
        }

        private DataGridView CreateRecentCallsGrid(ICallService callService)
        {
            var dgv = new DataGridView();
            UIHelper.StyleDataGridView(dgv);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Numara", DataPropertyName = "CallerNumber", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Müşteri", DataPropertyName = "CustomerName", Width = 150 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tarih", DataPropertyName = "CallStartTime", Width = 130 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Süre", DataPropertyName = "DurationFormatted", Width = 70 });

            var calls = callService.GetRecentCalls(10);
            foreach (var call in calls)
            {
                dgv.Rows.Add(call.CallerNumber, call.CustomerName ?? "Bilinmiyor",
                    call.CallStartTime.ToString("dd.MM.yyyy HH:mm"), call.DurationFormatted);
            }
            return dgv;
        }

        private DataGridView CreateRecentCustomersGrid(ICustomerService customerService)
        {
            var dgv = new DataGridView();
            UIHelper.StyleDataGridView(dgv);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Müşteri", Width = 180 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Telefon", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tarih", Width = 100 });

            var customers = customerService.GetRecentCustomers(10);
            foreach (var c in customers)
            {
                dgv.Rows.Add(c.DisplayName, c.Phone ?? c.GSM,
                    c.CreatedAt.ToString("dd.MM.yyyy"));
            }
            return dgv;
        }

        private DataGridView CreateTodayTasksGrid(ITaskService taskService, int? userId)
        {
            var dgv = new DataGridView();
            UIHelper.StyleDataGridView(dgv);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Görev", Width = 200 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Müşteri", Width = 150 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Öncelik", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Saat", Width = 80 });

            var tasks = taskService.GetTodayTasks(userId);
            foreach (var t in tasks)
            {
                dgv.Rows.Add(t.Title, t.CustomerName ?? "-",
                    t.Priority.ToString(), t.DueDate.ToString("HH:mm"));
            }
            return dgv;
        }

        private DataGridView CreateOpportunitiesGrid(IOpportunityService oppService)
        {
            var dgv = new DataGridView();
            UIHelper.StyleDataGridView(dgv);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fırsat", Width = 160 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Aşama", Width = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Değer", Width = 100 });

            var opps = oppService.GetActiveOpportunities();
            foreach (var o in opps)
            {
                dgv.Rows.Add(o.Title, o.Stage.ToString(), $"{o.EstimatedValue:N0} ₺");
            }
            return dgv;
        }
    }
}
