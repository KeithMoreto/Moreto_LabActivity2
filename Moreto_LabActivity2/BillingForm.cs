using System;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public class BillingForm : Form
    {
        private Label lblPatient, lblAmount, lblStatus;
        private TextBox txtPatient, txtAmount;
        private ComboBox cboStatus;
        private Button btnSave;

        public BillingForm()
        {
            this.Text = "Billing Form";
            this.Size = new System.Drawing.Size(340, 210);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.WindowState = FormWindowState.Normal;
            BuildUI();
        }

        private void BuildUI()
        {
            int lx = 12, tx = 130, y = 18, gap = 40;

            lblPatient = new Label  { Text = "Patient Name:",    Left = lx, Top = y + 3, Width = 115, AutoSize = false };
            txtPatient = new TextBox { Left = tx, Top = y,       Width = 170 }; y += gap;

            lblAmount  = new Label  { Text = "Amount (₱):",      Left = lx, Top = y + 3, Width = 115, AutoSize = false };
            txtAmount  = new TextBox { Left = tx, Top = y,        Width = 170 }; y += gap;

            lblStatus  = new Label  { Text = "Payment Status:",  Left = lx, Top = y + 3, Width = 115, AutoSize = false };
            cboStatus  = new ComboBox
            {
                Left = tx, Top = y, Width = 170,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboStatus.Items.AddRange(new object[] { "Pending", "Paid", "Partial", "Overdue" });
            cboStatus.SelectedIndex = 0;
            y += gap;

            btnSave = new Button { Text = "Save Billing", Left = tx, Top = y, Width = 110, Height = 28 };
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPatient.Text) || string.IsNullOrWhiteSpace(txtAmount.Text))
                {
                    MessageBox.Show("Please fill in Patient Name and Amount.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show(
                    $"Billing for '{txtPatient.Text}'\nAmount: ₱{txtAmount.Text}\nStatus: {cboStatus.Text}",
                    "Billing Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            this.Controls.AddRange(new Control[]
            {
                lblPatient, txtPatient, lblAmount, txtAmount,
                lblStatus, cboStatus, btnSave
            });
        }
    }
}
