using System;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.Text = "Hospital Management System";
            this.WindowState = FormWindowState.Maximized;
        }

        // ── MenuStrip handlers ────────────────────────────────────────────────
        private void newPatientMenuItem_Click(object sender, EventArgs e) => OpenChild(new PatientForm());
        private void newDoctorMenuItem_Click(object sender, EventArgs e)  => OpenChild(new DoctorForm());
        private void newBillingMenuItem_Click(object sender, EventArgs e) => OpenChild(new BillingForm());

        private void exitMenuItem_Click(object sender, EventArgs e) => Application.Exit();

        private void cascadeMenuItem_Click(object sender, EventArgs e)        => this.LayoutMdi(MdiLayout.Cascade);
        private void tileHorizontalMenuItem_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileHorizontal);
        private void tileVerticalMenuItem_Click(object sender, EventArgs e)   => this.LayoutMdi(MdiLayout.TileVertical);

        // ── ToolStrip handlers ────────────────────────────────────────────────
        private void patientToolButton_Click(object sender, EventArgs e)  => OpenChild(new PatientForm());
        private void doctorToolButton_Click(object sender, EventArgs e)   => OpenChild(new DoctorForm());
        private void billingToolButton_Click(object sender, EventArgs e)  => OpenChild(new BillingForm());
        private void arrangeToolButton_Click(object sender, EventArgs e)  => this.LayoutMdi(MdiLayout.Cascade);

        // ── ContextMenuStrip handlers ─────────────────────────────────────────
        private void openPatientContextItem_Click(object sender, EventArgs e) => OpenChild(new PatientForm());
        private void openDoctorContextItem_Click(object sender, EventArgs e)  => OpenChild(new DoctorForm());
        private void closeAllContextItem_Click(object sender, EventArgs e)    => CloseAllChildren();

        // ── Helpers ───────────────────────────────────────────────────────────
        private void OpenChild(Form child)
        {
            child.MdiParent = this;
            child.Show();
        }

        private void CloseAllChildren()
        {
            foreach (Form child in this.MdiChildren)
                child.Close();
        }
    }
}
