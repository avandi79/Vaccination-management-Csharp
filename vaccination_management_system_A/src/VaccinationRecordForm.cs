
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VaccinationManagementSystem
{
    public class VaccinationRecordForm : Form
    {
        private DataGridView grid;
        private TextBox txtCitizenId, txtVaccineId, txtDose, txtDate;
        private Button btnAdd, btnUpdate, btnDelete, btnRefresh;

        private string connectionString = "Server=YOUR_SERVER_NAME;Database=VaccinationDB;Trusted_Connection=True;";

        public VaccinationRecordForm()
        {
            this.Text = "Vaccination Records";
            this.Width = 750;
            this.Height = 420;

            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            Label lblCid = new Label() { Text = "Citizen Id:", Left = 20, Top = 20, Width = 80 };
            Label lblVid = new Label() { Text = "Vaccine Id:", Left = 20, Top = 50, Width = 80 };
            Label lblDose = new Label() { Text = "Dose:", Left = 20, Top = 80, Width = 80 };
            Label lblDate = new Label() { Text = "Date:", Left = 20, Top = 110, Width = 80 };

            txtCitizenId = new TextBox() { Left = 110, Top = 18, Width = 200 };
            txtVaccineId = new TextBox() { Left = 110, Top = 48, Width = 200 };
            txtDose = new TextBox() { Left = 110, Top = 78, Width = 200 };
            txtDate = new TextBox() { Left = 110, Top = 108, Width = 200 };

            btnAdd = new Button() { Text = "Add", Left = 340, Top = 18, Width = 80 };
            btnUpdate = new Button() { Text = "Update", Left = 340, Top = 48, Width = 80 };
            btnDelete = new Button() { Text = "Delete", Left = 340, Top = 78, Width = 80 };
            btnRefresh = new Button() { Text = "Refresh", Left = 340, Top = 108, Width = 80 };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            grid = new DataGridView() { Left = 20, Top = 150, Width = 690, Height = 220 };
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.CellClick += Grid_CellClick;

            Controls.Add(lblCid);
            Controls.Add(lblVid);
            Controls.Add(lblDose);
            Controls.Add(lblDate);
            Controls.Add(txtCitizenId);
            Controls.Add(txtVaccineId);
            Controls.Add(txtDose);
            Controls.Add(txtDate);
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
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM VacDone", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading vaccination records:\n" + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string q = @"INSERT INTO VacDone (CitizenId, VaccineId, Dose, VaccinationDate)
                                 VALUES (@c, @v, @d, @date)";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@c", txtCitizenId.Text.Trim());
                        cmd.Parameters.AddWithValue("@v", txtVaccineId.Text.Trim());
                        cmd.Parameters.AddWithValue("@d", txtDose.Text.Trim());
                        cmd.Parameters.AddWithValue("@date", txtDate.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding vaccination record:\n" + ex.Message);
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
                    string q = @"UPDATE VacDone 
                                 SET CitizenId=@c, VaccineId=@v, Dose=@d, VaccinationDate=@date
                                 WHERE Id=@id";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@c", txtCitizenId.Text.Trim());
                        cmd.Parameters.AddWithValue("@v", txtVaccineId.Text.Trim());
                        cmd.Parameters.AddWithValue("@d", txtDose.Text.Trim());
                        cmd.Parameters.AddWithValue("@date", txtDate.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating vaccination record:\n" + ex.Message);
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
                    string q = @"DELETE FROM VacDone WHERE Id=@id";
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
                MessageBox.Show("Error deleting vaccination record:\n" + ex.Message);
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (grid.CurrentRow == null) return;

            txtCitizenId.Text = grid.CurrentRow.Cells["CitizenId"].Value.ToString();
            txtVaccineId.Text = grid.CurrentRow.Cells["VaccineId"].Value.ToString();
            txtDose.Text = grid.CurrentRow.Cells["Dose"].Value.ToString();
            txtDate.Text = grid.CurrentRow.Cells["VaccinationDate"].Value.ToString();
        }
    }
}
