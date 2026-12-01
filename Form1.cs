#nullable disable
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DetailsForm
{
    public partial class Form1 : Form
    {
        DataTable dt = new DataTable();

        public Form1()
        {
            InitializeComponent();

            this.Load -= Form1_Load;
            this.Load += Form1_Load;

            dgvData.CellClick -= dgvData_CellClick;
            dgvData.CellClick += dgvData_CellClick;

            btnSave.Click -= btnSave_Click;
            btnSave.Click += btnSave_Click;

            btnData.Click -= btnData_Click;
            btnData.Click += btnData_Click;

            btnDetails.Click -= btnDetails_Click;
            btnDetails.Click += btnDetails_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LabelSetup();
            GridSetup();
        }

        private void LabelSetup()
        {
            lblID.Text = "ID";
            lblEmail.Text = "Email";
            lblAge.Text = "Age";
            lblAddress.Text = "Address";
            lblGrid.Text = "DataGridView";

            Font boldFont = new Font("Segoe UI", 12, FontStyle.Bold);
            lblID.Font = boldFont;
            lblEmail.Font = boldFont;
            lblAge.Font = boldFont;
            lblAddress.Font = boldFont;
            lblGrid.Font = boldFont;
        }

        private void GridSetup()
        {
            dt.Columns.Add("ID");
            dt.Columns.Add("Email");
            dt.Columns.Add("Age");
            dt.Columns.Add("Address");

            dgvData.BackgroundColor = Color.LightYellow;
            dgvData.AllowUserToAddRows = false;
            dgvData.ReadOnly = true;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void ShowData()
        {
            dgvData.DataSource = dt;
        }

        private void ClearBoxes()
        {
            txtID.Clear();
            txtEmail.Clear();
            txtAge.Clear();
            txtAddress.Clear();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtID.Text = dgvData.Rows[e.RowIndex].Cells["ID"].Value.ToString();
            txtEmail.Text = dgvData.Rows[e.RowIndex].Cells["Email"].Value.ToString();
            txtAge.Text = dgvData.Rows[e.RowIndex].Cells["Age"].Value.ToString();
            txtAddress.Text = dgvData.Rows[e.RowIndex].Cells["Address"].Value.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "" || txtEmail.Text == "" || txtAge.Text == "" || txtAddress.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            dt.Rows.Add(txtID.Text, txtEmail.Text, txtAge.Text, txtAddress.Text);
            ShowData();
            ClearBoxes();
        }

        private void btnData_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Select a row first");
                return;
            }

            int i = dgvData.CurrentRow.Index;

            string msg = "ID: " + dt.Rows[i]["ID"] + "\n" +
                         "Email: " + dt.Rows[i]["Email"] + "\n" +
                         "Age: " + dt.Rows[i]["Age"] + "\n" +
                         "Address: " + dt.Rows[i]["Address"];

            MessageBox.Show(msg, "Details");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Select a row first");
                return;
            }

            int i = dgvData.CurrentRow.Index;

            dt.Rows[i]["ID"] = txtID.Text;
            dt.Rows[i]["Email"] = txtEmail.Text;
            dt.Rows[i]["Age"] = txtAge.Text;
            dt.Rows[i]["Address"] = txtAddress.Text;

            ClearBoxes();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }
    }
}