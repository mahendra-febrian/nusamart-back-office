using NusaMartBackOfice.Controllers;

namespace NusaMartBackOfice.Views
{
    public partial class LoginForm : Form
    {
        private readonly AuthController _authController;
        private int _failedAttempts = 0;
        private int _remainingLockoutSeconds = 0;

        public LoginForm()
        {
            InitializeComponent();
            _authController = new AuthController();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Email and password are required.";
                return;
            }

            try
            {
                AuthResult result = _authController.Login(txtEmail.Text, txtPassword.Text);

                if (result.IsSuccess)
                {
                    _failedAttempts = 0;
                    lblCountdown.Text = string.Empty;

                    MainForm mainForm = new MainForm();
                    mainForm.FormClosed += (s, args) =>
                    {
                        if (!Helpers.SessionManager.IsLoggedIn)
                        {
                            txtPassword.Clear();
                            this.Show();
                            txtEmail.Focus();
                        }
                        else
                        {
                            Application.Exit();
                        }
                    };

                    this.Hide();
                    mainForm.Show();
                    return;
                }

                lblError.Text = result.ErrorMessage;
                _failedAttempts++;

                if (_failedAttempts >= 3)
                {
                    StartLockout();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartLockout()
        {
            _remainingLockoutSeconds = 30;
            btnLogin.Enabled = false;
            lblCountdown.Text = $"Too many failed attempts. Try again in {_remainingLockoutSeconds}s";
            lockoutTimer.Start();
        }

        private void lockoutTimer_Tick(object sender, EventArgs e)
        {
            _remainingLockoutSeconds--;

            if (_remainingLockoutSeconds > 0)
            {
                lblCountdown.Text = $"Too many failed attempts. Try again in {_remainingLockoutSeconds}s";
            }
            else
            {
                lockoutTimer.Stop();
                _failedAttempts = 0;
                btnLogin.Enabled = true;
                lblCountdown.Text = string.Empty;
                lblError.Text = string.Empty;
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}