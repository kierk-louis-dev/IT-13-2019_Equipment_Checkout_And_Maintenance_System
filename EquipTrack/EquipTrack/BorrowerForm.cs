using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public sealed partial class BorrowerForm : Form
    {
        private readonly BorrowerManager manager = new BorrowerManager();
        private int? selectedBorrowerId;

        public BorrowerForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            btnSave.Click += SaveBorrower;
            btnClear.Click += (sender, e) => ClearInputs();
            btnBack.Click += (sender, e) => Close();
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
            selectedBorrowerId = borrower.UserId;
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

            string borrowerCode = txtCode.Text.Trim();
            Borrower duplicate = manager.Find(borrowerCode);
            if (duplicate != null && (!selectedBorrowerId.HasValue || duplicate.UserId != selectedBorrowerId.Value))
            {
                MessageBox.Show("That borrower ID is already in use.", "Duplicate borrower ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Borrower borrower = selectedBorrowerId.HasValue
                ? manager.GetAll().FirstOrDefault(item => item.UserId == selectedBorrowerId.Value)
                : duplicate;
            bool created = borrower == null;
            if (numLimit.Value < 1)
            {
                MessageBox.Show("Borrowing limit must be at least one.", "Invalid borrowing limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string previousCode = borrower?.BorrowerCode;
            string previousName = borrower?.FullName;
            string previousDepartment = borrower?.DepartmentOrClass;
            string previousContact = borrower?.ContactNumber;
            int previousLimit = borrower == null ? 0 : borrower.BorrowingLimit;
            bool previousEligibility = borrower != null && borrower.IsEligible;
            if (borrower == null)
            {
                borrower = new Borrower { UserId = manager.GetAll().Count == 0 ? 1 : manager.GetAll().Max(item => item.UserId) + 1, BorrowerCode = borrowerCode };
                manager.GetAll().Add(borrower);
            }
            borrower.BorrowerCode = borrowerCode;
            borrower.FullName = txtName.Text.Trim();
            borrower.DepartmentOrClass = txtDepartment.Text.Trim();
            borrower.ContactNumber = txtContact.Text.Trim();
            borrower.BorrowingLimit = (int)numLimit.Value;
            borrower.IsEligible = chkEligible.Checked;
            try
            {
                InMemoryStore.Save();
            }
            catch (Exception ex)
            {
                if (created)
                    manager.GetAll().Remove(borrower);
                else
                {
                    borrower.FullName = previousName;
                    borrower.BorrowerCode = previousCode;
                    borrower.DepartmentOrClass = previousDepartment;
                    borrower.ContactNumber = previousContact;
                    borrower.BorrowingLimit = previousLimit;
                    borrower.IsEligible = previousEligibility;
                }
                MessageBox.Show("Borrower changes could not be saved: " + ex.Message, "Save failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadBorrowers();
                return;
            }
            LoadBorrowers();
            selectedBorrowerId = borrower.UserId;
            lblMessage.Text = "Borrower saved.";
            lblMessage.ForeColor = Color.DarkGreen;
        }

        private void ClearInputs()
        {
            selectedBorrowerId = null;
            txtCode.Clear(); txtName.Clear(); txtDepartment.Clear(); txtContact.Clear(); numLimit.Value = 3; chkEligible.Checked = true;
        }
    }
}
