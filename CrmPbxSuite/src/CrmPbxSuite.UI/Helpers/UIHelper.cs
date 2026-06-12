using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrmPbxSuite.UI.Helpers
{
    public static class UIHelper
    {
        /// <summary>
        /// Styled button oluşturur.
        /// </summary>
        public static Button CreateButton(string text, Color backColor, Color foreColor = default,
            int width = 120, int height = 32)
        {
            if (foreColor == default) foreColor = Color.White;
            return new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = UITheme.FontBold,
                Size = new Size(width, height),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        /// <summary>
        /// Styled TextBox oluşturur.
        /// </summary>
        public static TextBox CreateTextBox(int width = 200, bool multiline = false, int height = 32)
        {
            return new TextBox
            {
                Width = width,
                Height = multiline ? height : UITheme.ControlHeight,
                Multiline = multiline,
                Font = UITheme.FontNormal,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
        }

        /// <summary>
        /// Styled ComboBox oluşturur.
        /// </summary>
        public static ComboBox CreateComboBox(int width = 200)
        {
            return new ComboBox
            {
                Width = width,
                Height = UITheme.ControlHeight,
                Font = UITheme.FontNormal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
        }

        /// <summary>
        /// Kart görünümünde Panel oluşturur.
        /// </summary>
        public static Panel CreateCard(int x, int y, int width, int height, string title = null)
        {
            var panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.White,
                Padding = new Padding(UITheme.CardPadding)
            };

            if (!string.IsNullOrEmpty(title))
            {
                var titleLabel = new Label
                {
                    Text = title,
                    Font = UITheme.FontSubHeader,
                    ForeColor = UITheme.TextPrimary,
                    AutoSize = true,
                    Location = new Point(UITheme.CardPadding, UITheme.CardPadding)
                };
                panel.Controls.Add(titleLabel);
            }

            return panel;
        }

        /// <summary>
        /// DataGridView'i stilize eder.
        /// </summary>
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.GridColor = UITheme.BorderLight;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = UITheme.SidebarBg,
                ForeColor = Color.White,
                Font = UITheme.FontBold,
                Padding = new Padding(5, 0, 0, 0),
                SelectionBackColor = UITheme.SidebarBg
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = UITheme.TextPrimary,
                Font = UITheme.FontNormal,
                SelectionBackColor = UITheme.PrimaryLight,
                SelectionForeColor = UITheme.TextPrimary,
                Padding = new Padding(3, 0, 0, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 249, 250),
                SelectionBackColor = UITheme.PrimaryLight,
                SelectionForeColor = UITheme.TextPrimary
            };

            dgv.RowTemplate.Height = 32;
        }

        /// <summary>
        /// Mesaj kutusu gösterir.
        /// </summary>
        public static bool Confirm(string message, string title = "Onay")
        {
            return MessageBox.Show(message, title, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void ShowError(string message, string title = "Hata")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowInfo(string message, string title = "Bilgi")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowSuccess(string message, string title = "Başarılı")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
