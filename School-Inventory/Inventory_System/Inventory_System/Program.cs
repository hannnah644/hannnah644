using System;
using System.Windows.Forms;
using SchoolInventorySystem.Controllers;
using SchoolInventorySystem.Utilities;
using SchoolInventorySystem.Views;

namespace InventorySystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ProductController controller =
                new ProductController(
                    ServiceContainer.ProductService,
                    ServiceContainer.HardwareService);

            LoginForm loginForm =
    new LoginForm();

            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(
                    new MainForm(controller));
            }
        }
    }
}