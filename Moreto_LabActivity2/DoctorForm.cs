using System;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public class DoctorForm : Form
    {
        private Label lblName, lblSpecialization;
        private TextBox txtName;
        private ComboBox cboSpecialization;
        private Button btnSave;

        public DoctorForm()
        {
            this.Text = "Doctor Profile";
            this.Size = new System.Drawing.Size(340, 190);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.WindowState = FormWindowState.Normal;
            BuildUI();
        }

        private void BuildUI()
        {
            int lx = 12, tx = 130, y = 18, gap = 40;

            lblName           = new Label  { Text = "Doctor Name:",      Left = lx, Top = y + 3, Width = 115, AutoSize = false };
            txtName           = new TextBox { Left = tx, Top = y,        Width = 170 }; y += gap;

            lblSpecialization = new Label  { Text = "Specialization:",   Left = lx, Top = y + 3, Width = 115, AutoSize = false };
            cboSpecialization = new ComboBox
            {
                Left = tx, Top = y, Width = 170,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboSpecialization.Items.AddRange(new object[]
            {
                "Cardiology", "Neurology", "Pediatrics",
                "Orthopedics", "General Medicine", "Radiology", "Oncology"
            });
            cboSpecialization.SelectedIndex = 0;
            y += gap;

            btnSave = new Button { Text = "Save Doctor", Left = tx, Top = y, Width = 110, Height = 28 };
            btnSave.Click += (s, e) =>
                MessageBox.Show($"Dr. '{txtName.Text}' ({cboSpecialization.Text}) saved.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Controls.AddRange(new Control[]
            {
                lblName, txtName, lblSpecialization, cboSpecialization, btnSave
            });
        }
    }
}
