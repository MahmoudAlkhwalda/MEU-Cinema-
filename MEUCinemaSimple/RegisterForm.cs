using Microsoft.Data.SqlClient;

namespace MEUCinemaSimple
{
    public partial class RegisterForm : Form
    {
        // The login form reads this after a successful registration.
        public string RegisteredEmail = "";

        public RegisterForm()
        {
            InitializeComponent();
            Theme.Apply(this);   // UI style only (see Theme.cs)
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim().ToLower();
            string password = txtPassword.Text;

            if (fullName == "" || email == "" || password == "" || txtConfirm.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Please enter a valid email!");
                return;
            }
            if (password.Length < 8 || !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            {
                MessageBox.Show("Password must be at least 8 characters and contain letters and numbers!");
                return;
            }
            if (password != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            try
            {
                int count = Convert.ToInt32(Db.GetValue(
                    "SELECT COUNT(*) FROM Users WHERE Email = @Email",
                    new SqlParameter("@Email", email)));
                if (count > 0)
                {
                    MessageBox.Show("This email is already registered!");
                    return;
                }

                // New accounts are always customers. Admin/Staff accounts are created by the admin in the database.
                Db.Execute(
                    "INSERT INTO Users (FullName, Email, PasswordHash, Role) VALUES (@FullName, @Email, @Hash, 'Customer')",
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Hash", PasswordHelper.Hash(password)));

                MessageBox.Show("Account created! You can log in now.");
                RegisteredEmail = email;
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
