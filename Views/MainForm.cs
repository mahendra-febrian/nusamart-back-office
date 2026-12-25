using NusaMartBackOfice.Helpers;

namespace NusaMartBackOfice.Views
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (!SessionManager.IsLoggedIn)
            {
                this.Close();
                return;
            }

            var user = SessionManager.CurrentUser;

            lblUserStatus.Text = $"Logged in as: {user.FullName}  |  Role: {user.RoleName}";
            lblWelcome.Text = $"Welcome, {user.FullName} ({user.RoleName})";

            ApplyRoleAccess();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            if (SessionManager.IsCashier)
            {
                MessageBox.Show(
                    this,
                    "Please use the mobile application",
                    "Access Restricted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LogoutUser();
            }
        }

        private void ApplyRoleAccess()
        {
            menuMasterProduct.Visible = SessionManager.CanAccessMasterProduct;
            menuMasterMember.Visible = SessionManager.CanAccessMasterMember;
            menuGoodsReceiving.Visible = SessionManager.CanAccessGoodsReceiving;
            menuSalesReport.Visible = SessionManager.CanAccessSalesReport;
            menuLogout.Visible = true;

            if (SessionManager.IsWarehouse)
            {
                menuMasterProduct.Text = "Master Product (View Only)";
                lblRoleNote.Text = "Warehouse Access: You can manage Goods Receiving and view Master Product.";
            }
            else if (SessionManager.IsAdmin)
            {
                menuMasterProduct.Text = "Master Product";
                lblRoleNote.Text = "Administrator Access: Full access to Master Product, Master Member, and Sales Report.";
            }
            else
            {
                lblRoleNote.Text = string.Empty;
            }
        }

        private void OpenChildForm(Form childForm)
        {
            pnlContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void menuMasterProduct_Click(object sender, EventArgs e)
        {
            if (!SessionManager.CanAccessMasterProduct) return;
            OpenChildForm(new MasterProductForm());
        }

        private void menuMasterMember_Click(object sender, EventArgs e)
        {
            if (!SessionManager.CanAccessMasterMember) return;

            MessageBox.Show("Opening Master Member.", "Master Member");
        }

        private void menuGoodsReceiving_Click(object sender, EventArgs e)
        {
            if (!SessionManager.CanAccessGoodsReceiving) return;
            OpenChildForm(new GoodsReceivingForm());
        }

        private void menuSalesReport_Click(object sender, EventArgs e)
        {
            if (!SessionManager.CanAccessSalesReport) return;
            OpenChildForm(new SalesReportForm());
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            LogoutUser();
        }

        private void LogoutUser()
        {
            SessionManager.Clear();
            this.Close();
        }
    }
}