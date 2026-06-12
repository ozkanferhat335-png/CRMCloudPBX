using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Customer
{
    public class CustomerListPanel : UserControl
    {
        private DataGridView dgvCustomers;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private Label lblTotal;

        public CustomerListPanel()
        {
            this.BackColor = UITheme.Background;
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Müşteri Yönetimi",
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

            txtSearch = new TextBox
            {
                Location = new Point(10, 12),
                Size = new Size(280, 28),
                Font = UITheme.FontNormal,
                PlaceholderText = "🔍 Ad, firma, telefon, e-posta ara..."
            };
            txtSearch.TextChanged += (s, e) => LoadData();
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadData(); };

            var lblSt = new Label { Text = "Durum:", AutoSize = true, Location = new Point(305, 16), Font = UITheme.FontNormal };
            cmbStatus = new ComboBox { Location = new Point(350, 12), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Tümü", "Aktif", "Pasif", "Potansiyel", "Bloke" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += (s, e) => LoadData();

            var btnNew = UIHelper.CreateButton("+ Yeni Müşteri", UITheme.Primary, width: 130);
            btnNew.Location = new Point(490, 10);
            btnNew.Click += BtnNew_Click;

            var btnImport = UIHelper.CreateButton("İçe Aktar", UITheme.Secondary, width: 100);
            btnImport.Location = new Point(630, 10);
            btnImport.Click += (s, e) => UIHelper.ShowInfo("İçe aktarma özelliği yakında.");

            var btnExport = UIHelper.CreateButton("Dışa Aktar", UITheme.Info, width: 100);
            btnExport.Location = new Point(740, 10);
            btnExport.Click += (s, e) => UIHelper.ShowInfo("Dışa aktarma özelliği yakında.");

            lblTotal = new Label { Text = "Toplam: 0", AutoSize = true, Location = new Point(860, 16), Font = UITheme.FontBold, ForeColor = UITheme.TextSecondary };

            pnlToolbar.Controls.AddRange(new Control[]
            { txtSearch, lblSt, cmbStatus, btnNew, btnImport, btnExport, lblTotal });
            this.Controls.Add(pnlToolbar);

            // Grid
            dgvCustomers = new DataGridView
            {
                Location = new Point(0, 100),
                Size = new Size(1100, 580),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            UIHelper.StyleDataGridView(dgvCustomers);

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", Width = 50 });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ad Soyad / Firma", Width = 200 });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Telefon", Width = 120 });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "GSM", Width = 120 });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "E-posta", Width = 180 });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", Width = 80 });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kayıt Tarihi", Width = 110 });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Son Görüşme", Width = 110 });

            // Context menu
            var ctxMenu = new ContextMenuStrip();
            ctxMenu.Items.Add("Müşteri Kartı Aç", null, (s, e) => OpenSelectedCustomer());
            ctxMenu.Items.Add("Düzenle", null, (s, e) => EditSelectedCustomer());
            ctxMenu.Items.Add(new ToolStripSeparator());
            ctxMenu.Items.Add("Not Ekle", null, (s, e) => AddNoteToSelected());
            ctxMenu.Items.Add("Görev Oluştur", null, (s, e) => CreateTaskForSelected());
            ctxMenu.Items.Add(new ToolStripSeparator());
            ctxMenu.Items.Add("Sil", null, (s, e) => DeleteSelected());
            dgvCustomers.ContextMenuStrip = ctxMenu;

            dgvCustomers.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenSelectedCustomer(); };
            this.Controls.Add(dgvCustomers);
        }

        private void LoadData()
        {
            try
            {
                var customerService = ServiceLocator.Get<ICustomerService>();
                var searchTerm = txtSearch.Text.Trim();

                var customers = string.IsNullOrEmpty(searchTerm)
                    ? customerService.GetAll()
                    : customerService.Search(searchTerm);

                dgvCustomers.Rows.Clear();
                int count = 0;

                foreach (var c in customers)
                {
                    // Status filter
                    if (cmbStatus.SelectedIndex == 1 && c.Status != Core.Enums.CustomerStatus.Active) continue;
                    if (cmbStatus.SelectedIndex == 2 && c.Status != Core.Enums.CustomerStatus.Passive) continue;
                    if (cmbStatus.SelectedIndex == 3 && c.Status != Core.Enums.CustomerStatus.Potential) continue;
                    if (cmbStatus.SelectedIndex == 4 && c.Status != Core.Enums.CustomerStatus.Blocked) continue;

                    var rowIdx = dgvCustomers.Rows.Add(
                        c.Id, c.FullName, c.Phone ?? "", c.GSM ?? "", c.Email ?? "",
                        c.Status.ToString(),
                        c.CreatedAt.ToString("dd.MM.yyyy"),
                        c.LastContactDate?.ToString("dd.MM.yyyy") ?? "-");

                    // Color by status
                    if (c.Status == Core.Enums.CustomerStatus.Blocked)
                        dgvCustomers.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.Danger;
                    else if (c.Status == Core.Enums.CustomerStatus.Passive)
                        dgvCustomers.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.TextSecondary;

                    count++;
                }

                lblTotal.Text = $"Toplam: {count}";
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"Müşteriler yüklenemedi: {ex.Message}");
            }
        }

        private int GetSelectedCustomerId()
        {
            if (dgvCustomers.SelectedRows.Count == 0) return -1;
            return (int)dgvCustomers.SelectedRows[0].Cells[0].Value;
        }

        private void OpenSelectedCustomer()
        {
            var id = GetSelectedCustomerId();
            if (id < 0) return;
            var form = new CustomerDetailForm(id);
            form.ShowDialog();
            LoadData();
        }

        private void EditSelectedCustomer()
        {
            var id = GetSelectedCustomerId();
            if (id < 0) return;
            var customerService = ServiceLocator.Get<ICustomerService>();
            var customer = customerService.GetById(id);
            var form = new CustomerEditForm(customer);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            var form = new CustomerEditForm(null);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void AddNoteToSelected()
        {
            var id = GetSelectedCustomerId();
            if (id < 0) return;
            var note = Microsoft.VisualBasic.Interaction.InputBox("Notu girin:", "Not Ekle", "");
            if (!string.IsNullOrEmpty(note))
            {
                var customerService = ServiceLocator.Get<ICustomerService>();
                customerService.AddNote(new Core.Entities.CustomerNote
                { CustomerId = id, NoteText = note, NoteType = "Genel" });
                UIHelper.ShowSuccess("Not eklendi.");
            }
        }

        private void CreateTaskForSelected()
        {
            var id = GetSelectedCustomerId();
            if (id < 0) return;
            var customerService = ServiceLocator.Get<ICustomerService>();
            var customer = customerService.GetById(id);
            var form = new Task.TaskEditForm(null, id, customer?.DisplayName);
            form.ShowDialog();
        }

        private void DeleteSelected()
        {
            var id = GetSelectedCustomerId();
            if (id < 0) return;
            if (UIHelper.Confirm("Bu müşteriyi silmek istediğinize emin misiniz?", "Müşteri Sil"))
            {
                var customerService = ServiceLocator.Get<ICustomerService>();
                customerService.Delete(id);
                LoadData();
            }
        }
    }
}
