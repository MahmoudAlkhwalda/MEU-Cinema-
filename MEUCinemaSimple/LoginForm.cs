using System.Data;
using Microsoft.Data.SqlClient;

namespace MEUCinemaSimple
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Theme.Apply(this);   // UI style only (see Theme.cs)
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter your email and password!");
                return;
            }

            try
            {
                DataTable users = Db.GetTable(
                    "SELECT UserId, FullName, PasswordHash, Role FROM Users WHERE Email = @Email",
                    new SqlParameter("@Email", txtEmail.Text.Trim()));

                // Same message for "no such email" and "wrong password" (do not tell which one is wrong).
                if (users.Rows.Count == 0 ||
                    !PasswordHelper.Verify(txtPassword.Text, users.Rows[0]["PasswordHash"].ToString()))
                {
                    MessageBox.Show("Wrong email or password!");
                    return;
                }

                int userId = Convert.ToInt32(users.Rows[0]["UserId"]);
                string fullName = users.Rows[0]["FullName"].ToString();
                string role = users.Rows[0]["Role"].ToString();

                // Hide the login window, open the right form, and come back here after Logout.
                this.Hide();
                if (role == "Customer")
                {
                    CustomerForm customerForm = new CustomerForm(userId, fullName);
                    customerForm.ShowDialog();
                }
                else
                {
                    AdminForm adminForm = new AdminForm(fullName, role);
                    adminForm.ShowDialog();
                }
                txtPassword.Clear();
                this.Show();
            }
            catch (SqlException)
            {
                MessageBox.Show("Cannot connect to the database. Is SQL Server LocalDB running?");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                txtEmail.Text = registerForm.RegisteredEmail;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
