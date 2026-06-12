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
    public class OpportunityEditForm : Form
    {
        private readonly Opportunity _opportunity;
        private readonly int? _prefilledCustomerId;
        private readonly string _prefilledCustomerName;
        private bool _isNew;

        private TextBox txtTitle, txtCustomerName, txtDescription, txtSource;
        private NumericUpDown numValue, numProbability;
        private ComboBox cmbStage, cmbStatus;
        private DateTimePicker dtpExpectedClose;

        public OpportunityEditForm(Opportunity opportunity, int? customerId = null, string customerName = null)
        {
            _opportunity = opportunity;
            _prefilledCustomerId = customerId;
            _prefilledCustomerName = customerName;
            _isNew = opportunity == null;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _isNew ? "Yeni Fırsat" : "Fırsat Düzenle";
            this.Size = new Size(520, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            int y = 20, lx = 20, ix = 160, iw = 310;

            AddRow("Başlık *:", y, lx, ix, iw, out txtTitle); y += 38;
            AddRow("Müşteri:", y, lx, ix, iw, out txtCustomerName); y += 38;
            AddRow("Kaynak:", y, lx, ix, iw, out txtSource); y += 38;

            var lblStage = new Label { Text = "Aşama:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            cmbStage = new ComboBox { Location = new Point(ix, y), Width = iw, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.FontNormal };
            cmbStage.Items.AddRange(new[] { "Lead", "Nitelikli", "Teklif", "Müzakere", "Kazanıldı", "Kaybedildi" });
            cmbStage.SelectedIndex = 0;
            this.Controls.Add(lblStage); this.Controls.Add(cmbStage); y += 38;

            var lblVal = new Label { Text = "Tahmini Değer:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            numValue = new NumericUpDown { Location = new Point(ix, y), Width = iw, Maximum = 99999999, DecimalPlaces = 2, Font = UITheme.FontNormal };
            this.Controls.Add(lblVal); this.Controls.Add(numValue); y += 38;

            var lblProb = new Label { Text = "Olasılık (%):", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            numProbability = new NumericUpDown { Location = new Point(ix, y), Width = 100, Maximum = 100, Font = UITheme.FontNormal, Value = 10 };
            this.Controls.Add(lblProb); this.Controls.Add(numProbability); y += 38;

            var lblClose = new Label { Text = "Kapanış Tarihi:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            dtpExpectedClose = new DateTimePicker { Location = new Point(ix, y), Width = iw, Format = DateTimePickerFormat.Short, Font = UITheme.FontNormal };
            dtpExpectedClose.Value = DateTime.Now.AddMonths(1);
            this.Controls.Add(lblClose); this.Controls.Add(dtpExpectedClose); y += 38;

            var lblDesc = new Label { Text = "Açıklama:", AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            txtDescription = new TextBox { Location = new Point(ix, y), Size = new Size(iw, 70), Multiline = true, Font = UITheme.FontNormal };
            this.Controls.Add(lblDesc); this.Controls.Add(txtDescription); y += 80;

            var btnSave = UIHelper.CreateButton("Kaydet", UITheme.Primary, width: 120);
            btnSave.Location = new Point(280, y + 10);
            btnSave.Click += BtnSave_Click;

            var btnCancel = UIHelper.CreateButton("İptal", UITheme.Danger, width: 100);
            btnCancel.Location = new Point(410, y + 10);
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

            txtTitle.Text = _opportunity.Title;
            txtCustomerName.Text = _opportunity.CustomerName ?? "";
            txtSource.Text = _opportunity.Source ?? "";
            txtDescription.Text = _opportunity.Description ?? "";
            cmbStage.SelectedIndex = (int)_opportunity.Stage - 1;
            numValue.Value = _opportunity.EstimatedValue;
            numProbability.Value = _opportunity.Probability;
            if (_opportunity.ExpectedCloseDate.HasValue)
                dtpExpectedClose.Value = _opportunity.ExpectedCloseDate.Value;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                UIHelper.ShowError("Başlık zorunludur.");
                return;
            }

            try
            {
                var oppService = ServiceLocator.Get<IOpportunityService>();
                var currentUser = ServiceLocator.Get<IAuthService>().GetCurrentUser();
                var opp = _isNew ? new Opportunity() : _opportunity;

                opp.Title = txtTitle.Text.Trim();
                opp.CustomerName = txtCustomerName.Text.Trim();
                opp.CustomerId = _prefilledCustomerId ?? _opportunity?.CustomerId ?? 0;
                opp.Source = txtSource.Text.Trim();
                opp.Description = txtDescription.Text.Trim();
                opp.Stage = (OpportunityStage)(cmbStage.SelectedIndex + 1);
                opp.EstimatedValue = numValue.Value;
                opp.Probability = (int)numProbability.Value;
                opp.ExpectedCloseDate = dtpExpectedClose.Value;
                opp.AssignedUserId = currentUser?.Id ?? 1;
                opp.AssignedUserName = currentUser?.FullName;
                opp.Status = OpportunityStatus.Open;

                if (_isNew) oppService.Create(opp);
                else oppService.Update(opp);

                UIHelper.ShowSuccess(_isNew ? "Fırsat oluşturuldu." : "Fırsat güncellendi.");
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
