using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Report
{
    public class ReportPanel : UserControl
    {
        private Panel pnlReportContent;
        private ComboBox cmbReportType;
        private DateTimePicker dtpStart, dtpEnd;

        public ReportPanel()
        {
            this.BackColor = UITheme.Background;
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Raporlar",
                Font = UITheme.FontHeader,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 0)
            };
            this.Controls.Add(lblTitle);

            // Report selector
            var pnlSelector = new Panel
            {
                Location = new Point(0, 40),
                Size = new Size(1100, 55),
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var lblType = new Label { Text = "Rapor Türü:", AutoSize = true, Location = new Point(10, 16), Font = UITheme.FontNormal };
            cmbReportType = new ComboBox { Location = new Point(100, 12), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.FontNormal };
            cmbReportType.Items.AddRange(new[]
            {
                "Günlük Çağrı Raporu",
                "Aylık Çağrı Raporu",
                "Müşteri Kazanım Raporu",
                "Satış Dönüşüm Raporu",
                "Operatör Performans Raporu",
                "Pipeline Raporu"
            });
            cmbReportType.SelectedIndex = 0;

            var lblFrom = new Label { Text = "Başlangıç:", AutoSize = true, Location = new Point(340, 16), Font = UITheme.FontNormal };
            dtpStart = new DateTimePicker { Location = new Point(410, 12), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            var lblTo = new Label { Text = "Bitiş:", AutoSize = true, Location = new Point(545, 16), Font = UITheme.FontNormal };
            dtpEnd = new DateTimePicker { Location = new Point(585, 12), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            var btnGenerate = UIHelper.CreateButton("Rapor Oluştur", UITheme.Primary, width: 130);
            btnGenerate.Location = new Point(720, 10);
            btnGenerate.Click += BtnGenerate_Click;

            var btnExport = UIHelper.CreateButton("PDF'e Aktar", UITheme.Secondary, width: 110);
            btnExport.Location = new Point(860, 10);
            btnExport.Click += (s, e) => UIHelper.ShowInfo("PDF export özelliği yakında.");

            pnlSelector.Controls.AddRange(new Control[]
            { lblType, cmbReportType, lblFrom, dtpStart, lblTo, dtpEnd, btnGenerate, btnExport });
            this.Controls.Add(pnlSelector);

            // Report content area
            pnlReportContent = new Panel
            {
                Location = new Point(0, 105),
                Size = new Size(1100, 580),
                BackColor = Color.White,
                AutoScroll = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            this.Controls.Add(pnlReportContent);

            // Show default report
            ShowCallReport();
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            switch (cmbReportType.SelectedIndex)
            {
                case 0: ShowCallReport(); break;
                case 1: ShowMonthlyCallReport(); break;
                case 2: ShowCustomerReport(); break;
                case 3: ShowSalesReport(); break;
                case 4: ShowOperatorReport(); break;
                case 5: ShowPipelineReport(); break;
            }
        }

        private void ShowCallReport()
        {
            pnlReportContent.Controls.Clear();
            var callService = ServiceLocator.Get<ICallService>();

            var lblHeader = new Label
            {
                Text = $"Çağrı Raporu: {dtpStart.Value:dd.MM.yyyy} - {dtpEnd.Value:dd.MM.yyyy}",
                Font = UITheme.FontSubHeader,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(15, 15)
            };
            pnlReportContent.Controls.Add(lblHeader);

            var calls = callService.GetByDateRange(dtpStart.Value.Date, dtpEnd.Value.Date.AddDays(1));
            int total = 0, inbound = 0, outbound = 0, missed = 0;
            int totalDuration = 0;

            foreach (var call in calls)
            {
                total++;
                if (call.Direction == Core.Enums.CallDirection.Inbound) inbound++;
                else outbound++;
                if (call.Status == Core.Enums.CallStatus.Missed) missed++;
                totalDuration += call.DurationSeconds;
            }

            int y = 50;
            AddStatRow(pnlReportContent, "Toplam Çağrı:", total.ToString(), ref y);
            AddStatRow(pnlReportContent, "Gelen Çağrılar:", inbound.ToString(), ref y);
            AddStatRow(pnlReportContent, "Giden Çağrılar:", outbound.ToString(), ref y);
            AddStatRow(pnlReportContent, "Kaçırılan Çağrılar:", missed.ToString(), ref y);
            AddStatRow(pnlReportContent, "Toplam Konuşma Süresi:", TimeSpan.FromSeconds(totalDuration).ToString(@"hh\:mm\:ss"), ref y);
            AddStatRow(pnlReportContent, "Ortalama Konuşma Süresi:", total > 0 ? TimeSpan.FromSeconds(totalDuration / total).ToString(@"mm\:ss") : "00:00", ref y);
            AddStatRow(pnlReportContent, "Cevaplama Oranı:", total > 0 ? $"%{((total - missed) * 100 / total):N0}" : "%0", ref y);

            // Daily breakdown
            y += 20;
            var lblBreakdown = new Label { Text = "Günlük Dağılım:", Font = UITheme.FontSubHeader, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(15, y) };
            pnlReportContent.Controls.Add(lblBreakdown);
            y += 30;

            var dgv = new DataGridView { Location = new Point(15, y), Size = new Size(800, 300) };
            UIHelper.StyleDataGridView(dgv);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tarih", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Toplam", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Gelen", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Giden", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kaçırılan", Width = 80 });

            var stats = callService.GetCallStatsByDay(dtpStart.Value.Date, dtpEnd.Value.Date);
            foreach (var stat in stats)
                dgv.Rows.Add(stat.Key, stat.Value, "-", "-", "-");

            pnlReportContent.Controls.Add(dgv);
        }

        private void ShowMonthlyCallReport()
        {
            pnlReportContent.Controls.Clear();
            var lblHeader = new Label { Text = "Aylık Çağrı Raporu", Font = UITheme.FontSubHeader, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(15, 15) };
            pnlReportContent.Controls.Add(lblHeader);
            // Similar to daily but grouped by month
        }

        private void ShowCustomerReport()
        {
            pnlReportContent.Controls.Clear();
            var customerService = ServiceLocator.Get<ICustomerService>();
            var customers = customerService.GetAll();

            var lblHeader = new Label { Text = "Müşteri Kazanım Raporu", Font = UITheme.FontSubHeader, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(15, 15) };
            pnlReportContent.Controls.Add(lblHeader);

            int y = 50, total = 0, active = 0, passive = 0;
            foreach (var c in customers)
            {
                total++;
                if (c.Status == Core.Enums.CustomerStatus.Active) active++;
                else if (c.Status == Core.Enums.CustomerStatus.Passive) passive++;
            }

            AddStatRow(pnlReportContent, "Toplam Müşteri:", total.ToString(), ref y);
            AddStatRow(pnlReportContent, "Aktif Müşteri:", active.ToString(), ref y);
            AddStatRow(pnlReportContent, "Pasif Müşteri:", passive.ToString(), ref y);
        }

        private void ShowSalesReport()
        {
            pnlReportContent.Controls.Clear();
            var offerService = ServiceLocator.Get<IOfferService>();
            var totalSales = offerService.GetTotalSalesAmount(dtpStart.Value.Date, dtpEnd.Value.Date);

            var lblHeader = new Label { Text = "Satış Dönüşüm Raporu", Font = UITheme.FontSubHeader, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(15, 15) };
            pnlReportContent.Controls.Add(lblHeader);

            int y = 50;
            AddStatRow(pnlReportContent, "Toplam Satış Tutarı:", $"{totalSales:N2} ₺", ref y);
        }

        private void ShowOperatorReport()
        {
            pnlReportContent.Controls.Clear();
            var lblHeader = new Label { Text = "Operatör Performans Raporu", Font = UITheme.FontSubHeader, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(15, 15) };
            pnlReportContent.Controls.Add(lblHeader);
        }

        private void ShowPipelineReport()
        {
            pnlReportContent.Controls.Clear();
            var oppService = ServiceLocator.Get<IOpportunityService>();
            var pipelineValue = oppService.GetTotalPipelineValue();
            var byStage = oppService.GetPipelineByStage();

            var lblHeader = new Label { Text = "Pipeline Raporu", Font = UITheme.FontSubHeader, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(15, 15) };
            pnlReportContent.Controls.Add(lblHeader);

            int y = 50;
            AddStatRow(pnlReportContent, "Toplam Pipeline Değeri:", $"{pipelineValue:N2} ₺", ref y);
            y += 10;
            foreach (var stage in byStage)
                AddStatRow(pnlReportContent, $"{stage.Key}:", $"{stage.Value:N2} ₺", ref y);
        }

        private void AddStatRow(Panel panel, string label, string value, ref int y)
        {
            var lblKey = new Label { Text = label, Font = UITheme.FontBold, ForeColor = UITheme.TextSecondary, AutoSize = true, Location = new Point(15, y) };
            var lblVal = new Label { Text = value, Font = UITheme.FontSubHeader, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(250, y) };
            panel.Controls.Add(lblKey);
            panel.Controls.Add(lblVal);
            y += 32;
        }
    }
}
