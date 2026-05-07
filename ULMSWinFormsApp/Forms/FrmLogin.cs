using ULMSWinFormsApp.Forms;

namespace ULMSWinFormsApp
{
    public partial class FrmLogin : Form
    {
        // Counts failed login attempts
        int loginAttempts = 0;

        // Stores cooldown time
        DateTime lockoutTime;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Checks if user is still in cooldown
            if (DateTime.Now < lockoutTime)
            {
                MessageBox.Show("Too many incorrect attempts. Please wait 30 secondes before trying again.");
                return;
            }

            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Login validation
            if (username == "admin" && password == "1234")
            {
                // Resets attempts after successful login
                loginAttempts = 0;

                MessageBox.Show("Login Successful!");

                FrmDashboard dashboard = new FrmDashboard();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                // Increases failed attempts
                loginAttempts++;

                MessageBox.Show("Incorrect username or password.");

                // Locks system after 3 failed attempts
                if (loginAttempts >= 3)
                {
                    lockoutTime = DateTime.Now.AddMinutes(0.5);

                    MessageBox.Show("You entered the wrong login details 3 times. Please wait 30 secondes before trying again.");

                    // Resets attempts counter
                    loginAttempts = 0;
                }
            }
        }

        //btnclear
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

    }
}
