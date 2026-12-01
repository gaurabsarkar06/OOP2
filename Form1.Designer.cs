namespace DetailsForm
{
    partial class Form1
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblID = new Label();
            lblEmail = new Label();
            lblAge = new Label();
            lblAddress = new Label();
            lblGrid = new Label();
            txtID = new TextBox();
            txtEmail = new TextBox();
            txtAge = new TextBox();
            txtAddress = new TextBox();
            dgvData = new DataGridView();
            btnDetails = new Button();
            btnData = new Button();
            btnSave = new Button();
            btnUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblID.Location = new Point(35, 66);
            lblID.Name = "lblID";
            lblID.Size = new Size(33, 28);
            lblID.TabIndex = 0;
            lblID.Text = "ID";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(35, 123);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(64, 28);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(35, 177);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(49, 28);
            lblAge.TabIndex = 2;
            lblAge.Text = "Age\r\n";
            lblAge.Click += label3_Click;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(35, 237);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(87, 28);
            lblAddress.TabIndex = 3;
            lblAddress.Text = "Address";
            // 
            // lblGrid
            // 
            lblGrid.AutoSize = true;
            lblGrid.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrid.Location = new Point(336, 58);
            lblGrid.Name = "lblGrid";
            lblGrid.Size = new Size(143, 28);
            lblGrid.TabIndex = 4;
            lblGrid.Text = "DataGridView";
            lblGrid.Click += label5_Click;
            // 
            // txtID
            // 
            txtID.BackColor = SystemColors.MenuBar;
            txtID.Location = new Point(136, 66);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = SystemColors.MenuBar;
            txtEmail.Location = new Point(136, 120);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 6;
            // 
            // txtAge
            // 
            txtAge.BackColor = SystemColors.MenuBar;
            txtAge.Location = new Point(136, 174);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(125, 27);
            txtAge.TabIndex = 7;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = SystemColors.MenuBar;
            txtAddress.Location = new Point(136, 234);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(125, 27);
            txtAddress.TabIndex = 8;
            txtAddress.TextChanged += textBox4_TextChanged;
            // 
            // dgvData
            // 
            dgvData.BackgroundColor = Color.Yellow;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.GridColor = SystemColors.InfoText;
            dgvData.Location = new Point(336, 89);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(427, 172);
            dgvData.TabIndex = 9;
            // 
            // btnDetails
            // 
            btnDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDetails.Location = new Point(35, 315);
            btnDetails.Name = "btnDetails";
            btnDetails.Size = new Size(94, 29);
            btnDetails.TabIndex = 10;
            btnDetails.Text = "Details";
            btnDetails.UseVisualStyleBackColor = true;
            // 
            // btnData
            // 
            btnData.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnData.Location = new Point(136, 315);
            btnData.Name = "btnData";
            btnData.Size = new Size(94, 29);
            btnData.TabIndex = 11;
            btnData.Text = "Data";
            btnData.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(36, 378);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(136, 378);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Red;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUpdate);
            Controls.Add(btnSave);
            Controls.Add(btnData);
            Controls.Add(btnDetails);
            Controls.Add(dgvData);
            Controls.Add(txtAddress);
            Controls.Add(txtAge);
            Controls.Add(txtEmail);
            Controls.Add(txtID);
            Controls.Add(lblGrid);
            Controls.Add(lblAddress);
            Controls.Add(lblAge);
            Controls.Add(lblEmail);
            Controls.Add(lblID);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblID;
        private Label lblEmail;
        private Label lblAge;
        private Label lblAddress;
        private Label lblGrid;
        private TextBox txtID;
        private TextBox txtEmail;
        private TextBox txtAge;
        private TextBox txtAddress;
        private DataGridView dgvData;
        private Button btnDetails;
        private Button btnData;
        private Button btnSave;
        private Button btnUpdate;
    }
}
