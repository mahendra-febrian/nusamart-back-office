using System.Drawing;
using System.Windows.Forms;

namespace NusaMartBackOfice.Views
{
    partial class MasterProductForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private Label lblHeader;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblFilterCategory;
        private ComboBox cmbFilterCategory;
        private DataGridView dgvProducts;
        private DataGridViewTextBoxColumn colSku;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colStatus;
        private Panel pnlForm;
        private Label lblSku;
        private TextBox txtSku;
        private Label lblName;
        private TextBox txtName;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblStock;
        private TextBox txtStock;
        private Label lblMinStock;
        private TextBox txtMinStock;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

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
            this.pnlTop = new Panel();
            this.lblHeader = new Label();
            this.lblSearch = new Label();
            this.txtSearch = new TextBox();
            this.lblFilterCategory = new Label();
            this.cmbFilterCategory = new ComboBox();
            this.dgvProducts = new DataGridView();
            this.colSku = new DataGridViewTextBoxColumn();
            this.colName = new DataGridViewTextBoxColumn();
            this.colCategory = new DataGridViewTextBoxColumn();
            this.colPrice = new DataGridViewTextBoxColumn();
            this.colStock = new DataGridViewTextBoxColumn();
            this.colStatus = new DataGridViewTextBoxColumn();
            this.pnlForm = new Panel();
            this.lblSku = new Label();
            this.txtSku = new TextBox();
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblCategory = new Label();
            this.cmbCategory = new ComboBox();
            this.lblPrice = new Label();
            this.txtPrice = new TextBox();
            this.lblStock = new Label();
            this.txtStock = new TextBox();
            this.lblMinStock = new Label();
            this.txtMinStock = new TextBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.SuspendLayout();
            this.pnlTop.Controls.Add(this.lblHeader);
            this.pnlTop.Controls.Add(this.lblSearch);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.lblFilterCategory);
            this.pnlTop.Controls.Add(this.cmbFilterCategory);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 84;
            this.pnlTop.Padding = new Padding(16, 12, 16, 8);
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblHeader.Location = new Point(16, 10);
            this.lblHeader.Text = "Master Product";
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new Point(16, 50);
            this.lblSearch.Text = "Search (SKU / Name):";
            this.txtSearch.Location = new Point(150, 47);
            this.txtSearch.Size = new Size(250, 25);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.lblFilterCategory.AutoSize = true;
            this.lblFilterCategory.Location = new Point(424, 50);
            this.lblFilterCategory.Text = "Category:";
            this.cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.Location = new Point(490, 47);
            this.cmbFilterCategory.Size = new Size(210, 25);
            this.cmbFilterCategory.SelectedIndexChanged += new System.EventHandler(this.cmbFilterCategory_SelectedIndexChanged);
            this.pnlForm.BackColor = Color.WhiteSmoke;
            this.pnlForm.BorderStyle = BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.lblSku);
            this.pnlForm.Controls.Add(this.txtSku);
            this.pnlForm.Controls.Add(this.lblName);
            this.pnlForm.Controls.Add(this.txtName);
            this.pnlForm.Controls.Add(this.lblCategory);
            this.pnlForm.Controls.Add(this.cmbCategory);
            this.pnlForm.Controls.Add(this.lblPrice);
            this.pnlForm.Controls.Add(this.txtPrice);
            this.pnlForm.Controls.Add(this.lblStock);
            this.pnlForm.Controls.Add(this.txtStock);
            this.pnlForm.Controls.Add(this.lblMinStock);
            this.pnlForm.Controls.Add(this.txtMinStock);
            this.pnlForm.Controls.Add(this.btnAdd);
            this.pnlForm.Controls.Add(this.btnUpdate);
            this.pnlForm.Controls.Add(this.btnDelete);
            this.pnlForm.Controls.Add(this.btnClear);
            this.pnlForm.Dock = DockStyle.Bottom;
            this.pnlForm.Height = 165;
            this.lblSku.AutoSize = true;
            this.lblSku.Location = new Point(18, 16);
            this.lblSku.Text = "SKU (NSM-XXXXX)";
            this.txtSku.Location = new Point(18, 36);
            this.txtSku.MaxLength = 9;
            this.txtSku.Size = new Size(160, 25);
            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(198, 16);
            this.lblName.Text = "Product Name (3-100 chars)";
            this.txtName.Location = new Point(198, 36);
            this.txtName.MaxLength = 100;
            this.txtName.Size = new Size(340, 25);
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new Point(558, 16);
            this.lblCategory.Text = "Category";
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new Point(558, 36);
            this.cmbCategory.Size = new Size(220, 25);
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new Point(18, 76);
            this.lblPrice.Text = "Price (Rp)";
            this.txtPrice.Location = new Point(18, 96);
            this.txtPrice.Size = new Size(160, 25);
            this.txtPrice.KeyPress += new KeyPressEventHandler(this.NumericTextBox_KeyPress);
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new Point(198, 76);
            this.lblStock.Text = "Stock (Read-Only)";
            this.txtStock.BackColor = SystemColors.Control;
            this.txtStock.Location = new Point(198, 96);
            this.txtStock.ReadOnly = true;
            this.txtStock.Size = new Size(120, 25);
            this.txtStock.TabStop = false;
            this.txtStock.Text = "0";
            this.lblMinStock.AutoSize = true;
            this.lblMinStock.Location = new Point(338, 76);
            this.lblMinStock.Text = "Min Stock";
            this.txtMinStock.Location = new Point(338, 96);
            this.txtMinStock.Size = new Size(120, 25);
            this.txtMinStock.KeyPress += new KeyPressEventHandler(this.NumericTextBox_KeyPress);
            this.btnAdd.BackColor = Color.FromArgb(0, 120, 215);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.Location = new Point(490, 92);
            this.btnAdd.Size = new Size(92, 32);
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.BackColor = Color.SeaGreen;
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.ForeColor = Color.White;
            this.btnUpdate.Location = new Point(590, 92);
            this.btnUpdate.Size = new Size(92, 32);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.BackColor = Color.Firebrick;
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Location = new Point(690, 92);
            this.btnDelete.Size = new Size(92, 32);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnClear.Location = new Point(790, 92);
            this.btnClear.Size = new Size(92, 32);
            this.btnClear.Text = "Clear / New";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AutoGenerateColumns = false;
            this.dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = Color.White;
            this.dgvProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colSku,
                this.colName,
                this.colCategory,
                this.colPrice,
                this.colStock,
                this.colStatus
            });
            this.dgvProducts.Dock = DockStyle.Fill;
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.CellClick += new DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            this.dgvProducts.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgvProducts_CellFormatting);
            this.colSku.DataPropertyName = "Sku";
            this.colSku.FillWeight = 13F;
            this.colSku.HeaderText = "SKU";
            this.colName.DataPropertyName = "Name";
            this.colName.FillWeight = 33F;
            this.colName.HeaderText = "Name";
            this.colCategory.DataPropertyName = "CategoryName";
            this.colCategory.FillWeight = 20F;
            this.colCategory.HeaderText = "Category";
            this.colPrice.DataPropertyName = "FormattedPrice";
            this.colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colPrice.FillWeight = 14F;
            this.colPrice.HeaderText = "Price";
            this.colStock.DataPropertyName = "Stock";
            this.colStock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colStock.FillWeight = 8F;
            this.colStock.HeaderText = "Stock";
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.colStatus.FillWeight = 12F;
            this.colStatus.HeaderText = "Status";
            this.ClientSize = new Size(980, 560);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlForm);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Text = "Master Product";
            this.Load += new System.EventHandler(this.MasterProductForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.ResumeLayout(false);
            #endregion
        }
    }
}