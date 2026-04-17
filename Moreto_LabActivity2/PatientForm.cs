using System;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public class PatientForm : Form
    {
        private Label lblName, lblAge, lblAddress, lblDiagnosis;
        private TextBox txtName, txtAge, txtAddress, txtDiagnosis;
        private Button btnSave;

        public PatientForm()
        {
            this.Text = "Patient Record";
            this.Size = new System.Drawing.Size(360, 280);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.WindowState = FormWindowState.Normal;
            BuildUI();
        }

        private void BuildUI()
        {
            int lx = 12, tx = 120, y = 16, gap = 38;

            lblName      = MakeLabel("Patient Name:", lx, y);
            txtName      = MakeTextBox(tx, y); y += gap;

            lblAge       = MakeLabel("Age:", lx, y);
            txtAge       = MakeTextBox(tx, y); y += gap;

            lblAddress   = MakeLabel("Address:", lx, y);
            txtAddress   = MakeTextBox(tx, y); y += gap;

            lblDiagnosis = MakeLabel("Diagnosis:", lx, y);
            txtDiagnosis = MakeTextBox(tx, y); y += gap;

            btnSave = new Button { Text = "Save Patient", Left = tx, Top = y, Width = 110, Height = 28 };
            btnSave.Click += (s, e) =>
                MessageBox.Show($"Patient '{txtName.Text}' saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Controls.AddRange(new Control[]
            {
                lblName, txtName, lblAge, txtAge,
                lblAddress, txtAddress, lblDiagnosis, txtDiagnosis, btnSave
            });
        }

        private Label MakeLabel(string text, int x, int y) =>
            new Label { Text = text, Left = x, Top = y + 3, Width = 105, AutoSize = false };

        private TextBox MakeTextBox(int x, int y) =>
            new TextBox { Left = x, Top = y, Width = 200 };
    }
}
