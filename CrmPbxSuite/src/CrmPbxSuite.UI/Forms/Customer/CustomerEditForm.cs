using System;
using System.Drawing;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.UI.Helpers;

namespace CrmPbxSuite.UI.Forms.Customer
{
    public class CustomerEditForm : Form
    {
        private readonly Core.Entities.Customer _customer;
        private readonly string _prefilledPhone;
        private bool _isNew;

        // Form controls
        private TextBox txtFirstName, txtLastName, txtCompany, txtPhone, txtGSM;
        private TextBox txtEmail, txtTaxNumber, txtTaxOffice, txtDescription, txtTags, txtSource;
        private ComboBox cmbType, cmbStatus, cmbAssignedUser;
        private TextBox txtStreet, txtDistrict, txtCity, txtProvince, txtPostalCode;

        public CustomerEditForm(Core.Entities.Customer customer, string prefilledPhone = null)
        {
            _customer = customer;
            _prefilledPhone = prefilledPhone;
            _isNew = customer == null;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _isNew ? "Yeni Müşteri" : "Müşteri Düzenle";
            this.Size = new Size(700, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var tabControl = new TabControl { Location = new Point(10, 10), Size = new Size(665, 520), Font = UITheme.FontNormal };

            // Tab 1: Basic Info
            var tabBasic = new TabPage("Temel Bilgiler") { BackColor = Color.White };
            BuildBasicInfoTab(tabBasic);
            tabControl.TabPages.Add(tabBasic);

            // Tab 2: Address
            var tabAddress = new TabPage("Adres") { BackColor = Color.White };
            BuildAddressTab(tabAddress);
            tabControl.TabPages.Add(tabAddress);

            this.Controls.Add(tabControl);

            // Buttons
            var btnSave = UIHelper.CreateButton("Kaydet", UITheme.Primary, width: 120);
            btnSave.Location = new Point(450, 545);
            btnSave.Click += BtnSave_Click;

            var btnCancel = UIHelper.CreateButton("İptal", UITheme.Danger, width: 100);
            btnCancel.Location = new Point(580, 545);
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void BuildBasicInfoTab(TabPage tab)
        {
            int y = 20;
            int labelX = 20, inputX = 160, inputW = 220;

            AddFormRow(tab, "Ad *:", ref y, labelX, inputX, inputW, out txtFirstName);
            AddFormRow(tab, "Soyad *:", ref y, labelX, inputX, inputW, out txtLastName);
            AddFormRow(tab, "Firma Adı:", ref y, labelX, inputX, inputW, out txtCompany);
            AddFormRow(tab, "Telefon:", ref y, labelX, inputX, inputW, out txtPhone);
            AddFormRow(tab, "GSM:", ref y, labelX, inputX, inputW, out txtGSM);
            AddFormRow(tab, "E-posta:", ref y, labelX, inputX, inputW, out txtEmail);
            AddFormRow(tab, "Vergi No:", ref y, labelX, inputX, inputW, out txtTaxNumber);
            AddFormRow(tab, "Vergi Dairesi:", ref y, labelX, inputX, inputW, out txtTaxOffice);
            AddFormRow(tab, "Kaynak:", ref y, labelX, inputX, inputW, out txtSource);
            AddFormRow(tab, "Etiketler:", ref y, labelX, inputX, inputW, out txtTags);

            // Type
            var lblType = new Label { Text = "Müşteri Tipi:", AutoSize = true, Location = new Point(labelX, y + 5), Font = UITheme.FontNormal };
            cmbType = new ComboBox { Location = new Point(inputX, y), Width = inputW, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.FontNormal };
            cmbType.Items.AddRange(new[] { "Bireysel", "Kurumsal" });
            cmbType.SelectedIndex = 0;
            tab.Controls.Add(lblType); tab.Controls.Add(cmbType);
            y += 35;

            // Status
            var lblStatus = new Label { Text = "Durum:", AutoSize = true, Location = new Point(labelX, y + 5), Font = UITheme.FontNormal };
            cmbStatus = new ComboBox { Location = new Point(inputX, y), Width = inputW, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.FontNormal };
            cmbStatus.Items.AddRange(new[] { "Aktif", "Pasif", "Bloke", "Potansiyel" });
            cmbStatus.SelectedIndex = 0;
            tab.Controls.Add(lblStatus); tab.Controls.Add(cmbStatus);
            y += 35;

            // Description
            var lblDesc = new Label { Text = "Açıklama:", AutoSize = true, Location = new Point(labelX, y + 5), Font = UITheme.FontNormal };
            txtDescription = new TextBox { Location = new Point(inputX, y), Size = new Size(460, 70), Multiline = true, Font = UITheme.FontNormal };
            tab.Controls.Add(lblDesc); tab.Controls.Add(txtDescription);
        }

        private void BuildAddressTab(TabPage tab)
        {
            int y = 20;
            int labelX = 20, inputX = 160, inputW = 300;

            AddFormRow(tab, "Sokak/Cadde:", ref y, labelX, inputX, inputW, out txtStreet);
            AddFormRow(tab, "Mahalle/İlçe:", ref y, labelX, inputX, inputW, out txtDistrict);
            AddFormRow(tab, "Şehir:", ref y, labelX, inputX, inputW, out txtCity);
            AddFormRow(tab, "İl:", ref y, labelX, inputX, inputW, out txtProvince);
            AddFormRow(tab, "Posta Kodu:", ref y, labelX, inputX, 120, out txtPostalCode);
        }

        private void AddFormRow(TabPage tab, string label, ref int y, int lx, int ix, int iw, out TextBox txt)
        {
            var lbl = new Label { Text = label, AutoSize = true, Location = new Point(lx, y + 5), Font = UITheme.FontNormal };
            txt = new TextBox { Location = new Point(ix, y), Width = iw, Height = 28, Font = UITheme.FontNormal };
            tab.Controls.Add(lbl);
            tab.Controls.Add(txt);
            y += 35;
        }

        private void LoadData()
        {
            if (_isNew)
            {
                if (!string.IsNullOrEmpty(_prefilledPhone))
                    txtPhone.Text = _prefilledPhone;
                return;
            }

            txtFirstName.Text = _customer.FirstName;
            txtLastName.Text = _customer.LastName;
            txtCompany.Text = _customer.CompanyName ?? "";
            txtPhone.Text = _customer.Phone ?? "";
            txtGSM.Text = _customer.GSM ?? "";
            txtEmail.Text = _customer.Email ?? "";
            txtTaxNumber.Text = _customer.TaxNumber ?? "";
            txtTaxOffice.Text = _customer.TaxOffice ?? "";
            txtDescription.Text = _customer.Description ?? "";
            txtTags.Text = _customer.Tags ?? "";
            txtSource.Text = _customer.Source ?? "";
            cmbType.SelectedIndex = (int)_customer.CustomerType - 1;
            cmbStatus.SelectedIndex = (int)_customer.Status - 1;

            // Load primary address
            var customerService = ServiceLocator.Get<ICustomerService>();
            var addresses = customerService.GetAddresses(_customer.Id);
            foreach (var addr in addresses)
            {
                if (addr.IsPrimary)
                {
                    txtStreet.Text = addr.Street ?? "";
                    txtDistrict.Text = addr.District ?? "";
                    txtCity.Text = addr.City ?? "";
                    txtProvince.Text = addr.Province ?? "";
                    txtPostalCode.Text = addr.PostalCode ?? "";
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                UIHelper.ShowError("Ad alanı zorunludur.");
                txtFirstName.Focus();
                return;
            }

            try
            {
                var customerService = ServiceLocator.Get<ICustomerService>();
                var customer = _isNew ? new Core.Entities.Customer() : _customer;

                customer.FirstName = txtFirstName.Text.Trim();
                customer.LastName = txtLastName.Text.Trim();
                customer.CompanyName = txtCompany.Text.Trim();
                customer.Phone = txtPhone.Text.Trim();
                customer.GSM = txtGSM.Text.Trim();
                customer.Email = txtEmail.Text.Trim();
                customer.TaxNumber = txtTaxNumber.Text.Trim();
                customer.TaxOffice = txtTaxOffice.Text.Trim();
                customer.Description = txtDescription.Text.Trim();
                customer.Tags = txtTags.Text.Trim();
                customer.Source = txtSource.Text.Trim();
                customer.CustomerType = (CustomerType)(cmbType.SelectedIndex + 1);
                customer.Status = (CustomerStatus)(cmbStatus.SelectedIndex + 1);

                int customerId;
                if (_isNew)
                    customerId = customerService.Create(customer);
                else
                {
                    customerService.Update(customer);
                    customerId = customer.Id;
                }

                // Save address
                if (!string.IsNullOrEmpty(txtStreet.Text) || !string.IsNullOrEmpty(txtCity.Text))
                {
                    var address = new Address
                    {
                        CustomerId = customerId,
                        AddressType = "Fatura",
                        Street = txtStreet.Text.Trim(),
                        District = txtDistrict.Text.Trim(),
                        City = txtCity.Text.Trim(),
                        Province = txtProvince.Text.Trim(),
                        PostalCode = txtPostalCode.Text.Trim(),
                        IsPrimary = true
                    };

                    if (_isNew)
                        customerService.AddAddress(address);
                    else
                        customerService.UpdateAddress(address);
                }

                UIHelper.ShowSuccess(_isNew ? "Müşteri başarıyla oluşturuldu." : "Müşteri güncellendi.");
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
