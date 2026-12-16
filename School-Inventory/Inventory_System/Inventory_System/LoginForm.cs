using System;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolInventorySystem.Views
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private TextBox textBoxUsername;
        private TextBox textBoxPassword;
        private Button buttonLogin;

        private void InitializeComponent()
        {
            this.Text = "Admin Login";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label labelUsername = new Label();
            labelUsername.Text = "Username";
            labelUsername.Location = new Point(30, 40);

            textBoxUsername = new TextBox();
            textBoxUsername.Location = new Point(30, 60);
            textBoxUsername.Width = 250;

            Label labelPassword = new Label();
            labelPassword.Text = "Password";
            labelPassword.Location = new Point(30, 100);

            textBoxPassword = new TextBox();
            textBoxPassword.Location = new Point(30, 120);
            textBoxPassword.Width = 250;
            textBoxPassword.PasswordChar = '*';

            buttonLogin = new Button();
            buttonLogin.Text = "LOGIN";
            buttonLogin.Location = new Point(30, 160);
            buttonLogin.Width = 250;
            buttonLogin.Click += ButtonLogin_Click;

            Controls.Add(labelUsername);
            Controls.Add(textBoxUsername);
            Controls.Add(labelPassword);
            Controls.Add(textBoxPassword);
            Controls.Add(buttonLogin);
        }

        private void ButtonLogin_Click(
            object sender,
            EventArgs e)
        {
            string username =
                textBoxUsername.Text.Trim();

            string password =
                textBoxPassword.Text.Trim();

            if (username == "admin" &&
                password == "admin123")
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show(
                    "Invalid Username or Password");
            }
        }
    }
}