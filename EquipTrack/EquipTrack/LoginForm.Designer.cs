namespace EquipTrack
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.Label lblSignIn;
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

        private System.Windows.Forms.Panel pnlSignIn;

        private void InitializeComponent()
        {
            pnlSignIn = new System.Windows.Forms.Panel();
            pnlBrand = new System.Windows.Forms.Panel();
            lblBrand = new System.Windows.Forms.Label();
            lblTag = new System.Windows.Forms.Label();
            lblSignIn = new System.Windows.Forms.Label();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            btnSignIn = new System.Windows.Forms.Button();
            pnlBrand.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = System.Drawing.Color.FromArgb(32, 35, 52);
            pnlBrand.Controls.Add(lblBrand);
            pnlBrand.Controls.Add(lblTag);
            pnlBrand.Location = new System.Drawing.Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new System.Drawing.Size(330, 540);
            pnlBrand.TabIndex = 0;
            // 
            // lblBrand
            // 
            lblBrand.BackColor = System.Drawing.Color.FromArgb(32, 35, 52);
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            lblBrand.Location = new System.Drawing.Point(32, 198);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new System.Drawing.Size(266, 60);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "EquipTrack";
            lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTag
            // 
            lblTag.BackColor = System.Drawing.Color.FromArgb(32, 35, 52);
            lblTag.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblTag.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            lblTag.Location = new System.Drawing.Point(32, 264);
            lblTag.Name = "lblTag";
            lblTag.Size = new System.Drawing.Size(266, 75);
            lblTag.TabIndex = 2;
            lblTag.Text = "Shared equipment that is easy to find, accountable, and ready for use.";
            lblTag.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSignIn
            // 
            lblSignIn.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblSignIn.ForeColor = System.Drawing.Color.FromArgb(32, 37, 54);
            lblSignIn.Location = new System.Drawing.Point(32, 32);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new System.Drawing.Size(336, 40);
            lblSignIn.TabIndex = 3;
            lblSignIn.Text = "Sign in";
            lblSignIn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUsername
            // 
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblUsername.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblUsername.Location = new System.Drawing.Point(32, 100);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(336, 18);
            lblUsername.TabIndex = 6;
            lblUsername.Text = "USERNAME";
            lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUsername.Location = new System.Drawing.Point(32, 122);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(336, 23);
            txtUsername.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblPassword.Location = new System.Drawing.Point(32, 172);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(336, 18);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "PASSWORD";
            lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.Location = new System.Drawing.Point(32, 194);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(336, 23);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = System.Drawing.Color.FromArgb(91, 67, 181);
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSignIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSignIn.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            btnSignIn.Location = new System.Drawing.Point(32, 253);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new System.Drawing.Size(336, 42);
            btnSignIn.TabIndex = 10;
            btnSignIn.Text = "Sign in";
            btnSignIn.UseVisualStyleBackColor = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            ClientSize = new System.Drawing.Size(800, 540);
            Controls.Add(pnlBrand);
            pnlSignIn.Name = "pnlSignIn";
            pnlSignIn.BackColor = System.Drawing.Color.White;
            pnlSignIn.Location = new System.Drawing.Point(365, 108);
            pnlSignIn.Size = new System.Drawing.Size(400, 324);
            Controls.Add(pnlSignIn);
            pnlSignIn.Controls.Add(lblSignIn);
            pnlSignIn.Controls.Add(lblUsername);
            pnlSignIn.Controls.Add(txtUsername);
            pnlSignIn.Controls.Add(lblPassword);
            pnlSignIn.Controls.Add(txtPassword);
            pnlSignIn.Controls.Add(btnSignIn);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "EquipTrack - Login";
            pnlBrand.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
