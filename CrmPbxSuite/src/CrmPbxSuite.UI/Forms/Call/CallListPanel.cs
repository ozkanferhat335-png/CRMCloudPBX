using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Call
{
    public class CallListPanel : UserControl
    {
        private DataGridView dgvCalls;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private ComboBox cmbDirection;
        private ComboBox cmbStatus;
        private TextBox txtSearch;
        private Label lblTotal;

        public CallListPanel()
        {
            this.BackColor = UITheme.Background;
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            // Title
            var lblTitle = new Label
            {
                Text = "Çağrı Yönetimi",
                Font = UITheme.FontHeader,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 0)
            };
            this.Controls.Add(lblTitle);

            // Filter panel
            var pnlFilter = new Panel
            {
                Location = new Point(0, 40),
                Size = new Size(1100, 55),
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var lblFrom = new Label { Text = "Başlangıç:", AutoSize = true, Location = new Point(10, 18), Font = UITheme.FontNormal };
            dtpStart = new DateTimePicker { Location = new Point(80, 13), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-7) };

            var lblTo = new Label { Text = "Bitiş:", AutoSize = true, Location = new Point(225, 18), Font = UITheme.FontNormal };
            dtpEnd = new DateTimePicker { Location = new Point(265, 13), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            var lblDir = new Label { Text = "Yön:", AutoSize = true, Location = new Point(410, 18), Font = UITheme.FontNormal };
            cmbDirection = new ComboBox { Location = new Point(445, 13), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDirection.Items.AddRange(new[] { "Tümü", "Gelen", "Giden" });
            cmbDirection.SelectedIndex = 0;

            var lblSt = new Label { Text = "Durum:", AutoSize = true, Location = new Point(570, 18), Font = UITheme.FontNormal };
            cmbStatus = new ComboBox { Location = new Point(615, 13), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Tümü", "Cevaplandı", "Kaçırıldı", "Meşgul" });
            cmbStatus.SelectedIndex = 0;

            var btnFilter = UIHelper.CreateButton("Filtrele", UITheme.Primary, width: 90);
            btnFilter.Location = new Point(740, 12);
            btnFilter.Click += (s, e) => LoadData();

            var btnExport = UIHelper.CreateButton("Excel'e Aktar", UITheme.Secondary, width: 110);
            btnExport.Location = new Point(840, 12);
            btnExport.Click += BtnExport_Click;

            lblTotal = new Label { Text = "Toplam: 0", AutoSize = true, Location = new Point(970, 18), Font = UITheme.FontBold, ForeColor = UITheme.TextSecondary };

            pnlFilter.Controls.AddRange(new Control[]
            { lblFrom, dtpStart, lblTo, dtpEnd, lblDir, cmbDirection, lblSt, cmbStatus, btnFilter, btnExport, lblTotal });
            this.Controls.Add(pnlFilter);

            // Stats row
            var pnlStats = new Panel
            {
                Location = new Point(0, 105),
                Size = new Size(1100, 60),
                BackColor = Color.Transparent
            };

            AddStatCard(pnlStats, "Toplam Çağrı", "0", UITheme.Primary, 0);
            AddStatCard(pnlStats, "Gelen", "0", UITheme.Secondary, 160);
            AddStatCard(pnlStats, "Giden", "0", UITheme.Info, 320);
            AddStatCard(pnlStats, "Kaçırılan", "0", UITheme.Danger, 480);
            this.Controls.Add(pnlStats);

            // Grid
            dgvCalls = new DataGridView
            {
                Location = new Point(0, 175),
                Size = new Size(1100, 500),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            UIHelper.StyleDataGridView(dgvCalls);

            dgvCalls.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tarih/Saat", Width = 130 });
            dgvCalls.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Yön", Width = 70 });
            dgvCalls.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Numara", Width = 130 });
            dgvCalls.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Müşteri", Width = 180 });
            dgvCalls.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", Width = 90 });
            dgvCalls.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Süre", Width = 70 });
            dgvCalls.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Not", Width = 200 });

            dgvCalls.CellDoubleClick += DgvCalls_CellDoubleClick;
            this.Controls.Add(dgvCalls);
        }

        private void AddStatCard(Panel parent, string title, string value, Color color, int x)
        {
            var card = new Panel
            {
                Location = new Point(x, 0),
                Size = new Size(150, 55),
                BackColor = color
            };
            var lblVal = new Label { Text = value, Font = UITheme.FontHeader, ForeColor = Color.White, AutoSize = true, Location = new Point(10, 5) };
            var lblTit = new Label { Text = title, Font = UITheme.FontSmall, ForeColor = Color.FromArgb(200, 255, 255, 255), AutoSize = true, Location = new Point(10, 35) };
            card.Controls.Add(lblVal);
            card.Controls.Add(lblTit);
            parent.Controls.Add(card);
        }

        private void LoadData()
        {
            try
            {
                var callService = ServiceLocator.Get<ICallService>();
                var calls = callService.GetByDateRange(dtpStart.Value.Date, dtpEnd.Value.Date.AddDays(1).AddSeconds(-1));

                dgvCalls.Rows.Clear();
                int total = 0, incoming = 0, outgoing = 0, missed = 0;

                foreach (var call in calls)
                {
                    // Apply direction filter
                    if (cmbDirection.SelectedIndex == 1 && call.Direction != CallDirection.Inbound) continue;
                    if (cmbDirection.SelectedIndex == 2 && call.Direction != CallDirection.Outbound) continue;
                    if (cmbStatus.SelectedIndex == 1 && call.Status != CallStatus.Answered) continue;
                    if (cmbStatus.SelectedIndex == 2 && call.Status != CallStatus.Missed) continue;
                    if (cmbStatus.SelectedIndex == 3 && call.Status != CallStatus.Busy) continue;

                    var dirIcon = call.Direction == CallDirection.Inbound ? "↙ Gelen" : "↗ Giden";
                    var statusText = call.Status.ToString();
                    var number = call.Direction == CallDirection.Inbound ? call.CallerNumber : call.DialedNumber;

                    var rowIdx = dgvCalls.Rows.Add(
                        call.CallStartTime.ToString("dd.MM.yyyy HH:mm"),
                        dirIcon, number,
                        call.CustomerName ?? "Bilinmiyor",
                        statusText, call.DurationFormatted, call.Notes ?? "");

                    // Color missed calls
                    if (call.Status == CallStatus.Missed)
                        dgvCalls.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.Danger;

                    total++;
                    if (call.Direction == CallDirection.Inbound) incoming++;
                    else outgoing++;
                    if (call.Status == CallStatus.Missed) missed++;
                }

                lblTotal.Text = $"Toplam: {total}";

                // Update stat cards
                if (this.Controls.Count > 3 && this.Controls[3] is Panel statsPanel)
                {
                    UpdateStatCard(statsPanel, 0, total.ToString());
                    UpdateStatCard(statsPanel, 1, incoming.ToString());
                    UpdateStatCard(statsPanel, 2, outgoing.ToString());
                    UpdateStatCard(statsPanel, 3, missed.ToString());
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"Veriler yüklenemedi: {ex.Message}");
            }
        }

        private void UpdateStatCard(Panel panel, int index, string value)
        {
            if (index < panel.Controls.Count && panel.Controls[index] is Panel card)
            {
                if (card.Controls.Count > 0 && card.Controls[0] is Label lbl)
                    lbl.Text = value;
            }
        }

        private void DgvCalls_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            // Open call detail or customer card
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            UIHelper.ShowInfo("Excel export özelliği yakında eklenecek.");
        }
    }
}
