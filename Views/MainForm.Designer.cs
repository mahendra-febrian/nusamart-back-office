using System.Drawing;
using System.Windows.Forms;

namespace NusaMartBackOfice.Views
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private ToolStripMenuItem menuMasterProduct;
        private ToolStripMenuItem menuMasterMember;
        private ToolStripMenuItem menuGoodsReceiving;
        private ToolStripMenuItem menuSalesReport;
        private ToolStripMenuItem menuLogout;
        private Panel pnlContent;
        private Label lblWelcome;
        private Label lblRoleNote;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblUserStatus;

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
            this.menuStrip = new MenuStrip();
            this.menuMasterProduct = new ToolStripMenuItem();
            this.menuMasterMember = new ToolStripMenuItem();
            this.menuGoodsReceiving = new ToolStripMenuItem();
            this.menuSalesReport = new ToolStripMenuItem();
            this.menuLogout = new ToolStripMenuItem();
            this.pnlContent = new Panel();
            this.lblWelcome = new Label();
            this.lblRoleNote = new Label();
            this.statusStrip = new StatusStrip();
            this.lblUserStatus = new ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            this.menuStrip.Items.AddRange(new ToolStripItem[]
            {
                this.menuMasterProduct,
                this.menuMasterMember,
                this.menuGoodsReceiving,
                this.menuSalesReport,
                this.menuLogout
            });
            this.menuStrip.Location = new Point(0, 0);
            this.menuStrip.Size = new Size(1024, 28);
            this.menuMasterProduct.Text = "Master Product";
            this.menuMasterProduct.Click += new System.EventHandler(this.menuMasterProduct_Click);
            this.menuMasterMember.Text = "Master Member";
            this.menuMasterMember.Click += new System.EventHandler(this.menuMasterMember_Click);
            this.menuGoodsReceiving.Text = "Goods Receiving";
            this.menuGoodsReceiving.Click += new System.EventHandler(this.menuGoodsReceiving_Click);
            this.menuSalesReport.Text = "Sales Report";
            this.menuSalesReport.Click += new System.EventHandler(this.menuSalesReport_Click);
            this.menuLogout.Alignment = ToolStripItemAlignment.Right;
            this.menuLogout.Text = "Logout";
            this.menuLogout.Click += new System.EventHandler(this.menuLogout_Click);
            this.pnlContent.Controls.Add(this.lblWelcome);
            this.pnlContent.Controls.Add(this.lblRoleNote);
            this.pnlContent.Dock = DockStyle.Fill;
            this.pnlContent.Padding = new Padding(24);
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblWelcome.Location = new Point(24, 24);
            this.lblWelcome.Text = "Welcome to NusaMart Back Office";
            this.lblRoleNote.AutoSize = true;
            this.lblRoleNote.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblRoleNote.ForeColor = Color.DimGray;
            this.lblRoleNote.Location = new Point(26, 60);
            this.lblRoleNote.Text = "Select a menu item above to begin.";
            this.statusStrip.Items.AddRange(new ToolStripItem[] { this.lblUserStatus });
            this.statusStrip.Location = new Point(0, 616);
            this.statusStrip.Size = new Size(1024, 25);
            this.lblUserStatus.Spring = true;
            this.lblUserStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.lblUserStatus.Text = "Logged in as: - | Role: -";
            this.ClientSize = new Size(1024, 641);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.statusStrip);
            this.MainMenuStrip = this.menuStrip;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "NusaMart Back Office";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
            #endregion
        }
    }
}