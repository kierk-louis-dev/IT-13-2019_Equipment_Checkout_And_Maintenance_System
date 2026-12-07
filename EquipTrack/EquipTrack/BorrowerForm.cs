using System;
using System.Drawing;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public sealed class BorrowerForm : Form
    {
        private readonly BorrowerManager manager = new BorrowerManager();
        private readonly DataGridView grid = new DataGridView();
        private readonly TextBox txtCode = new TextBox();
        private readonly TextBox txtName = new TextBox();
        private readonly TextBox txtDepartment = new TextBox();
        private readonly TextBox txtContact = new TextBox();
        private readonly NumericUpDown numLimit = new NumericUpDown();
        private readonly CheckBox chkEligible = new CheckBox();
        private readonly Label lblMessage = new Label();

        public BorrowerForm()
        {
            Text = "Borrowers - EquipTrack";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1000, 650);
            BuildControls();
            LoadBorrowers();
            FormNavigation.Wire(this);
        }

        private void BuildControls()
        {
            Label title = new Label { Text = "Borrower Management", Font = new Font("Segoe UI", 18F, FontStyle.Bold), Location = new Point(24, 20), AutoSize = true };
            Controls.Add(title);
            Controls.Add(new Label { Text = "Borrower ID", Location = new Point(24, 75), AutoSize = true });
            txtCode.Location = new Point(24, 95); txtCode.Width = 150; Controls.Add(txtCode);
            Controls.Add(new Label { Text = "Full name", Location = new Point(190, 75), AutoSize = true });
            txtName.Location = new Point(190, 95); txtName.Width = 190; Controls.Add(txtName);
            Controls.Add(new Label { Text = "Department / class", Location = new Point(400, 75), AutoSize = true });
            txtDepartment.Location = new Point(400, 95); txtDepartment.Width = 180; Controls.Add(txtDepartment);
            Controls.Add(new Label { Text = "Contact", Location = new Point(600, 75), AutoSize = true });
            txtContact.Location = new Point(600, 95); txtContact.Width = 140; Controls.Add(txtContact);
            Controls.Add(new Label { Text = "Limit", Location = new Point(760, 75), AutoSize = true });
            numLimit.Location = new Point(760, 95); numLimit.Minimum = 1; numLimit.Maximum = 20; numLimit.Value = 3; Controls.Add(numLimit);
            chkEligible.Text = "Eligible"; chkEligible.Checked = true; chkEligible.Location = new Point(840, 94); Controls.Add(chkEligible);

            Button btnSave = new Button { Text = "Save borrower", Location = new Point(24, 140), Width = 130 };
            btnSave.Click += SaveBorrower;
            Controls.Add(btnSave);
            Button btnClear = new Button { Text = "Clear", Location = new Point(165, 140), Width = 80 };
            btnClear.Click += delegate { ClearInputs(); };
            Controls.Add(btnClear);
            lblMessage.Location = new Point(260, 145); lblMessage.AutoSize = true; Controls.Add(lblMessage);

            grid.Location = new Point(24, 195); grid.Size = new Size(920, 350); grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AutoGenerateColumns = true; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.CellClick += SelectBorrower;
            Controls.Add(grid);
        }

        private void LoadBorrowers()
        {
            grid.DataSource = null;
            grid.DataSource = manager.GetAll();
            if (grid.Columns["Password"] != null) grid.Columns["Password"].Visible = false;
            if (grid.Columns["Role"] != null) grid.Columns["Role"].Visible = false;
        }

        private void SelectBorrower(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= manager.GetAll().Count) return;
            Borrower borrower = manager.GetAll()[e.RowIndex];
            txtCode.Text = borrower.BorrowerCode;
            txtName.Text = borrower.FullName;
            txtDepartment.Text = borrower.DepartmentOrClass;
            txtContact.Text = borrower.ContactNumber;
            numLimit.Value = borrower.BorrowingLimit;
            chkEligible.Checked = borrower.IsEligible;
        }

        private void SaveBorrower(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                MessageBox.Show("Borrower ID, full name, and department/class are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Borrower borrower = manager.Find(txtCode.Text.Trim());
            if (borrower == null)
            {
                borrower = new Borrower { UserId = manager.GetAll().Count + 1, BorrowerCode = txtCode.Text.Trim() };
                manager.GetAll().Add(borrower);
            }
            borrower.FullName = txtName.Text.Trim();
            borrower.DepartmentOrClass = txtDepartment.Text.Trim();
            borrower.ContactNumber = txtContact.Text.Trim();
            borrower.BorrowingLimit = (int)numLimit.Value;
            borrower.IsEligible = chkEligible.Checked;
            LoadBorrowers();
            lblMessage.Text = "Borrower saved.";
            lblMessage.ForeColor = Color.DarkGreen;
        }

        private void ClearInputs()
        {
            txtCode.Clear(); txtName.Clear(); txtDepartment.Clear(); txtContact.Clear(); numLimit.Value = 3; chkEligible.Checked = true;
        }
    }
}
