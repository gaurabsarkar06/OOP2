namespace DetailsForm
{
    partial class LoginForm
    {
       
        private System.ComponentModel.IContainer components = null;

       
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            chkShow = new CheckBox();
            btnLogin = new Button();
            btnClear = new Button();
            lnkRegister = new LinkLabel();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.Window;
            lblTitle.Location = new Point(108, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(102, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "LOGIN";
            lblTitle.Click += label1_Click;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUser.Location = new Point(17, 144);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(106, 28);
            lblUser.TabIndex = 1;
            lblUser.Text = "Username";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPass.Location = new Point(17, 236);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(101, 28);
            lblPass.TabIndex = 2;
            lblPass.Text = "Password";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(17, 175);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(265, 27);
            txtUser.TabIndex = 3;
            txtUser.TextChanged += txtUser_TextChanged;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(20, 267);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(265, 27);
            txtPass.TabIndex = 4;
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.BackColor = SystemColors.HighlightText;
            chkShow.Location = new Point(20, 300);
            chkShow.Name = "chkShow";
            chkShow.Size = new Size(132, 24);
            chkShow.TabIndex = 5;
            chkShow.Text = "Show Password";
            chkShow.UseVisualStyleBackColor = false;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(116, 398);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(94, 29);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(116, 445);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // lnkRegister
            // 
            lnkRegister.AutoSize = true;
            lnkRegister.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkRegister.LinkColor = Color.White;
            lnkRegister.Location = new Point(40, 515);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(219, 28);
            lnkRegister.TabIndex = 8;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "New user? Register here";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Red;
            ClientSize = new Size(297, 552);
            Controls.Add(lnkRegister);
            Controls.Add(btnClear);
            Controls.Add(btnLogin);
            Controls.Add(chkShow);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(lblUser);
            Controls.Add(lblTitle);
            Name = "LoginForm";
            Text = "LoginForm";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private CheckBox chkShow;
        private Button btnLogin;
        private Button btnClear;
        private LinkLabel lnkRegister;
    }
}