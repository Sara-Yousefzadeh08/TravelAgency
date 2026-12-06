using TravelAgency.Data;

namespace TravelAgency.Forms
{
    public partial class LoginForm : Form
    {
        private readonly TravelContext _Context;
        public LoginForm()
        {
            InitializeComponent();
            _Context = new TravelContext();
            txtPassword.UseSystemPasswordChar = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void chkPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(@"نام کاربری و کلمه عبور را وارد کنید.");
                return;
            }

            var user = _Context.Users.FirstOrDefault(u => u.UserName == txtName.Text.Trim()
                                                          && u.Password == txtPassword.Text.Trim());
            if (user == null)
            {
                MessageBox.Show(@"نام کاربری یا کلمه عبور اشتباه است.");
                return;
            }
            MessageBox.Show(@"ورود موفق بود.");

            var mainForm = new FormMain();
            mainForm.ShowDialog();
            this.Close();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
