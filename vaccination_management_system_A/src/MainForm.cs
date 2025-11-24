
using System;
using System.Windows.Forms;

namespace VaccinationManagementSystem
{
    public class MainForm : Form
    {
        private string _username;
        private string _role;

        private Button btnCitizens;
        private Button btnVaccines;
        private Button btnVaccinations;
        private Button btnReports;

        public MainForm(string username, string role)
        {
            _username = username;
            _role = role;

            this.Text = "Vaccination Management - Main";
            this.Width = 500;
            this.Height = 300;

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Label lblWelcome = new Label()
            {
                Text = $"Logged in as: {_username} (Role: {_role})",
                Left = 20,
                Top = 20,
                Width = 400
            };

            btnCitizens = new Button() { Text = "Citizens", Left = 20, Top = 60, Width = 120 };
            btnVaccines = new Button() { Text = "Vaccines", Left = 160, Top = 60, Width = 120 };
            btnVaccinations = new Button() { Text = "Vaccinations", Left = 300, Top = 60, Width = 120 };
            btnReports = new Button() { Text = "Reports", Left = 20, Top = 110, Width = 120 };

            btnCitizens.Click += (s, e) => { new CitizenForm().ShowDialog(); };
            btnVaccines.Click += (s, e) => { new VaccineForm().ShowDialog(); };
            btnVaccinations.Click += (s, e) => { new VaccinationRecordForm().ShowDialog(); };
            btnReports.Click += (s, e) => { MessageBox.Show("Reports can be implemented using SQL queries.", "Info"); };

            Controls.Add(lblWelcome);
            Controls.Add(btnCitizens);
            Controls.Add(btnVaccines);
            Controls.Add(btnVaccinations);
            Controls.Add(btnReports);
        }
    }
}
