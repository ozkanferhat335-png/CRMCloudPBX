using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Sales
{
    public class OfferEditForm : Form
    {
        private readonly Offer _offer;
        private readonly int? _prefilledCustomerId;
        private readonly string _prefilledCustomerName;
        private bool _isNew;

        private TextBox txtCustomerName, txtCustomerAddress, txtNotes, txtTerms;
        private DateTimePicker dtpOfferDate, dtpValidUntil;
        private ComboBox cmbStatus, cmbCurrency;
        private NumericUpDown numDiscount;
        private DataGridView dgvItems;
        private Label lblSubTotal, lblTax, lblTotal;

        public OfferEditForm(Offer offer, int? customerId = null, string customerName = null)
        {
            _offer = offer;
            _prefilledCustomerId = customerId;
            _prefilledCustomerName = customerName;
            _isNew = offer == null;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _isNew ? "Yeni Teklif" : $"Teklif Düzenle - {_offer?.OfferNumber}";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Header info
            int y = 15, lx = 15, ix = 150, iw = 250;

            var lblCust = new Label { Text = "Müşteri *:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            txtCustomerName = new TextBox { Location = new Point(ix, y), Width = iw, Height = 28, Font = UITheme.FontNormal };
            this.Controls.Add(lblCust); this.Controls.Add(txtCustomerName); y += 35;

            var lblAddr = new Label { Text = "Adres:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            txtCustomerAddress = new TextBox { Location = new Point(ix, y), Width = iw, Height = 28, Font = UITheme.FontNormal };
            this.Controls.Add(lblAddr); this.Controls.Add(txtCustomerAddress); y += 35;

            var lblDate = new Label { Text = "Teklif Tarihi:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            dtpOfferDate = new DateTimePicker { Location = new Point(ix, y), Width = 130, Format = DateTimePickerFormat.Short, Font = UITheme.FontNormal };
            this.Controls.Add(lblDate); this.Controls.Add(dtpOfferDate); y += 35;

            var lblValid = new Label { Text = "Geçerlilik:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            dtpValidUntil = new DateTimePicker { Location = new Point(ix, y), Width = 130, Format = DateTimePickerFormat.Short, Font = UITheme.FontNormal };
            dtpValidUntil.Value = DateTime.Now.AddDays(30);
            this.Controls.Add(lblValid); this.Controls.Add(dtpValidUntil); y += 35;

            // Right column
            var lblStatus = new Label { Text = "Durum:", AutoSize = true, Location = new Point(450, 15 + 5), Font = UITheme.FontNormal };
            cmbStatus = new ComboBox { Location = new Point(530, 15), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.FontNormal };
            cmbStatus.Items.AddRange(new[] { "Taslak", "Gönderildi", "Kabul Edildi", "Reddedildi", "Süresi Doldu" });
            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(lblStatus); this.Controls.Add(cmbStatus);

            var lblCurr = new Label { Text = "Para Birimi:", AutoSize = true, Location = new Point(450, 55 + 5), Font = UITheme.FontNormal };
            cmbCurrency = new ComboBox { Location = new Point(530, 55), Width = 80, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.FontNormal };
            cmbCurrency.Items.AddRange(new[] { "TRY", "USD", "EUR", "GBP" });
            cmbCurrency.SelectedIndex = 0;
            this.Controls.Add(lblCurr); this.Controls.Add(cmbCurrency);

            var lblDisc = new Label { Text = "İndirim (₺):", AutoSize = true, Location = new Point(450, 95 + 5), Font = UITheme.FontNormal };
            numDiscount = new NumericUpDown { Location = new Point(530, 95), Width = 100, Maximum = 9999999, DecimalPlaces = 2, Font = UITheme.FontNormal };
            numDiscount.ValueChanged += (s, e) => RecalculateTotals();
            this.Controls.Add(lblDisc); this.Controls.Add(numDiscount);

            // Items grid
            var lblItems = new Label { Text = "Ürün/Hizmetler:", Font = UITheme.FontSubHeader, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(lx, 160) };
            this.Controls.Add(lblItems);

            var btnAddItem = UIHelper.CreateButton("+ Satır Ekle", UITheme.Secondary, width: 110);
            btnAddItem.Location = new Point(700, 155);
            btnAddItem.Click += BtnAddItem_Click;
            this.Controls.Add(btnAddItem);

            dgvItems = new DataGridView
            {
                Location = new Point(lx, 185),
                Size = new Size(860, 280),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            UIHelper.StyleDataGridView(dgvItems);
            dgvItems.ReadOnly = false;
            dgvItems.AllowUserToAddRows = false;

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ürün/Hizmet", Width = 200 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Açıklama", Width = 150 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Birim", Width = 60 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Miktar", Width = 70 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Birim Fiyat", Width = 100 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "İndirim%", Width = 70 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "KDV%", Width = 60 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Toplam", Width = 100, ReadOnly = true });

            var btnDelItem = UIHelper.CreateButton("Satır Sil", UITheme.Danger, width: 90);
            btnDelItem.Location = new Point(700, 470);
            btnDelItem.Click += (s, e) =>
            {
                if (dgvItems.SelectedRows.Count > 0)
                {
                    dgvItems.Rows.RemoveAt(dgvItems.SelectedRows[0].Index);
                    RecalculateTotals();
                }
            };
            this.Controls.Add(btnDelItem);

            dgvItems.CellEndEdit += (s, e) => RecalculateTotals();
            this.Controls.Add(dgvItems);

            // Totals
            lblSubTotal = new Label { Text = "Ara Toplam: 0,00 ₺", Font = UITheme.FontBold, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(600, 475) };
            lblTax = new Label { Text = "KDV: 0,00 ₺", Font = UITheme.FontNormal, ForeColor = UITheme.TextSecondary, AutoSize = true, Location = new Point(600, 498) };
            lblTotal = new Label { Text = "TOPLAM: 0,00 ₺", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = UITheme.Primary, AutoSize = true, Location = new Point(600, 520) };
            this.Controls.Add(lblSubTotal);
            this.Controls.Add(lblTax);
            this.Controls.Add(lblTotal);

            // Notes
            var lblNotes = new Label { Text = "Notlar:", AutoSize = true, Location = new Point(lx, 475), Font = UITheme.FontNormal };
            txtNotes = new TextBox { Location = new Point(lx, 495), Size = new Size(400, 50), Multiline = true, Font = UITheme.FontNormal };
            this.Controls.Add(lblNotes); this.Controls.Add(txtNotes);

            // Buttons
            var btnSave = UIHelper.CreateButton("Kaydet", UITheme.Primary, width: 120);
            btnSave.Location = new Point(640, 620);
            btnSave.Click += BtnSave_Click;

            var btnCancel = UIHelper.CreateButton("İptal", UITheme.Danger, width: 100);
            btnCancel.Location = new Point(770, 620);
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void LoadData()
        {
            if (_prefilledCustomerName != null)
                txtCustomerName.Text = _prefilledCustomerName;
            if (_isNew) return;

            txtCustomerName.Text = _offer.CustomerName ?? "";
            txtCustomerAddress.Text = _offer.CustomerAddress ?? "";
            dtpOfferDate.Value = _offer.OfferDate;
            dtpValidUntil.Value = _offer.ValidUntil;
            cmbStatus.SelectedIndex = (int)_offer.Status - 1;
            cmbCurrency.SelectedItem = _offer.Currency;
            numDiscount.Value = _offer.DiscountAmount;
            txtNotes.Text = _offer.Notes ?? "";

            foreach (var item in _offer.Items)
            {
                dgvItems.Rows.Add(item.ProductName, item.Description ?? "", item.Unit,
                    item.Quantity, item.UnitPrice, item.DiscountPercent, item.TaxRate, item.LineTotal);
            }
            RecalculateTotals();
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            dgvItems.Rows.Add("Yeni Ürün/Hizmet", "", "Adet", 1, 0, 0, 18, 0);
        }

        private void RecalculateTotals()
        {
            decimal subTotal = 0, taxTotal = 0;
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (decimal.TryParse(row.Cells[3].Value?.ToString(), out decimal qty) &&
                    decimal.TryParse(row.Cells[4].Value?.ToString(), out decimal price) &&
                    decimal.TryParse(row.Cells[5].Value?.ToString(), out decimal disc) &&
                    decimal.TryParse(row.Cells[6].Value?.ToString(), out decimal tax))
                {
                    var baseAmt = qty * price;
                    var discAmt = baseAmt * (disc / 100);
                    var afterDisc = baseAmt - discAmt;
                    var taxAmt = afterDisc * (tax / 100);
                    var lineTotal = afterDisc + taxAmt;
                    row.Cells[7].Value = lineTotal.ToString("N2");
                    subTotal += afterDisc;
                    taxTotal += taxAmt;
                }
            }
            var discount = numDiscount.Value;
            var grandTotal = subTotal + taxTotal - discount;
            lblSubTotal.Text = $"Ara Toplam: {subTotal:N2} ₺";
            lblTax.Text = $"KDV: {taxTotal:N2} ₺";
            lblTotal.Text = $"TOPLAM: {grandTotal:N2} ₺";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                UIHelper.ShowError("Müşteri adı zorunludur.");
                return;
            }

            try
            {
                var offerService = ServiceLocator.Get<IOfferService>();
                var offer = _isNew ? new Offer() : _offer;

                offer.CustomerName = txtCustomerName.Text.Trim();
                offer.CustomerAddress = txtCustomerAddress.Text.Trim();
                offer.CustomerId = _prefilledCustomerId ?? _offer?.CustomerId ?? 0;
                offer.OfferDate = dtpOfferDate.Value;
                offer.ValidUntil = dtpValidUntil.Value;
                offer.Status = (OfferStatus)(cmbStatus.SelectedIndex + 1);
                offer.Currency = cmbCurrency.SelectedItem?.ToString() ?? "TRY";
                offer.DiscountAmount = numDiscount.Value;
                offer.Notes = txtNotes.Text.Trim();

                offer.Items.Clear();
                int sortOrder = 0;
                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    var item = new OfferItem
                    {
                        ProductName = row.Cells[0].Value?.ToString() ?? "",
                        Description = row.Cells[1].Value?.ToString() ?? "",
                        Unit = row.Cells[2].Value?.ToString() ?? "Adet",
                        SortOrder = sortOrder++
                    };
                    decimal.TryParse(row.Cells[3].Value?.ToString(), out item.Quantity);
                    decimal.TryParse(row.Cells[4].Value?.ToString(), out item.UnitPrice);
                    decimal.TryParse(row.Cells[5].Value?.ToString(), out item.DiscountPercent);
                    decimal.TryParse(row.Cells[6].Value?.ToString(), out item.TaxRate);
                    offer.Items.Add(item);
                }

                if (_isNew) offerService.Create(offer);
                else offerService.Update(offer);

                UIHelper.ShowSuccess(_isNew ? "Teklif oluşturuldu." : "Teklif güncellendi.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"Kayıt hatası: {ex.Message}");
            }
        }
    }
}
