using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class LoginForm : Form
    {
        private readonly TravelContext _Context;
        public LoginForm()
        {
            InitializeComponent();
            _Context= new TravelContext();

            txtPassword.UseSystemPasswordChar = true;
        }

        private void chkPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("لطفاً نام کاربری و کلمه عبور را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtName.Text.Trim();
            string enteredPassword = txtPassword.Text.Trim();

            var user = _Context.Users
                .FirstOrDefault(u => u.UserName == username && u.Password == enteredPassword);

            if (user != null)
            {
                MessageBox.Show("خوش آمدید!", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var mainForm = new FormMain();
                mainForm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("نام کاربری یا کلمه عبور اشتباه است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
