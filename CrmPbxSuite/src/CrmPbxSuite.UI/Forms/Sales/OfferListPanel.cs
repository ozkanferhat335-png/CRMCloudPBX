using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Sales
{
    public class OfferListPanel : UserControl
    {
        private DataGridView dgvOffers;
        private DateTimePicker dtpStart, dtpEnd;
        private Label lblTotal;

        public OfferListPanel()
        {
            this.BackColor = UITheme.Background;
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Teklif Yönetimi",
                Font = UITheme.FontHeader,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 0)
            };
            this.Controls.Add(lblTitle);

            var pnlToolbar = new Panel
            {
                Location = new Point(0, 40),
                Size = new Size(1100, 50),
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var lblFrom = new Label { Text = "Başlangıç:", AutoSize = true, Location = new Point(10, 16), Font = UITheme.FontNormal };
            dtpStart = new DateTimePicker { Location = new Point(80, 12), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            var lblTo = new Label { Text = "Bitiş:", AutoSize = true, Location = new Point(215, 16), Font = UITheme.FontNormal };
            dtpEnd = new DateTimePicker { Location = new Point(250, 12), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            var btnFilter = UIHelper.CreateButton("Filtrele", UITheme.Primary, width: 90);
            btnFilter.Location = new Point(385, 10);
            btnFilter.Click += (s, e) => LoadData();

            var btnNew = UIHelper.CreateButton("+ Yeni Teklif", UITheme.Secondary, width: 120);
            btnNew.Location = new Point(490, 10);
            btnNew.Click += (s, e) =>
            {
                var form = new OfferEditForm(null);
                if (form.ShowDialog() == DialogResult.OK) LoadData();
            };

            lblTotal = new Label { Text = "Toplam: 0 | Tutar: 0 ₺", AutoSize = true, Location = new Point(630, 16), Font = UITheme.FontBold, ForeColor = UITheme.TextSecondary };

            pnlToolbar.Controls.AddRange(new Control[] { lblFrom, dtpStart, lblTo, dtpEnd, btnFilter, btnNew, lblTotal });
            this.Controls.Add(pnlToolbar);

            dgvOffers = new DataGridView
            {
                Location = new Point(0, 100),
                Size = new Size(1100, 580),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            UIHelper.StyleDataGridView(dgvOffers);

            dgvOffers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", Width = 50 });
            dgvOffers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Teklif No", Width = 120 });
            dgvOffers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Müşteri", Width = 180 });
            dgvOffers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tarih", Width = 100 });
            dgvOffers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Geçerlilik", Width = 100 });
            dgvOffers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Toplam", Width = 120 });
            dgvOffers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Para Birimi", Width = 80 });
            dgvOffers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", Width = 90 });
            dgvOffers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Hazırlayan", Width = 120 });

            var ctxMenu = new ContextMenuStrip();
            ctxMenu.Items.Add("Düzenle", null, (s, e) => EditSelected());
            ctxMenu.Items.Add("PDF Oluştur", null, (s, e) => GeneratePdf());
            ctxMenu.Items.Add("E-posta Gönder", null, (s, e) => SendEmail());
            ctxMenu.Items.Add(new ToolStripSeparator());
            ctxMenu.Items.Add("Sil", null, (s, e) => DeleteSelected());
            dgvOffers.ContextMenuStrip = ctxMenu;
            dgvOffers.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            this.Controls.Add(dgvOffers);
        }

        private void LoadData()
        {
            try
            {
                var offerService = ServiceLocator.Get<IOfferService>();
                var offers = offerService.GetByDateRange(dtpStart.Value.Date, dtpEnd.Value.Date.AddDays(1));

                dgvOffers.Rows.Clear();
                int count = 0;
                decimal total = 0;

                foreach (var offer in offers)
                {
                    dgvOffers.Rows.Add(
                        offer.Id, offer.OfferNumber, offer.CustomerName,
                        offer.OfferDate.ToString("dd.MM.yyyy"),
                        offer.ValidUntil.ToString("dd.MM.yyyy"),
                        $"{offer.TotalAmount:N2}", offer.Currency,
                        offer.Status.ToString(), offer.PreparedByUserName ?? "-");

                    if (offer.Status == Core.Enums.OfferStatus.Accepted)
                        dgvOffers.Rows[count].DefaultCellStyle.ForeColor = UITheme.Secondary;
                    else if (offer.Status == Core.Enums.OfferStatus.Rejected)
                        dgvOffers.Rows[count].DefaultCellStyle.ForeColor = UITheme.Danger;
                    else if (offer.Status == Core.Enums.OfferStatus.Expired)
                        dgvOffers.Rows[count].DefaultCellStyle.ForeColor = UITheme.TextMuted;

                    total += offer.TotalAmount;
                    count++;
                }

                lblTotal.Text = $"Toplam: {count} | Tutar: {total:N2} ₺";
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"Teklifler yüklenemedi: {ex.Message}");
            }
        }

        private int GetSelectedId()
        {
            if (dgvOffers.SelectedRows.Count == 0) return -1;
            return (int)dgvOffers.SelectedRows[0].Cells[0].Value;
        }

        private void EditSelected()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            var offerService = ServiceLocator.Get<IOfferService>();
            var offer = offerService.GetWithItems(id);
            var form = new OfferEditForm(offer);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void GeneratePdf()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            try
            {
                var offerService = ServiceLocator.Get<IOfferService>();
                var pdfBytes = offerService.GeneratePdf(id);
                var offer = offerService.GetById(id);
                var savePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"Teklif_{offer.OfferNumber}.pdf");
                File.WriteAllBytes(savePath, pdfBytes);
                UIHelper.ShowSuccess($"PDF oluşturuldu:\n{savePath}");
                System.Diagnostics.Process.Start(savePath);
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"PDF oluşturulamadı: {ex.Message}");
            }
        }

        private void SendEmail()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            var email = Microsoft.VisualBasic.Interaction.InputBox("E-posta adresini girin:", "E-posta Gönder", "");
            if (!string.IsNullOrEmpty(email))
            {
                try
                {
                    ServiceLocator.Get<IOfferService>().SendByEmail(id, email);
                    UIHelper.ShowSuccess("E-posta gönderildi.");
                }
                catch (Exception ex)
                {
                    UIHelper.ShowError($"E-posta gönderilemedi: {ex.Message}");
                }
            }
        }

        private void DeleteSelected()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            if (UIHelper.Confirm("Bu teklifi silmek istiyor musunuz?"))
            {
                ServiceLocator.Get<IOfferService>().Delete(id);
                LoadData();
            }
        }
    }
}
