namespace EquipTrack
{
    partial class ServiceHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAsset;
        private System.Windows.Forms.ComboBox cmbEquipment;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblOrders;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.Button btnClose;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAsset = new System.Windows.Forms.Label();
            this.cmbEquipment = new System.Windows.Forms.ComboBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblOrders = new System.Windows.Forms.Label();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.lblRecords = new System.Windows.Forms.Label();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Size = new System.Drawing.Size(500, 34);
            this.lblTitle.Text = "Service history";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.lblTitle);
            // lblAsset
            this.lblAsset.Name = "lblAsset";
            this.lblAsset.Location = new System.Drawing.Point(20, 62);
            this.lblAsset.Size = new System.Drawing.Size(300, 18);
            this.lblAsset.Text = "ASSET";
            this.lblAsset.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAsset.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.Controls.Add(this.lblAsset);
            // cmbEquipment
            this.cmbEquipment.Name = "cmbEquipment";
            this.cmbEquipment.Location = new System.Drawing.Point(20, 84);
            this.cmbEquipment.Size = new System.Drawing.Size(420, 27);
            this.cmbEquipment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Controls.Add(this.cmbEquipment);
            // lblSummary
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Location = new System.Drawing.Point(460, 86);
            this.lblSummary.Size = new System.Drawing.Size(520, 23);
            this.Controls.Add(this.lblSummary);
            // lblOrders
            this.lblOrders.Name = "lblOrders";
            this.lblOrders.Location = new System.Drawing.Point(20, 126);
            this.lblOrders.Size = new System.Drawing.Size(300, 18);
            this.lblOrders.Text = "WORK ORDERS";
            this.lblOrders.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblOrders.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.Controls.Add(this.lblOrders);
            // dgvOrders
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.Location = new System.Drawing.Point(20, 148);
            this.dgvOrders.Size = new System.Drawing.Size(960, 180);
            this.Controls.Add(this.dgvOrders);
            // lblRecords
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Location = new System.Drawing.Point(20, 342);
            this.lblRecords.Size = new System.Drawing.Size(300, 18);
            this.lblRecords.Text = "COMPLETED MAINTENANCE RECORDS";
            this.lblRecords.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblRecords.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.Controls.Add(this.lblRecords);
            // dgvRecords
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.Location = new System.Drawing.Point(20, 364);
            this.dgvRecords.Size = new System.Drawing.Size(960, 176);
            this.Controls.Add(this.dgvRecords);
            // btnClose
            this.btnClose.Name = "btnClose";
            this.btnClose.Location = new System.Drawing.Point(870, 552);
            this.btnClose.Size = new System.Drawing.Size(110, 34);
            this.btnClose.Text = "Close";
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnClose.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnClose);
            // ServiceHistoryForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F6FA");
            this.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Name = "ServiceHistoryForm";
            this.Text = "Service history - EquipTrack";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
