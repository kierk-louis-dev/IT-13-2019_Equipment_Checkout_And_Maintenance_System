namespace EquipTrack
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.Label lblSignIn;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnSignIn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblTag = new System.Windows.Forms.Label();
            this.lblSignIn = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnSignIn = new System.Windows.Forms.Button();
            // pnlBrand
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Size = new System.Drawing.Size(560, 780);
            this.pnlBrand.TabIndex = 0;
            this.pnlBrand.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.Controls.Add(this.pnlBrand);
            // lblBrand
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Location = new System.Drawing.Point(60, 560);
            this.lblBrand.Size = new System.Drawing.Size(440, 60);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "EquipTrack";
            this.lblBrand.AutoSize = false;
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblBrand.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.lblBrand.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlBrand.Controls.Add(this.lblBrand);
            // lblTag
            this.lblTag.Name = "lblTag";
            this.lblTag.Location = new System.Drawing.Point(60, 625);
            this.lblTag.Size = new System.Drawing.Size(440, 60);
            this.lblTag.TabIndex = 2;
            this.lblTag.Text = "Shared equipment that is easy to find, accountable, and ready for use.";
            this.lblTag.AutoSize = false;
            this.lblTag.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTag.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblTag.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.lblTag.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.pnlBrand.Controls.Add(this.lblTag);
            // lblSignIn
            this.lblSignIn.Name = "lblSignIn";
            this.lblSignIn.Location = new System.Drawing.Point(680, 200);
            this.lblSignIn.Size = new System.Drawing.Size(380, 40);
            this.lblSignIn.TabIndex = 3;
            this.lblSignIn.Text = "Sign in";
            this.lblSignIn.AutoSize = false;
            this.lblSignIn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSignIn.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSignIn.ForeColor = System.Drawing.ColorTranslator.FromHtml("#1B2433");
            this.Controls.Add(this.lblSignIn);
            // lblRole
            this.lblRole.Name = "lblRole";
            this.lblRole.Location = new System.Drawing.Point(680, 260);
            this.lblRole.Size = new System.Drawing.Size(380, 16);
            this.lblRole.TabIndex = 4;
            this.lblRole.Text = "ROLE";
            this.lblRole.AutoSize = false;
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.Controls.Add(this.lblRole);
            // cmbRole
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Location = new System.Drawing.Point(680, 278);
            this.cmbRole.Size = new System.Drawing.Size(380, 27);
            this.cmbRole.TabIndex = 5;
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Items.AddRange(new object[] { "Admin / Equipment Manager", "Staff", "Borrower" });
            this.cmbRole.SelectedIndex = 0;
            this.Controls.Add(this.cmbRole);
            // lblUsername
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Location = new System.Drawing.Point(680, 330);
            this.lblUsername.Size = new System.Drawing.Size(380, 16);
            this.lblUsername.TabIndex = 6;
            this.lblUsername.Text = "USERNAME";
            this.lblUsername.AutoSize = false;
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.Controls.Add(this.lblUsername);
            // txtUsername
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Location = new System.Drawing.Point(680, 348);
            this.txtUsername.Size = new System.Drawing.Size(380, 27);
            this.txtUsername.TabIndex = 7;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.txtUsername);
            // lblPassword
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Location = new System.Drawing.Point(680, 400);
            this.lblPassword.Size = new System.Drawing.Size(380, 16);
            this.lblPassword.TabIndex = 8;
            this.lblPassword.Text = "PASSWORD";
            this.lblPassword.AutoSize = false;
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.Controls.Add(this.lblPassword);
            // txtPassword
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new System.Drawing.Point(680, 418);
            this.txtPassword.Size = new System.Drawing.Size(380, 27);
            this.txtPassword.TabIndex = 9;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;
            this.Controls.Add(this.txtPassword);
            // btnSignIn
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Location = new System.Drawing.Point(680, 480);
            this.btnSignIn.Size = new System.Drawing.Size(380, 34);
            this.btnSignIn.TabIndex = 10;
            this.btnSignIn.Text = "Sign in";
            this.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignIn.UseVisualStyleBackColor = false;
            this.btnSignIn.BackColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");this.btnSignIn.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnSignIn.FlatAppearance.BorderSize = 0;
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnSignIn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F5F8");this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "LoginForm";this.Text = "EquipTrack - Login";
            this.ResumeLayout(false);this.PerformLayout();
        }
    }
}
