using Inventory_System;
using SchoolInventorySystem.Controllers;
using SchoolInventorySystem.Models;

using System;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolInventorySystem.Views
{
    using Inventory_System.Services;
    using ZXing.QrCode.Internal;

    public class MainForm : Form
    {
        private readonly ProductController controller;

        // =========================
        // CONTROLS
        // =========================

        private Label labelTitle;

        private Label labelName;
        private Label labelQuantity;
        private Label labelCategory;

        private TextBox textBoxName;
        private TextBox textBoxQuantity;
        private TextBox textBoxCategory;

        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;

        private DataGridView dataGridProducts;

        private int selectedId = 0;

        // =========================
        // CONSTRUCTOR
        // =========================

        public MainForm(ProductController controller)
        {
            this.controller = controller;

            InitializeUserInterface();

            controller.QRCodeReceived +=
                HardwareService_QRCodeReceived;

            controller.StartWifiScanner();

            LoadProducts();
        }

        // =========================
        // UI
        // =========================

        private void InitializeUserInterface()
        {
            // FORM
            this.Text = "School Inventory System";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // TITLE
            labelTitle = new Label();
            labelTitle.Text = "SCHOOL INVENTORY SYSTEM";
            labelTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(300, 20);

            // NAME
            labelName = new Label();
            labelName.Text = "Product Name";
            labelName.Location = new Point(30, 90);
            labelName.AutoSize = true;

            textBoxName = new TextBox();
            textBoxName.Size = new Size(220, 30);
            textBoxName.Location = new Point(30, 115);

            // QUANTITY
            labelQuantity = new Label();
            labelQuantity.Text = "Quantity";
            labelQuantity.Location = new Point(30, 160);
            labelQuantity.AutoSize = true;

            textBoxQuantity = new TextBox();
            textBoxQuantity.Size = new Size(220, 30);
            textBoxQuantity.Location = new Point(30, 185);

            // CATEGORY
            labelCategory = new Label();
            labelCategory.Text = "Category";
            labelCategory.Location = new Point(30, 230);
            labelCategory.AutoSize = true;

            textBoxCategory = new TextBox();
            textBoxCategory.Size = new Size(220, 30);
            textBoxCategory.Location = new Point(30, 255);

            // ADD BUTTON
            buttonAdd = new Button();
            buttonAdd.Text = "ADD";
            buttonAdd.Size = new Size(100, 40);
            buttonAdd.Location = new Point(30, 320);
            buttonAdd.BackColor = Color.LightGreen;
            buttonAdd.Click += ButtonAdd_Click;

            // UPDATE BUTTON
            buttonUpdate = new Button();
            buttonUpdate.Text = "UPDATE";
            buttonUpdate.Size = new Size(100, 40);
            buttonUpdate.Location = new Point(150, 320);
            buttonUpdate.BackColor = Color.Khaki;
            buttonUpdate.Click += ButtonUpdate_Click;

            // DELETE BUTTON
            buttonDelete = new Button();
            buttonDelete.Text = "DELETE";
            buttonDelete.Size = new Size(100, 40);
            buttonDelete.Location = new Point(270, 320);
            buttonDelete.BackColor = Color.Salmon;
            buttonDelete.Click += ButtonDelete_Click;


            // DATAGRID
            dataGridProducts = new DataGridView();
            dataGridProducts.Location = new Point(300, 100);
            dataGridProducts.Size = new Size(650, 180);

            dataGridProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridProducts.MultiSelect = false;

            dataGridProducts.ReadOnly = true;

            dataGridProducts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridProducts.CellClick +=
                DataGridProducts_CellClick;

            // ADD CONTROLS
            this.Controls.Add(labelTitle);

            this.Controls.Add(labelName);
            this.Controls.Add(textBoxName);

            this.Controls.Add(labelQuantity);
            this.Controls.Add(textBoxQuantity);

            this.Controls.Add(labelCategory);
            this.Controls.Add(textBoxCategory);

            this.Controls.Add(buttonAdd);
            this.Controls.Add(buttonUpdate);
            this.Controls.Add(buttonDelete);

            this.Controls.Add(dataGridProducts);
        }

        // =========================
        // LOAD
        // =========================

        private void LoadProducts()
        {
            dataGridProducts.DataSource =
                controller.GetProducts();
        }

        // =========================
        // ADD
        // =========================

        private void ButtonAdd_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string qrCodeValue =
                    DateTime.Now.Ticks
                        .ToString()
                        .Substring(10, 6);
                Product product = new Product
                {
                    QRCode = qrCodeValue,
                    ProductName = textBoxName.Text,
                    Quantity = Convert.ToInt32(textBoxQuantity.Text),
                    Category = textBoxCategory.Text
                };

                controller.AddProduct(product);

                QrcodeService.GenerateQRCode(product.QRCode);

                MessageBox.Show(
                    "Product Added Successfully\nQrcode Generated");

                LoadProducts();

                ClearFields();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        // =========================
        // UPDATE
        // =========================

        private void ButtonUpdate_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                Product product = new Product
                {
                    Id = selectedId,
                    QRCode = selectedQrcode,
                    ProductName = textBoxName.Text,
                    Quantity = Convert.ToInt32(textBoxQuantity.Text),
                    Category = textBoxCategory.Text
                };

                controller.UpdateProduct(product);

                MessageBox.Show(
                    "Product Updated Successfully");

                LoadProducts();

                ClearFields();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        // =========================
        // DELETE
        // =========================

        private void ButtonDelete_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (selectedId == 0)
                {
                    MessageBox.Show(
                        "Please select a product first.");
                    return;
                }

                controller.DeleteProduct(selectedId);

                MessageBox.Show(
                    "Product Deleted Successfully");

                LoadProducts();

                ClearFields();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        // =========================
        // GRID CLICK
        // =========================

        private void DataGridProducts_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dataGridProducts.Rows[e.RowIndex];

                selectedId =
                    Convert.ToInt32(row.Cells["Id"].Value);

                selectedQrcode =
                row.Cells["QRCode"].Value.ToString();

                textBoxName.Text =
                    row.Cells["ProductName"].Value.ToString();

                textBoxQuantity.Text =
                    row.Cells["Quantity"].Value.ToString();

                textBoxCategory.Text =
                    row.Cells["Category"].Value.ToString();
            }
        }


        private void TextBoxScanner_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                string qrcode =
                    textBoxScanner.Text.Trim();

                Product product =
                    controller.GetByQRCode(qrcode);

                if (product == null)
                {
                    MessageBox.Show(
                        "Item Not Found!");
                    textBoxScanner.Clear();
                    return;
                }

                controller.DeductQuantity(qrcode);

                MessageBox.Show(
                    product.ProductName +
                    "\nQuantity Deducted Successfully");

                LoadProducts();

                textBoxScanner.Clear();
            }
        }

        // =========================
        // CLEAR
        // =========================

        private void ClearFields()
        {
            textBoxName.Clear();
            textBoxQuantity.Clear();
            textBoxCategory.Clear();

            selectedId = 0;
        }

        private void HardwareService_QRCodeReceived(
            string qrcode)
        {

            if (InvokeRequired)
            {
                Invoke(
                    new Action<string>(
                        HardwareService_QRCodeReceived),
                    qrcode);

                return;
            }

            ProcessQrcode(qrcode);
        }

        private void ProcessQrcode(
    string qrcode)
        {
            Product product =
                controller.GetByQRCode(qrcode);

            if (product == null)
            {
                MessageBox.Show(
                    "Item Not Found");

                return;
            }

            controller.DeductQuantity(qrcode);

            LoadProducts();

            MessageBox.Show(
                product.ProductName +
                "\nQuantity Deducted");
        }

        private Label labelScanner;

        private TextBox textBoxScanner;

        private string selectedQrcode = "";
        private object qrcodeValue;
    }


}