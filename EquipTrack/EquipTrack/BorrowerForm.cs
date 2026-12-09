using System;
using System.Drawing;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public sealed partial class BorrowerForm : Form
    {
        private readonly BorrowerManager manager = new BorrowerManager();

        public BorrowerForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            btnSave.Click += SaveBorrower;
            btnClear.Click += (sender, e) => ClearInputs();
            grid.CellClick += SelectBorrower;
            LoadBorrowers();
            FormNavigation.Wire(this);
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
