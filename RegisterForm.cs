#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DetailsForm
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            this.Load -= RegisterForm_Load;
            this.Load += RegisterForm_Load;

            chkShow.CheckedChanged -= chkShow_CheckedChanged;
            chkShow.CheckedChanged += chkShow_CheckedChanged;

            btnRegister.Click -= btnRegister_Click;
            btnRegister.Click += btnRegister_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            LabelSetup();
            TextBoxSetup();
            ButtonSetup();
        }

        private void LabelSetup()
        {
            lblTitle.Text = "REGISTER";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;

            lblName.Text = "Full Name";
            lblEmail.Text = "Email";
            lblUser.Text = "Username";
            lblPass.Text = "Password";
            lblConfirm.Text = "Confirm Password";

            Font boldFont = new Font("Segoe UI", 11, FontStyle.Bold);
            lblName.Font = boldFont;
            lblEmail.Font = boldFont;
            lblUser.Font = boldFont;
            lblPass.Font = boldFont;
            lblConfirm.Font = boldFont;

            lblName.ForeColor = Color.White;
            lblEmail.ForeColor = Color.White;
            lblUser.ForeColor = Color.White;
            lblPass.ForeColor = Color.White;
            lblConfirm.ForeColor = Color.White;
        }

        private void TextBoxSetup()
        {
            txtPass.UseSystemPasswordChar = true;     
            txtConfirm.UseSystemPasswordChar = true;

            chkShow.Text = "Show Password";
            chkShow.ForeColor = Color.White;

            this.ActiveControl = txtName;              
        }

      
        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShow.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void ButtonSetup()
        {
            Font boldFont = new Font("Segoe UI", 10, FontStyle.Bold);

            btnRegister.Text = "Register";
            btnRegister.Font = boldFont;
            btnRegister.BackColor = Color.White;

            btnClear.Text = "Clear";
            btnClear.Font = boldFont;
            btnClear.BackColor = Color.White;

            btnBack.Text = "Back to Login";
            btnBack.Font = boldFont;
            btnBack.BackColor = Color.White;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;
            string confirm = txtConfirm.Text;

            if (name == "" || email == "" || user == "" || pass == "" || confirm == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Please enter a valid email");
                txtEmail.Focus();
                return;
            }

            if (pass.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters");
                txtPass.Focus();
                return;
            }

            if (pass != confirm)
            {
                MessageBox.Show("Passwords do not match");
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }

            if (UserStore.UsernameExists(user))
            {
                MessageBox.Show("This username is already taken");
                txtUser.Focus();
                return;
            }

            UserStore.AddUser(name, email, user, pass);
            MessageBox.Show("Registration successful! Now you can login.");
            this.Close();      
        }
        
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtEmail.Clear();
            txtUser.Clear();
            txtPass.Clear();
            txtConfirm.Clear();
            chkShow.Checked = false;
            txtName.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {

        }
    }
}