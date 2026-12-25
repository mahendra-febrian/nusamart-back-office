using System.Drawing;
using System.Windows.Forms;

namespace NusaMartBackOfice.Views
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Label lblError;
        private Label lblCountdown;
        private Button btnLogin;
        private System.Windows.Forms.Timer lockoutTimer;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.chkShowPassword = new CheckBox();
            this.lblError = new Label();
            this.lblCountdown = new Label();
            this.btnLogin = new Button();
            this.lockoutTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(32, 24);
            this.lblTitle.Text = "NusaMart Back Office";
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = Color.DimGray;
            this.lblSubtitle.Location = new Point(34, 58);
            this.lblSubtitle.Text = "Sign in to your account";
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new Point(34, 95);
            this.lblEmail.Text = "Email";
            this.txtEmail.Location = new Point(36, 116);
            this.txtEmail.Size = new Size(320, 27);
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new Point(34, 155);
            this.lblPassword.Text = "Password";
            this.txtPassword.Location = new Point(36, 176);
            this.txtPassword.Size = new Size(320, 27);
            this.txtPassword.UseSystemPasswordChar = true;
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new Point(36, 210);
            this.chkShowPassword.Text = "Show password";
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            this.lblError.AutoSize = false;
            this.lblError.ForeColor = Color.Firebrick;
            this.lblError.Location = new Point(34, 240);
            this.lblError.Size = new Size(322, 22);
            this.lblError.Text = string.Empty;
            this.lblCountdown.AutoSize = false;
            this.lblCountdown.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCountdown.ForeColor = Color.DarkOrange;
            this.lblCountdown.Location = new Point(34, 264);
            this.lblCountdown.Size = new Size(322, 22);
            this.lblCountdown.Text = string.Empty;
            this.btnLogin.BackColor = Color.FromArgb(0, 120, 215);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(36, 294);
            this.btnLogin.Size = new Size(320, 36);
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.lockoutTimer.Interval = 1000;
            this.lockoutTimer.Tick += new System.EventHandler(this.lockoutTimer_Tick);
            this.AcceptButton = this.btnLogin;
            this.ClientSize = new Size(392, 360);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblCountdown);
            this.Controls.Add(this.btnLogin);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "NusaMart Back Office - Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        #endregion
        }
    }
}