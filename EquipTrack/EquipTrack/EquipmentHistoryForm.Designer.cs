namespace EquipTrack
{
    partial class EquipmentHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Button btnService;
        private System.Windows.Forms.Button btnClose;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.btnService = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Size = new System.Drawing.Size(940, 32);
            this.lblTitle.Text = "Equipment history";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.lblTitle);
            // grid
            this.grid.Name = "grid";
            this.grid.Location = new System.Drawing.Point(20, 62);
            this.grid.Size = new System.Drawing.Size(960, 416);
            this.Controls.Add(this.grid);
            // btnService
            this.btnService.Name = "btnService";
            this.btnService.Location = new System.Drawing.Point(716, 492);
            this.btnService.Size = new System.Drawing.Size(140, 34);
            this.btnService.Text = "Service history";
            this.btnService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnService.UseVisualStyleBackColor = false;
            this.btnService.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnService.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnService.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnService.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnService);
            // btnClose
            this.btnClose.Name = "btnClose";
            this.btnClose.Location = new System.Drawing.Point(870, 492);
            this.btnClose.Size = new System.Drawing.Size(110, 34);
            this.btnClose.Text = "Close";
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnClose.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnClose);
            // EquipmentHistoryForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F6FA");
            this.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.ClientSize = new System.Drawing.Size(1000, 540);
            this.Name = "EquipmentHistoryForm";
            this.Text = "Equipment history - EquipTrack";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
