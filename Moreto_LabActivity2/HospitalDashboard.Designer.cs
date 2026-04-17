namespace HospitalManagementSystem
{
    partial class HospitalDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newPatientMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDoctorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newBillingMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exitMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalMenuItem;

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton patientToolButton;
        private System.Windows.Forms.ToolStripButton doctorToolButton;
        private System.Windows.Forms.ToolStripButton billingToolButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton arrangeToolButton;

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem openPatientContextItem;
        private System.Windows.Forms.ToolStripMenuItem openDoctorContextItem;
        private System.Windows.Forms.ToolStripSeparator contextSeparator;
        private System.Windows.Forms.ToolStripMenuItem closeAllContextItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            fileMenuItem = new ToolStripMenuItem();
            newPatientMenuItem = new ToolStripMenuItem();
            newDoctorMenuItem = new ToolStripMenuItem();
            newBillingMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitMenuItem = new ToolStripMenuItem();
            windowMenuItem = new ToolStripMenuItem();
            cascadeMenuItem = new ToolStripMenuItem();
            tileHorizontalMenuItem = new ToolStripMenuItem();
            tileVerticalMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            patientToolButton = new ToolStripButton();
            doctorToolButton = new ToolStripButton();
            billingToolButton = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            arrangeToolButton = new ToolStripButton();
            contextMenuStrip1 = new ContextMenuStrip(components);
            openPatientContextItem = new ToolStripMenuItem();
            openDoctorContextItem = new ToolStripMenuItem();
            contextSeparator = new ToolStripSeparator();
            closeAllContextItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileMenuItem, windowMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(397, 24);
            menuStrip1.TabIndex = 2;
            // 
            // fileMenuItem
            // 
            fileMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newPatientMenuItem, newDoctorMenuItem, newBillingMenuItem, toolStripSeparator1, exitMenuItem });
            fileMenuItem.Name = "fileMenuItem";
            fileMenuItem.Size = new Size(37, 20);
            fileMenuItem.Text = "File";
            // 
            // newPatientMenuItem
            // 
            newPatientMenuItem.Name = "newPatientMenuItem";
            newPatientMenuItem.Size = new Size(138, 22);
            newPatientMenuItem.Text = "New Patient";
            newPatientMenuItem.Click += newPatientMenuItem_Click;
            // 
            // newDoctorMenuItem
            // 
            newDoctorMenuItem.Name = "newDoctorMenuItem";
            newDoctorMenuItem.Size = new Size(138, 22);
            newDoctorMenuItem.Text = "New Doctor";
            newDoctorMenuItem.Click += newDoctorMenuItem_Click;
            // 
            // newBillingMenuItem
            // 
            newBillingMenuItem.Name = "newBillingMenuItem";
            newBillingMenuItem.Size = new Size(138, 22);
            newBillingMenuItem.Text = "New Billing";
            newBillingMenuItem.Click += newBillingMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(135, 6);
            // 
            // exitMenuItem
            // 
            exitMenuItem.Name = "exitMenuItem";
            exitMenuItem.Size = new Size(138, 22);
            exitMenuItem.Text = "Exit";
            exitMenuItem.Click += exitMenuItem_Click;
            // 
            // windowMenuItem
            // 
            windowMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cascadeMenuItem, tileHorizontalMenuItem, tileVerticalMenuItem });
            windowMenuItem.Name = "windowMenuItem";
            windowMenuItem.Size = new Size(63, 20);
            windowMenuItem.Text = "Window";
            // 
            // cascadeMenuItem
            // 
            cascadeMenuItem.Name = "cascadeMenuItem";
            cascadeMenuItem.Size = new Size(151, 22);
            cascadeMenuItem.Text = "Cascade";
            cascadeMenuItem.Click += cascadeMenuItem_Click;
            // 
            // tileHorizontalMenuItem
            // 
            tileHorizontalMenuItem.Name = "tileHorizontalMenuItem";
            tileHorizontalMenuItem.Size = new Size(151, 22);
            tileHorizontalMenuItem.Text = "Tile Horizontal";
            tileHorizontalMenuItem.Click += tileHorizontalMenuItem_Click;
            // 
            // tileVerticalMenuItem
            // 
            tileVerticalMenuItem.Name = "tileVerticalMenuItem";
            tileVerticalMenuItem.Size = new Size(151, 22);
            tileVerticalMenuItem.Text = "Tile Vertical";
            tileVerticalMenuItem.Click += tileVerticalMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { patientToolButton, doctorToolButton, billingToolButton, toolStripSeparator2, arrangeToolButton });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(397, 25);
            toolStrip1.TabIndex = 1;
            // 
            // patientToolButton
            // 
            patientToolButton.Name = "patientToolButton";
            patientToolButton.Size = new Size(79, 22);
            patientToolButton.Text = "Patient Form";
            patientToolButton.Click += patientToolButton_Click;
            // 
            // doctorToolButton
            // 
            doctorToolButton.Name = "doctorToolButton";
            doctorToolButton.Size = new Size(78, 22);
            doctorToolButton.Text = "Doctor Form";
            doctorToolButton.Click += doctorToolButton_Click;
            // 
            // billingToolButton
            // 
            billingToolButton.Name = "billingToolButton";
            billingToolButton.Size = new Size(75, 22);
            billingToolButton.Text = "Billing Form";
            billingToolButton.Click += billingToolButton_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // arrangeToolButton
            // 
            arrangeToolButton.Name = "arrangeToolButton";
            arrangeToolButton.Size = new Size(105, 22);
            arrangeToolButton.Text = "Arrange Windows";
            arrangeToolButton.Click += arrangeToolButton_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { openPatientContextItem, openDoctorContextItem, contextSeparator, closeAllContextItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(175, 76);
            // 
            // openPatientContextItem
            // 
            openPatientContextItem.Name = "openPatientContextItem";
            openPatientContextItem.Size = new Size(174, 22);
            openPatientContextItem.Text = "Open Patient Form";
            openPatientContextItem.Click += openPatientContextItem_Click;
            // 
            // openDoctorContextItem
            // 
            openDoctorContextItem.Name = "openDoctorContextItem";
            openDoctorContextItem.Size = new Size(174, 22);
            openDoctorContextItem.Text = "Open Doctor Form";
            openDoctorContextItem.Click += openDoctorContextItem_Click;
            // 
            // contextSeparator
            // 
            contextSeparator.Name = "contextSeparator";
            contextSeparator.Size = new Size(171, 6);
            // 
            // closeAllContextItem
            // 
            closeAllContextItem.Name = "closeAllContextItem";
            closeAllContextItem.Size = new Size(174, 22);
            closeAllContextItem.Text = "Close All Windows";
            closeAllContextItem.Click += closeAllContextItem_Click;
            // 
            // HospitalDashboard
            // 
            ClientSize = new Size(397, 261);
            ContextMenuStrip = contextMenuStrip1;
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "HospitalDashboard";
            Text = "Hospital Management System";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
