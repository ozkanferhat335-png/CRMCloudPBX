using System;
using System.Windows.Forms;
using CrmPbxSuite.Business.Helpers;
using CrmPbxSuite.UI.Forms;

namespace CrmPbxSuite.UI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Global exception handling
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show($"Beklenmeyen hata:\n{e.Exception.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                MessageBox.Show($"Kritik hata:\n{e.ExceptionObject}", "Kritik Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            try
            {
                // Initialize services
                ServiceLocator.Initialize();

                // Show login form
                using (var loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() == DialogResult.OK)
                    {
                        Application.Run(new MainForm());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Uygulama başlatılamadı:\n{ex.Message}", "Başlatma Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
