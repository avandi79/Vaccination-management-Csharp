
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VaccinationManagementSystem
{
    public class CitizenForm : Form
    {
        private DataGridView grid;
        private TextBox txtName, txtNationalId, txtBirthDate;
        private Button btnAdd, btnUpdate, btnDelete, btnRefresh;

        private string connectionString = "Server=YOUR_SERVER_NAME;Database=VaccinationDB;Trusted_Connection=True;";

        public CitizenForm()
        {
            this.Text = "Citizens";
            this.Width = 700;
            this.Height = 400;

            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            Label lblName = new Label() { Text = "Full Name:", Left = 20, Top = 20, Width = 80 };
            Label lblNid = new Label() { Text = "National ID:", Left = 20, Top = 50, Width = 80 };
            Label lblBirth = new Label() { Text = "Birth Date:", Left = 20, Top = 80, Width = 80 };

            txtName = new TextBox() { Left = 110, Top = 18, Width = 200 };
            txtNationalId = new TextBox() { Left = 110, Top = 48, Width = 200 };
            txtBirthDate = new TextBox() { Left = 110, Top = 78, Width = 200 };

            btnAdd = new Button() { Text = "Add", Left = 340, Top = 18, Width = 80 };
            btnUpdate = new Button() { Text = "Update", Left = 340, Top = 48, Width = 80 };
            btnDelete = new Button() { Text = "Delete", Left = 340, Top = 78, Width = 80 };
            btnRefresh = new Button() { Text = "Refresh", Left = 430, Top = 18, Width = 80 };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            grid = new DataGridView() { Left = 20, Top = 120, Width = 640, Height = 220 };
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.CellClick += Grid_CellClick;

            Controls.Add(lblName);
            Controls.Add(lblNid);
            Controls.Add(lblBirth);
            Controls.Add(txtName);
            Controls.Add(txtNationalId);
            Controls.Add(txtBirthDate);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(grid);
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM PersonalInf", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading citizens:\n" + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string q = @"INSERT INTO PersonalInf (FullName, NationalId, BirthDate)
                                 VALUES (@n, @nid, @b)";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@nid", txtNationalId.Text.Trim());
                        cmd.Parameters.AddWithValue("@b", txtBirthDate.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding citizen:\n" + ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string q = @"UPDATE PersonalInf SET FullName=@n, NationalId=@nid, BirthDate=@b
                                 WHERE Id=@id";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@nid", txtNationalId.Text.Trim());
                        cmd.Parameters.AddWithValue("@b", txtBirthDate.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating citizen:\n" + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);

            if (MessageBox.Show("Delete selected record?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string q = @"DELETE FROM PersonalInf WHERE Id=@id";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting citizen:\n" + ex.Message);
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (grid.CurrentRow == null) return;

            txtName.Text = grid.CurrentRow.Cells["FullName"].Value.ToString();
            txtNationalId.Text = grid.CurrentRow.Cells["NationalId"].Value.ToString();
            txtBirthDate.Text = grid.CurrentRow.Cells["BirthDate"].Value.ToString();
        }
    }
}
