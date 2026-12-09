using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Model;
using System.Linq;


namespace TravelAgency.Forms
{
    public partial class LoginForm : BaseForm
    {
        private readonly TravelContext _Context;
        public LoginForm()
        {
            InitializeComponent();
            _Context = new TravelContext();

            txtPassword.UseSystemPasswordChar = true;
        }

        private void chkPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            //string newUsername = "نام‌کاربری‌جدید";
            //string newPassword = "رمز‌عبور‌جدید";

            //string usernameHash = SecurityHelper.HashUsername(newUsername);
            //string passwordHash = SecurityHelper.HashPassword(txtPassword.Text);

            //MessageBox.Show(
            //    $"Username Hash:\n{usernameHash}\n\nPassword Hash:\n{passwordHash}",
            //    "هش‌های کاربر برای ثبت در دیتابیس");
            string userName = txtName.Text.Trim();
            string password = txtPassword.Text;

            using var context = new TravelContext();

            string usernameHash = SecurityHelper.HashUsername(userName);

            var users = context.Users.ToList();
            var user = users
                .FirstOrDefault(u => u.UserName.Trim() == usernameHash);

            if (user == null)
            {
                MessageBox.Show("کاربر پیدا نشد؛ مشکل از نام کاربری، هش نام کاربری یا دیتابیس است.");
                return;
            }

            bool passwordIsValid =
                SecurityHelper.VerifyPassword(password, user.Password);

            MessageBox.Show(passwordIsValid
                ? "رمز درست است."
                : "کاربر پیدا شد.");

            FormMain form = new FormMain();
            form.ShowDialog();
            this.Hide();

        }


        private void LoginForm_Load(object sender, EventArgs e)
        {
          
            this.ActiveControl = txtName;

          
            string defaultUser = "admin";
            string defaultPass = "ChangeThisPassword123!";

            string hashedAdmin = SecurityHelper.HashUsername(defaultUser);
            bool exists = _Context.Users.Any(u => u.UserName == hashedAdmin);

            if (!exists)
            {
                var newUser = new User
                {
                    UserName = hashedAdmin,
                    Password = SecurityHelper.HashPassword(defaultPass)
                };
                _Context.Users.Add(newUser);
                _Context.SaveChanges();
            }

        }
    }
}
