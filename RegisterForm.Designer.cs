namespace DetailsForm
{
    partial class RegisterForm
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
            lblName = new Label();
            lblEmail = new Label();
            lblUser = new Label();
            lblPass = new Label();
            lblConfirm = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtUser = new TextBox();
            txtPass = new TextBox();
            txtConfirm = new TextBox();
            chkShow = new CheckBox();
            btnRegister = new Button();
            btnClear = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ButtonHighlight;
            lblTitle.Location = new Point(394, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(156, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "REGISTER";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(162, 79);
            lblName.Name = "lblName";
            lblName.Size = new Size(108, 28);
            lblName.TabIndex = 1;
            lblName.Text = "Full Name";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(176, 127);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(64, 28);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUser.Location = new Point(176, 180);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(54, 28);
            lblUser.TabIndex = 3;
            lblUser.Text = "User";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPass.Location = new Point(162, 228);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(101, 28);
            lblPass.TabIndex = 4;
            lblPass.Text = "Password";
            lblPass.Click += label5_Click;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirm.Location = new Point(87, 277);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(183, 28);
            lblConfirm.TabIndex = 5;
            lblConfirm.Text = "Confirm Password";
            // 
            // txtName
            // 
            txtName.Location = new Point(276, 79);
            txtName.Name = "txtName";
            txtName.Size = new Size(248, 27);
            txtName.TabIndex = 6;
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(276, 127);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(248, 27);
            txtEmail.TabIndex = 7;
            // 
            // txtUser
            // 
            txtUser.Location = new Point(276, 180);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(248, 27);
            txtUser.TabIndex = 8;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(276, 228);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(248, 27);
            txtPass.TabIndex = 9;
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(276, 281);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(248, 27);
            txtConfirm.TabIndex = 10;
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.Location = new Point(276, 314);
            chkShow.Name = "chkShow";
            chkShow.Size = new Size(132, 24);
            chkShow.TabIndex = 11;
            chkShow.Text = "Show Password";
            chkShow.UseVisualStyleBackColor = true;
            chkShow.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(314, 378);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(94, 29);
            btnRegister.TabIndex = 12;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(498, 378);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(110, 378);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(130, 29);
            btnBack.TabIndex = 14;
            btnBack.Text = "Back to Login";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click_1;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Red;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnRegister);
            Controls.Add(chkShow);
            Controls.Add(txtConfirm);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(txtEmail);
            Controls.Add(txtName);
            Controls.Add(lblConfirm);
            Controls.Add(lblPass);
            Controls.Add(lblUser);
            Controls.Add(lblEmail);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            ForeColor = SystemColors.InactiveCaptionText;
            Name = "RegisterForm";
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblName;
        private Label lblEmail;
        private Label lblUser;
        private Label lblPass;
        private Label lblConfirm;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtUser;
        private TextBox txtPass;
        private TextBox txtConfirm;
        private CheckBox chkShow;
        private Button btnRegister;
        private Button btnClear;
        private Button btnBack;
    }
}