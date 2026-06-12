using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Sales
{
    public class SalesPipelinePanel : UserControl
    {
        private Panel pnlPipeline;
        private DataGridView dgvOpportunities;
        private Label lblPipelineValue;

        public SalesPipelinePanel()
        {
            this.BackColor = UITheme.Background;
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Satış Pipeline",
                Font = UITheme.FontHeader,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 0)
            };
            this.Controls.Add(lblTitle);

            // Toolbar
            var pnlToolbar = new Panel
            {
                Location = new Point(0, 40),
                Size = new Size(1100, 50),
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var btnNew = UIHelper.CreateButton("+ Yeni Fırsat", UITheme.Primary, width: 120);
            btnNew.Location = new Point(10, 10);
            btnNew.Click += (s, e) =>
            {
                var form = new OpportunityEditForm(null);
                if (form.ShowDialog() == DialogResult.OK) LoadData();
            };

            lblPipelineValue = new Label
            {
                Text = "Pipeline Değeri: 0 ₺",
                Font = UITheme.FontSubHeader,
                ForeColor = UITheme.Primary,
                AutoSize = true,
                Location = new Point(150, 15)
            };

            pnlToolbar.Controls.Add(btnNew);
            pnlToolbar.Controls.Add(lblPipelineValue);
            this.Controls.Add(pnlToolbar);

            // Pipeline Kanban view
            pnlPipeline = new Panel
            {
                Location = new Point(0, 100),
                Size = new Size(1100, 220),
                BackColor = UITheme.Background,
                AutoScroll = true
            };
            this.Controls.Add(pnlPipeline);

            // Opportunities grid
            var lblGrid = new Label
            {
                Text = "Tüm Fırsatlar",
                Font = UITheme.FontSubHeader,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 330)
            };
            this.Controls.Add(lblGrid);

            dgvOpportunities = new DataGridView
            {
                Location = new Point(0, 360),
                Size = new Size(1100, 320),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            UIHelper.StyleDataGridView(dgvOpportunities);

            dgvOpportunities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", Width = 50 });
            dgvOpportunities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Başlık", Width = 200 });
            dgvOpportunities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Müşteri", Width = 160 });
            dgvOpportunities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Aşama", Width = 100 });
            dgvOpportunities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tahmini Değer", Width = 120 });
            dgvOpportunities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Olasılık", Width = 80 });
            dgvOpportunities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kapanış Tarihi", Width = 110 });
            dgvOpportunities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Atanan", Width = 130 });
            dgvOpportunities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", Width = 80 });

            var ctxMenu = new ContextMenuStrip();
            ctxMenu.Items.Add("Düzenle", null, (s, e) => EditSelected());
            ctxMenu.Items.Add("Kazanıldı", null, (s, e) => MarkWon());
            ctxMenu.Items.Add("Kaybedildi", null, (s, e) => MarkLost());
            ctxMenu.Items.Add(new ToolStripSeparator());
            ctxMenu.Items.Add("Sil", null, (s, e) => DeleteSelected());
            dgvOpportunities.ContextMenuStrip = ctxMenu;
            dgvOpportunities.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            this.Controls.Add(dgvOpportunities);
        }

        private void LoadData()
        {
            try
            {
                var oppService = ServiceLocator.Get<IOpportunityService>();
                var opportunities = oppService.GetActiveOpportunities();
                var pipelineValue = oppService.GetTotalPipelineValue();

                lblPipelineValue.Text = $"Pipeline Değeri: {pipelineValue:N0} ₺";

                // Build Kanban columns
                BuildKanban(opportunities);

                // Fill grid
                dgvOpportunities.Rows.Clear();
                foreach (var opp in opportunities)
                {
                    var rowIdx = dgvOpportunities.Rows.Add(
                        opp.Id, opp.Title, opp.CustomerName,
                        opp.Stage.ToString(), $"{opp.EstimatedValue:N0} ₺",
                        $"%{opp.Probability}",
                        opp.ExpectedCloseDate?.ToString("dd.MM.yyyy") ?? "-",
                        opp.AssignedUserName ?? "-",
                        opp.Status.ToString());

                    if (opp.Stage == OpportunityStage.ClosedWon)
                        dgvOpportunities.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.Secondary;
                    else if (opp.Stage == OpportunityStage.ClosedLost)
                        dgvOpportunities.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.Danger;
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"Veriler yüklenemedi: {ex.Message}");
            }
        }

        private void BuildKanban(System.Collections.Generic.IEnumerable<Core.Entities.Opportunity> opportunities)
        {
            pnlPipeline.Controls.Clear();

            var stages = new[]
            {
                (OpportunityStage.Lead, "Lead", UITheme.TextSecondary),
                (OpportunityStage.Qualified, "Nitelikli", UITheme.Info),
                (OpportunityStage.Proposal, "Teklif", UITheme.Warning),
                (OpportunityStage.Negotiation, "Müzakere", UITheme.Primary),
                (OpportunityStage.ClosedWon, "Kazanıldı", UITheme.Secondary),
                (OpportunityStage.ClosedLost, "Kaybedildi", UITheme.Danger)
            };

            int x = 0;
            int colWidth = 175;

            foreach (var (stage, label, color) in stages)
            {
                var col = new Panel
                {
                    Location = new Point(x, 0),
                    Size = new Size(colWidth - 5, 210),
                    BackColor = Color.White
                };

                var header = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 35,
                    BackColor = color
                };

                int stageCount = 0;
                decimal stageValue = 0;
                foreach (var opp in opportunities)
                {
                    if (opp.Stage == stage) { stageCount++; stageValue += opp.EstimatedValue; }
                }

                var lblHeader = new Label
                {
                    Text = $"{label} ({stageCount})",
                    Font = UITheme.FontBold,
                    ForeColor = Color.White,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                header.Controls.Add(lblHeader);

                var lblValue = new Label
                {
                    Text = $"{stageValue:N0} ₺",
                    Font = UITheme.FontSmall,
                    ForeColor = UITheme.TextSecondary,
                    AutoSize = true,
                    Location = new Point(5, 40)
                };

                col.Controls.Add(header);
                col.Controls.Add(lblValue);

                int cardY = 65;
                foreach (var opp in opportunities)
                {
                    if (opp.Stage != stage || cardY > 190) continue;
                    var card = new Label
                    {
                        Text = $"{opp.Title}\n{opp.EstimatedValue:N0} ₺",
                        Font = UITheme.FontSmall,
                        ForeColor = UITheme.TextPrimary,
                        BackColor = Color.FromArgb(248, 249, 250),
                        Location = new Point(5, cardY),
                        Size = new Size(colWidth - 15, 40),
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(3),
                        Cursor = Cursors.Hand
                    };
                    col.Controls.Add(card);
                    cardY += 45;
                }

                pnlPipeline.Controls.Add(col);
                x += colWidth;
            }
        }

        private int GetSelectedId()
        {
            if (dgvOpportunities.SelectedRows.Count == 0) return -1;
            return (int)dgvOpportunities.SelectedRows[0].Cells[0].Value;
        }

        private void EditSelected()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            var oppService = ServiceLocator.Get<IOpportunityService>();
            var opp = oppService.GetById(id);
            var form = new OpportunityEditForm(opp);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void MarkWon()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            var valueStr = Microsoft.VisualBasic.Interaction.InputBox("Gerçekleşen satış tutarını girin:", "Kazanıldı", "0");
            if (decimal.TryParse(valueStr, out decimal value))
            {
                ServiceLocator.Get<IOpportunityService>().MarkAsWon(id, value);
                LoadData();
            }
        }

        private void MarkLost()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            var reason = Microsoft.VisualBasic.Interaction.InputBox("Kaybetme nedenini girin:", "Kaybedildi", "");
            ServiceLocator.Get<IOpportunityService>().MarkAsLost(id, reason);
            LoadData();
        }

        private void DeleteSelected()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            if (UIHelper.Confirm("Bu fırsatı silmek istiyor musunuz?"))
            {
                ServiceLocator.Get<IOpportunityService>().Delete(id);
                LoadData();
            }
        }
    }
}
