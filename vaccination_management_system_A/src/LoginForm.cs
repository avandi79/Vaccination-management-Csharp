
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VaccinationManagementSystem
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblMessage;

        public LoginForm()
        {
            this.Text = "Login - Vaccination Management System";
            this.Width = 380;
            this.Height = 220;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Label lblUser = new Label() { Text = "Username:", Left = 20, Top = 20, Width = 80 };
            Label lblPass = new Label() { Text = "Password:", Left = 20, Top = 60, Width = 80 };

            txtUsername = new TextBox() { Left = 110, Top = 18, Width = 200 };
            txtPassword = new TextBox() { Left = 110, Top = 58, Width = 200, PasswordChar = '*' };

            btnLogin = new Button() { Text = "Login", Left = 110, Top = 100, Width = 80 };
            btnLogin.Click += BtnLogin_Click;

            lblMessage = new Label() { Left = 20, Top = 140, Width = 320, ForeColor = System.Drawing.Color.DarkRed };

            Controls.Add(lblUser);
            Controls.Add(lblPass);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(lblMessage);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter username and password.";
                return;
            }

            string connectionString = "Server=YOUR_SERVER_NAME;Database=VaccinationDB;Trusted_Connection=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT Role FROM Users WHERE Username = @u AND Password = @p";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);

                        object roleObj = cmd.ExecuteScalar();

                        if (roleObj != null)
                        {
                            string role = roleObj.ToString();
                            this.Hide();
                            MainForm mainForm = new MainForm(username, role);
                            mainForm.FormClosed += (s, args) => this.Close();
                            mainForm.Show();
                        }
                        else
                        {
                            lblMessage.Text = "Invalid username or password.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
