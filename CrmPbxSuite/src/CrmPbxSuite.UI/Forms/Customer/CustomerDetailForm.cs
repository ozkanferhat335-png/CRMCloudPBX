using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Customer
{
    /// <summary>
    /// Müşteri detay kartı - tüm bilgileri ve geçmişi gösterir.
    /// </summary>
    public class CustomerDetailForm : Form
    {
        private readonly int _customerId;
        private Core.Entities.Customer _customer;
        private TabControl tabControl;

        public CustomerDetailForm(int customerId)
        {
            _customerId = customerId;
            InitializeComponent();
            LoadCustomer();
        }

        private void InitializeComponent()
        {
            this.Text = "Müşteri Kartı";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = UITheme.Background;
            this.MinimizeBox = false;
        }

        private void LoadCustomer()
        {
            var customerService = ServiceLocator.Get<ICustomerService>();
            _customer = customerService.GetWithFullDetails(_customerId);
            if (_customer == null) { this.Close(); return; }

            this.Text = $"Müşteri Kartı - {_customer.DisplayName}";
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

            // Header panel
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = UITheme.Primary,
                Padding = new Padding(20, 15, 20, 15)
            };

            var lblName = new Label
            {
                Text = _customer.FullName,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            var lblCompany = new Label
            {
                Text = _customer.CompanyName ?? "",
                Font = UITheme.FontNormal,
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                AutoSize = true,
                Location = new Point(20, 50)
            };

            var lblPhone = new Label
            {
                Text = $"📞 {_customer.Phone ?? _customer.GSM ?? "Telefon yok"}",
                Font = UITheme.FontNormal,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 70)
            };

            var btnEdit = UIHelper.CreateButton("Düzenle", UITheme.Warning, width: 100);
            btnEdit.Location = new Point(850, 35);
            btnEdit.Click += (s, e) =>
            {
                var form = new CustomerEditForm(_customer);
                if (form.ShowDialog() == DialogResult.OK) LoadCustomer();
            };

            var btnNewTask = UIHelper.CreateButton("Görev Ekle", UITheme.Secondary, width: 100);
            btnNewTask.Location = new Point(730, 35);
            btnNewTask.Click += (s, e) =>
            {
                var form = new Task.TaskEditForm(null, _customerId, _customer.DisplayName);
                form.ShowDialog();
                LoadCustomer();
            };

            pnlHeader.Controls.AddRange(new Control[] { lblName, lblCompany, lblPhone, btnEdit, btnNewTask });

            // Tab control
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = UITheme.FontNormal
            };

            tabControl.TabPages.Add(CreateInfoTab());
            tabControl.TabPages.Add(CreateCallsTab());
            tabControl.TabPages.Add(CreateNotesTab());
            tabControl.TabPages.Add(CreateTasksTab());
            tabControl.TabPages.Add(CreateOpportunitiesTab());
            tabControl.TabPages.Add(CreateOffersTab());

            this.Controls.Add(tabControl);
            this.Controls.Add(pnlHeader);
        }

        private TabPage CreateInfoTab()
        {
            var tab = new TabPage("📋 Genel Bilgiler");
            tab.BackColor = Color.White;
            tab.Padding = new Padding(15);

            int y = 20;
            AddInfoRow(tab, "Ad Soyad:", _customer.FullName, ref y);
            AddInfoRow(tab, "Firma:", _customer.CompanyName ?? "-", ref y);
            AddInfoRow(tab, "Telefon:", _customer.Phone ?? "-", ref y);
            AddInfoRow(tab, "GSM:", _customer.GSM ?? "-", ref y);
            AddInfoRow(tab, "E-posta:", _customer.Email ?? "-", ref y);
            AddInfoRow(tab, "Vergi No:", _customer.TaxNumber ?? "-", ref y);
            AddInfoRow(tab, "Vergi Dairesi:", _customer.TaxOffice ?? "-", ref y);
            AddInfoRow(tab, "Müşteri Tipi:", _customer.CustomerType.ToString(), ref y);
            AddInfoRow(tab, "Durum:", _customer.Status.ToString(), ref y);
            AddInfoRow(tab, "Kaynak:", _customer.Source ?? "-", ref y);
            AddInfoRow(tab, "Etiketler:", _customer.Tags ?? "-", ref y);
            AddInfoRow(tab, "Kayıt Tarihi:", _customer.CreatedAt.ToString("dd.MM.yyyy HH:mm"), ref y);

            if (!string.IsNullOrEmpty(_customer.Description))
            {
                y += 10;
                var lblDesc = new Label { Text = "Açıklama:", Font = UITheme.FontBold, ForeColor = UITheme.TextSecondary, AutoSize = true, Location = new Point(20, y) };
                var txtDesc = new TextBox
                {
                    Text = _customer.Description,
                    Location = new Point(160, y),
                    Size = new Size(600, 80),
                    Multiline = true,
                    ReadOnly = true,
                    BorderStyle = BorderStyle.None,
                    BackColor = Color.White,
                    Font = UITheme.FontNormal
                };
                tab.Controls.Add(lblDesc);
                tab.Controls.Add(txtDesc);
            }

            // Addresses
            if (_customer.Addresses?.Count > 0)
            {
                y += 100;
                var lblAddr = new Label { Text = "Adresler:", Font = UITheme.FontSubHeader, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(20, y) };
                tab.Controls.Add(lblAddr);
                y += 25;
                foreach (var addr in _customer.Addresses)
                {
                    var addrText = $"{addr.AddressType}: {addr.Street}, {addr.District}, {addr.City}/{addr.Province}";
                    var lblA = new Label { Text = addrText, Font = UITheme.FontNormal, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(30, y) };
                    tab.Controls.Add(lblA);
                    y += 22;
                }
            }

            return tab;
        }

        private void AddInfoRow(TabPage tab, string label, string value, ref int y)
        {
            var lblKey = new Label { Text = label, Font = UITheme.FontBold, ForeColor = UITheme.TextSecondary, AutoSize = true, Location = new Point(20, y) };
            var lblVal = new Label { Text = value, Font = UITheme.FontNormal, ForeColor = UITheme.TextPrimary, AutoSize = true, Location = new Point(160, y) };
            tab.Controls.Add(lblKey);
            tab.Controls.Add(lblVal);
            y += 28;
        }

        private TabPage CreateCallsTab()
        {
            var tab = new TabPage($"📞 Çağrılar ({_customer.CallLogs?.Count ?? 0})");
            tab.BackColor = Color.White;

            var dgv = new DataGridView { Dock = DockStyle.Fill };
            UIHelper.StyleDataGridView(dgv);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tarih", Width = 130 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Yön", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Numara", Width = 130 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", Width = 90 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Süre", Width = 70 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Not", Width = 300 });

            foreach (var call in _customer.CallLogs ?? new System.Collections.Generic.List<CallLog>())
            {
                dgv.Rows.Add(
                    call.CallStartTime.ToString("dd.MM.yyyy HH:mm"),
                    call.Direction == Core.Enums.CallDirection.Inbound ? "↙ Gelen" : "↗ Giden",
                    call.CallerNumber ?? call.DialedNumber,
                    call.Status.ToString(),
                    call.DurationFormatted,
                    call.Notes ?? "");
            }

            tab.Controls.Add(dgv);
            return tab;
        }

        private TabPage CreateNotesTab()
        {
            var tab = new TabPage($"📝 Notlar ({_customer.Notes?.Count ?? 0})");
            tab.BackColor = Color.White;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = Color.White, Padding = new Padding(10) };
            var btnAddNote = UIHelper.CreateButton("+ Not Ekle", UITheme.Primary, width: 110);
            btnAddNote.Location = new Point(10, 8);
            btnAddNote.Click += (s, e) =>
            {
                var note = Microsoft.VisualBasic.Interaction.InputBox("Notu girin:", "Not Ekle", "");
                if (!string.IsNullOrEmpty(note))
                {
                    var customerService = ServiceLocator.Get<ICustomerService>();
                    customerService.AddNote(new CustomerNote { CustomerId = _customerId, NoteText = note, NoteType = "Genel" });
                    LoadCustomer();
                }
            };
            pnlTop.Controls.Add(btnAddNote);

            var pnlNotes = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White, Padding = new Padding(10) };
            int noteY = 10;
            foreach (var note in _customer.Notes ?? new System.Collections.Generic.List<CustomerNote>())
            {
                var noteCard = new Panel
                {
                    Location = new Point(10, noteY),
                    Size = new Size(900, 80),
                    BackColor = note.IsPinned ? Color.FromArgb(255, 249, 196) : Color.FromArgb(248, 249, 250),
                    Padding = new Padding(10)
                };
                var lblNoteText = new Label { Text = note.NoteText, Font = UITheme.FontNormal, ForeColor = UITheme.TextPrimary, AutoSize = false, Size = new Size(700, 40), Location = new Point(10, 10) };
                var lblNoteMeta = new Label { Text = $"{note.UserFullName} - {note.CreatedAt:dd.MM.yyyy HH:mm} | {note.NoteType}", Font = UITheme.FontSmall, ForeColor = UITheme.TextMuted, AutoSize = true, Location = new Point(10, 55) };
                noteCard.Controls.Add(lblNoteText);
                noteCard.Controls.Add(lblNoteMeta);
                pnlNotes.Controls.Add(noteCard);
                noteY += 90;
            }

            tab.Controls.Add(pnlNotes);
            tab.Controls.Add(pnlTop);
            return tab;
        }

        private TabPage CreateTasksTab()
        {
            var tab = new TabPage($"✅ Görevler ({_customer.Tasks?.Count ?? 0})");
            tab.BackColor = Color.White;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = Color.White, Padding = new Padding(10) };
            var btnAddTask = UIHelper.CreateButton("+ Görev Ekle", UITheme.Primary, width: 120);
            btnAddTask.Location = new Point(10, 8);
            btnAddTask.Click += (s, e) =>
            {
                var form = new Task.TaskEditForm(null, _customerId, _customer.DisplayName);
                if (form.ShowDialog() == DialogResult.OK) LoadCustomer();
            };
            pnlTop.Controls.Add(btnAddTask);

            var dgv = new DataGridView { Dock = DockStyle.Fill };
            UIHelper.StyleDataGridView(dgv);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Başlık", Width = 200 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tür", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Öncelik", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", Width = 90 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Son Tarih", Width = 110 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Atanan", Width = 120 });

            foreach (var task in _customer.Tasks ?? new System.Collections.Generic.List<Core.Entities.Task>())
            {
                var rowIdx = dgv.Rows.Add(task.Title, task.TaskType, task.Priority.ToString(),
                    task.Status.ToString(), task.DueDate.ToString("dd.MM.yyyy HH:mm"), task.AssignedUserName);
                if (task.Status == Core.Enums.TaskStatus.Completed)
                    dgv.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.Secondary;
                else if (task.DueDate < DateTime.Now && task.Status != Core.Enums.TaskStatus.Completed)
                    dgv.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.Danger;
            }

            tab.Controls.Add(dgv);
            tab.Controls.Add(pnlTop);
            return tab;
        }

        private TabPage CreateOpportunitiesTab()
        {
            var tab = new TabPage($"💼 Fırsatlar ({_customer.Opportunities?.Count ?? 0})");
            tab.BackColor = Color.White;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = Color.White, Padding = new Padding(10) };
            var btnAdd = UIHelper.CreateButton("+ Fırsat Ekle", UITheme.Primary, width: 120);
            btnAdd.Location = new Point(10, 8);
            btnAdd.Click += (s, e) =>
            {
                var form = new Sales.OpportunityEditForm(null, _customerId, _customer.DisplayName);
                if (form.ShowDialog() == DialogResult.OK) LoadCustomer();
            };
            pnlTop.Controls.Add(btnAdd);

            var dgv = new DataGridView { Dock = DockStyle.Fill };
            UIHelper.StyleDataGridView(dgv);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Başlık", Width = 200 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Aşama", Width = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tahmini Değer", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Olasılık", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kapanış Tarihi", Width = 110 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", Width = 80 });

            foreach (var opp in _customer.Opportunities ?? new System.Collections.Generic.List<Core.Entities.Opportunity>())
            {
                dgv.Rows.Add(opp.Title, opp.Stage.ToString(),
                    $"{opp.EstimatedValue:N0} ₺", $"%{opp.Probability}",
                    opp.ExpectedCloseDate?.ToString("dd.MM.yyyy") ?? "-",
                    opp.Status.ToString());
            }

            tab.Controls.Add(dgv);
            tab.Controls.Add(pnlTop);
            return tab;
        }

        private TabPage CreateOffersTab()
        {
            var tab = new TabPage($"📄 Teklifler ({_customer.Offers?.Count ?? 0})");
            tab.BackColor = Color.White;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = Color.White, Padding = new Padding(10) };
            var btnAdd = UIHelper.CreateButton("+ Teklif Oluştur", UITheme.Primary, width: 130);
            btnAdd.Location = new Point(10, 8);
            btnAdd.Click += (s, e) =>
            {
                var form = new Sales.OfferEditForm(null, _customerId, _customer.DisplayName);
                if (form.ShowDialog() == DialogResult.OK) LoadCustomer();
            };
            pnlTop.Controls.Add(btnAdd);

            var dgv = new DataGridView { Dock = DockStyle.Fill };
            UIHelper.StyleDataGridView(dgv);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Teklif No", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tarih", Width = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Geçerlilik", Width = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Toplam", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", Width = 90 });

            foreach (var offer in _customer.Offers ?? new System.Collections.Generic.List<Core.Entities.Offer>())
            {
                dgv.Rows.Add(offer.OfferNumber, offer.OfferDate.ToString("dd.MM.yyyy"),
                    offer.ValidUntil.ToString("dd.MM.yyyy"),
                    $"{offer.TotalAmount:N2} {offer.Currency}",
                    offer.Status.ToString());
            }

            tab.Controls.Add(dgv);
            tab.Controls.Add(pnlTop);
            return tab;
        }
    }
}
