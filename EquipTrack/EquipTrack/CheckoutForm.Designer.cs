namespace EquipTrack
{
    partial class CheckoutForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavEquipment;
        private System.Windows.Forms.Button btnNavBorrowers;
        private System.Windows.Forms.Button btnNavReservations;
        private System.Windows.Forms.Button btnNavCheckout;
        private System.Windows.Forms.Button btnNavReturns;
        private System.Windows.Forms.Button btnNavMaintenance;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlBorrower;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblBorrowerId;
        private System.Windows.Forms.TextBox txtBorrowerId;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblBName;
        private System.Windows.Forms.Label chipElig;
        private System.Windows.Forms.Label chipLimit;
        private System.Windows.Forms.Label chipOver;
        private System.Windows.Forms.Panel pnlItems;
        private System.Windows.Forms.Label lblI;
        private System.Windows.Forms.Label lblAssetTag;
        private System.Windows.Forms.TextBox txtAssetTag;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvCheckoutItems;
        private System.Windows.Forms.Panel pnlTerms;
        private System.Windows.Forms.Label lblT;
        private System.Windows.Forms.Label lblCheckoutDate;
        private System.Windows.Forms.DateTimePicker dtpCheckoutDate;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ComboBox cmbCondition;
        private System.Windows.Forms.Label lblStaff;
        private System.Windows.Forms.TextBox txtStaff;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCheckoutItemsCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCheckoutItemsCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCheckoutItemsCol2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // CheckoutForm
            // 
            this.ClientSize = new System.Drawing.Size(400, 301);
            this.Name = "CheckoutForm";
            this.Load += new System.EventHandler(this.CheckoutForm_Load);
            this.ResumeLayout(false);

        }
    }
}
