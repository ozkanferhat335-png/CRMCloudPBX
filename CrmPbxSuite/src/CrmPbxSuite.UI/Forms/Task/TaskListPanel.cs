using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Task
{
    public class TaskListPanel : UserControl
    {
        private DataGridView dgvTasks;
        private ComboBox cmbFilter;
        private ComboBox cmbPriority;
        private Label lblTotal;

        public TaskListPanel()
        {
            this.BackColor = UITheme.Background;
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Görev Yönetimi",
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

            var lblFilter = new Label { Text = "Filtre:", AutoSize = true, Location = new Point(10, 16), Font = UITheme.FontNormal };
            cmbFilter = new ComboBox { Location = new Point(55, 12), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFilter.Items.AddRange(new[] { "Tüm Görevler", "Bugünkü Görevler", "Gecikmiş", "Bekleyen", "Tamamlanan", "İptal Edilen" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => LoadData();

            var lblPri = new Label { Text = "Öncelik:", AutoSize = true, Location = new Point(210, 16), Font = UITheme.FontNormal };
            cmbPriority = new ComboBox { Location = new Point(265, 12), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPriority.Items.AddRange(new[] { "Tümü", "Düşük", "Normal", "Yüksek", "Kritik" });
            cmbPriority.SelectedIndex = 0;
            cmbPriority.SelectedIndexChanged += (s, e) => LoadData();

            var btnNew = UIHelper.CreateButton("+ Yeni Görev", UITheme.Primary, width: 120);
            btnNew.Location = new Point(395, 10);
            btnNew.Click += (s, e) =>
            {
                var form = new TaskEditForm(null);
                if (form.ShowDialog() == DialogResult.OK) LoadData();
            };

            lblTotal = new Label { Text = "Toplam: 0", AutoSize = true, Location = new Point(530, 16), Font = UITheme.FontBold, ForeColor = UITheme.TextSecondary };

            pnlToolbar.Controls.AddRange(new Control[] { lblFilter, cmbFilter, lblPri, cmbPriority, btnNew, lblTotal });
            this.Controls.Add(pnlToolbar);

            // Grid
            dgvTasks = new DataGridView
            {
                Location = new Point(0, 100),
                Size = new Size(1100, 580),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            UIHelper.StyleDataGridView(dgvTasks);

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", Width = 50 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Başlık", Width = 220 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Müşteri", Width = 160 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tür", Width = 80 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Öncelik", Width = 80 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", Width = 90 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Son Tarih", Width = 120 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Atanan", Width = 130 });

            // Context menu
            var ctxMenu = new ContextMenuStrip();
            ctxMenu.Items.Add("Düzenle", null, (s, e) => EditSelected());
            ctxMenu.Items.Add("Tamamlandı İşaretle", null, (s, e) => CompleteSelected());
            ctxMenu.Items.Add("İptal Et", null, (s, e) => CancelSelected());
            ctxMenu.Items.Add(new ToolStripSeparator());
            ctxMenu.Items.Add("Sil", null, (s, e) => DeleteSelected());
            dgvTasks.ContextMenuStrip = ctxMenu;
            dgvTasks.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            this.Controls.Add(dgvTasks);
        }

        private void LoadData()
        {
            try
            {
                var taskService = ServiceLocator.Get<ITaskService>();
                var currentUser = ServiceLocator.Get<IAuthService>().GetCurrentUser();
                System.Collections.Generic.IEnumerable<Core.Entities.Task> tasks;

                switch (cmbFilter.SelectedIndex)
                {
                    case 1: tasks = taskService.GetTodayTasks(currentUser?.Id); break;
                    case 2: tasks = taskService.GetOverdueTasks(); break;
                    case 3: tasks = taskService.GetByUser(currentUser?.Id ?? 0); break;
                    default: tasks = taskService.GetByUser(currentUser?.Id ?? 0); break;
                }

                dgvTasks.Rows.Clear();
                int count = 0;

                foreach (var task in tasks)
                {
                    // Priority filter
                    if (cmbPriority.SelectedIndex > 0 && (int)task.Priority != cmbPriority.SelectedIndex) continue;
                    // Status filter
                    if (cmbFilter.SelectedIndex == 4 && task.Status != TaskStatus.Completed) continue;
                    if (cmbFilter.SelectedIndex == 5 && task.Status != TaskStatus.Cancelled) continue;

                    var rowIdx = dgvTasks.Rows.Add(
                        task.Id, task.Title, task.CustomerName ?? "-",
                        task.TaskType, task.Priority.ToString(),
                        task.Status.ToString(),
                        task.DueDate.ToString("dd.MM.yyyy HH:mm"),
                        task.AssignedUserName ?? "-");

                    // Color coding
                    if (task.Status == TaskStatus.Completed)
                        dgvTasks.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.Secondary;
                    else if (task.Status == TaskStatus.Cancelled)
                        dgvTasks.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.TextMuted;
                    else if (task.DueDate < DateTime.Now)
                        dgvTasks.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.Danger;
                    else if (task.Priority == TaskPriority.Critical)
                        dgvTasks.Rows[rowIdx].DefaultCellStyle.ForeColor = UITheme.Warning;

                    count++;
                }

                lblTotal.Text = $"Toplam: {count}";
            }
            catch (Exception ex)
            {
                UIHelper.ShowError($"Görevler yüklenemedi: {ex.Message}");
            }
        }

        private int GetSelectedId()
        {
            if (dgvTasks.SelectedRows.Count == 0) return -1;
            return (int)dgvTasks.SelectedRows[0].Cells[0].Value;
        }

        private void EditSelected()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            var taskService = ServiceLocator.Get<ITaskService>();
            var task = taskService.GetById(id);
            var form = new TaskEditForm(task);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void CompleteSelected()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            if (UIHelper.Confirm("Bu görevi tamamlandı olarak işaretlemek istiyor musunuz?"))
            {
                ServiceLocator.Get<ITaskService>().Complete(id);
                LoadData();
            }
        }

        private void CancelSelected()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            if (UIHelper.Confirm("Bu görevi iptal etmek istiyor musunuz?"))
            {
                ServiceLocator.Get<ITaskService>().Cancel(id);
                LoadData();
            }
        }

        private void DeleteSelected()
        {
            var id = GetSelectedId();
            if (id < 0) return;
            if (UIHelper.Confirm("Bu görevi silmek istiyor musunuz?", "Görev Sil"))
            {
                ServiceLocator.Get<ITaskService>().Delete(id);
                LoadData();
            }
        }
    }
}
