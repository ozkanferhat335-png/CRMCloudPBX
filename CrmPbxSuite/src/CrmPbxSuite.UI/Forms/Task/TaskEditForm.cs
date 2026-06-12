using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Task
{
    public class TaskEditForm : Form
    {
        private readonly Core.Entities.Task _task;
        private readonly int? _prefilledCustomerId;
        private readonly string _prefilledCustomerName;
        private bool _isNew;

        private TextBox txtTitle, txtDescription, txtCustomerName;
        private ComboBox cmbPriority, cmbStatus, cmbType, cmbAssignedUser;
        private DateTimePicker dtpDueDate;
        private CheckBox chkReminder;
        private DateTimePicker dtpReminder;

        public TaskEditForm(Core.Entities.Task task, int? customerId = null, string customerName = null)
        {
            _task = task;
            _prefilledCustomerId = customerId;
            _prefilledCustomerName = customerName;
            _isNew = task == null;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _isNew ? "Yeni Görev" : "Görev Düzenle";
            this.Size = new Size(550, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            int y = 20, lx = 20, ix = 160, iw = 330;

            AddRow("Başlık *:", y, lx, ix, iw, out txtTitle); y += 38;
            AddRow("Müşteri:", y, lx, ix, iw, out txtCustomerName); y += 38;

            var lblType = new Label { Text = "Görev Türü:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            cmbType = new ComboBox { Location = new Point(ix, y), Width = iw, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.FontNormal };
            cmbType.Items.AddRange(new[] { "Genel", "Arama", "Ziyaret", "Email", "Toplantı" });
            cmbType.SelectedIndex = 0;
            this.Controls.Add(lblType); this.Controls.Add(cmbType); y += 38;

            var lblPri = new Label { Text = "Öncelik:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            cmbPriority = new ComboBox { Location = new Point(ix, y), Width = iw, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.FontNormal };
            cmbPriority.Items.AddRange(new[] { "Düşük", "Normal", "Yüksek", "Kritik" });
            cmbPriority.SelectedIndex = 1;
            this.Controls.Add(lblPri); this.Controls.Add(cmbPriority); y += 38;

            var lblStatus = new Label { Text = "Durum:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            cmbStatus = new ComboBox { Location = new Point(ix, y), Width = iw, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.FontNormal };
            cmbStatus.Items.AddRange(new[] { "Bekliyor", "Devam Ediyor", "Tamamlandı", "İptal Edildi", "Ertelendi" });
            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(lblStatus); this.Controls.Add(cmbStatus); y += 38;

            var lblDue = new Label { Text = "Son Tarih *:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            dtpDueDate = new DateTimePicker { Location = new Point(ix, y), Width = iw, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm", ShowUpDown = false, Font = UITheme.FontNormal };
            dtpDueDate.Value = DateTime.Now.AddDays(1);
            this.Controls.Add(lblDue); this.Controls.Add(dtpDueDate); y += 38;

            chkReminder = new CheckBox { Text = "Hatırlatıcı Ekle", Location = new Point(lx, y), AutoSize = true, Font = UITheme.FontNormal };
            chkReminder.CheckedChanged += (s, e) => dtpReminder.Enabled = chkReminder.Checked;
            this.Controls.Add(chkReminder); y += 30;

            var lblRem = new Label { Text = "Hatırlatma:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            dtpReminder = new DateTimePicker { Location = new Point(ix, y), Width = iw, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm", Enabled = false, Font = UITheme.FontNormal };
            dtpReminder.Value = DateTime.Now.AddHours(1);
            this.Controls.Add(lblRem); this.Controls.Add(dtpReminder); y += 38;

            var lblDesc = new Label { Text = "Açıklama:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            txtDescription = new TextBox { Location = new Point(ix, y), Size = new Size(iw, 70), Multiline = true, Font = UITheme.FontNormal };
            this.Controls.Add(lblDesc); this.Controls.Add(txtDescription); y += 80;

            // Buttons
            var btnSave = UIHelper.CreateButton("Kaydet", UITheme.Primary, width: 120);
            btnSave.Location = new Point(310, y + 10);
            btnSave.Click += BtnSave_Click;

            var btnCancel = UIHelper.CreateButton("İptal", UITheme.Danger, width: 100);
            btnCancel.Location = new Point(440, y + 10);
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void AddRow(string label, int y, int lx, int ix, int iw, out TextBox txt)
        {
            var lbl = new Label { Text = label, AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            txt = new TextBox { Location = new Point(ix, y), Width = iw, Height = 28, Font = UITheme.FontNormal };
            this.Controls.Add(lbl);
            this.Controls.Add(txt);
        }

        private void LoadData()
        {
            if (_prefilledCustomerName != null)
                txtCustomerName.Text = _prefilledCustomerName;

            if (_isNew) return;

            txtTitle.Text = _task.Title;
            txtDescription.Text = _task.Description ?? "";
            txtCustomerName.Text = _task.CustomerName ?? "";
            cmbType.SelectedIndex = Math.Max(0, cmbType.Items.IndexOf(_task.TaskType));
            cmbPriority.SelectedIndex = (int)_task.Priority - 1;
            cmbStatus.SelectedIndex = (int)_task.Status - 1;
            dtpDueDate.Value = _task.DueDate;
            chkReminder.Checked = _task.ReminderEnabled;
            if (_task.ReminderAt.HasValue)
                dtpReminder.Value = _task.ReminderAt.Value;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                UIHelper.ShowError("Başlık alanı zorunludur.");
                return;
            }

            try
            {
                var taskService = ServiceLocator.Get<ITaskService>();
                var currentUser = ServiceLocator.Get<IAuthService>().GetCurrentUser();
                var task = _isNew ? new Core.Entities.Task() : _task;

                task.Title = txtTitle.Text.Trim();
                task.Description = txtDescription.Text.Trim();
                task.CustomerName = txtCustomerName.Text.Trim();
                task.CustomerId = _prefilledCustomerId ?? _task?.CustomerId;
                task.TaskType = cmbType.SelectedItem?.ToString() ?? "Genel";
                task.Priority = (TaskPriority)(cmbPriority.SelectedIndex + 1);
                task.Status = (TaskStatus)(cmbStatus.SelectedIndex + 1);
                task.DueDate = dtpDueDate.Value;
                task.ReminderEnabled = chkReminder.Checked;
                task.ReminderAt = chkReminder.Checked ? (DateTime?)dtpReminder.Value : null;
                task.AssignedUserId = currentUser?.Id ?? 1;
                task.AssignedUserName = currentUser?.FullName;

                if (_isNew)
                    taskService.Create(task);
                else
                    taskService.Update(task);

                UIHelper.ShowSuccess(_isNew ? "Görev oluşturuldu." : "Görev güncellendi.");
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
