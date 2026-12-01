#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DetailsForm
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            this.Load -= LoginForm_Load;
            this.Load += LoginForm_Load;

            chkShow.CheckedChanged -= chkShow_CheckedChanged;
            chkShow.CheckedChanged += chkShow_CheckedChanged;

            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            lnkRegister.LinkClicked -= lnkRegister_LinkClicked;
            lnkRegister.LinkClicked += lnkRegister_LinkClicked;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            LabelSetup();
            TextBoxSetup();
            ButtonSetup();
        }

        private void LabelSetup()
        {
            lblTitle.Text = "LOGIN";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;

            lblUser.Text = "Username";
            lblPass.Text = "Password";

            Font boldFont = new Font("Segoe UI", 12, FontStyle.Bold);
            lblUser.Font = boldFont;
            lblPass.Font = boldFont;
            lblUser.ForeColor = Color.White;
            lblPass.ForeColor = Color.White;

            lnkRegister.Text = "New user? Register here";
            lnkRegister.LinkColor = Color.White;
            lnkRegister.ActiveLinkColor = Color.Yellow;
        }

        private void TextBoxSetup()
        {
            txtPass.UseSystemPasswordChar = true;  
            chkShow.Text = "Show Password";
            chkShow.ForeColor = Color.White;
            this.ActiveControl = txtUser;           
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void ButtonSetup()
        {
            Font boldFont = new Font("Segoe UI", 10, FontStyle.Bold);

            btnLogin.Text = "Login";
            btnLogin.Font = boldFont;
            btnLogin.BackColor = Color.White;

            btnClear.Text = "Clear";
            btnClear.Font = boldFont;
            btnClear.BackColor = Color.White;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show("Please enter username and password");
                return;
            }

            if (UserStore.CheckLogin(user, pass))
            {
                MessageBox.Show("Login successful!");

                this.Hide();                 
                Form1 f = new Form1();
                f.ShowDialog();             
                this.Close();               
            }
            else
            {
                MessageBox.Show("Wrong username or password");
                txtPass.Clear();
                txtPass.Focus();
            }
        }

       
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUser.Clear();
            txtPass.Clear();
            chkShow.Checked = false;
            txtUser.Focus();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            RegisterForm r = new RegisterForm();
            r.ShowDialog();                 
            txtUser.Clear();
            txtPass.Clear();
            this.Show();                     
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }
    }
}