using System.Drawing;
using System.Windows.Forms;

namespace NusaMartBackOfice.Views
{
    partial class GoodsReceivingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSupplier;
        private ComboBox cmbSupplier;
        private Label lblDate;
        private DateTimePicker dtpPurchaseDate;
        private Label lblPoInfo;
        private GroupBox grpAddItem;
        private Label lblProduct;
        private ComboBox cmbProduct;
        private Label lblQty;
        private TextBox txtQty;
        private Label lblUnitCost;
        private TextBox txtUnitCost;
        private Button btnAddItem;
        private DataGridView dgvItems;
        private DataGridViewTextBoxColumn colSku;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colUnitCost;
        private DataGridViewTextBoxColumn colSubtotal;
        private Panel pnlFooter;
        private Button btnRemoveRow;
        private Button btnClearAll;
        private Label lblGrandTotalTitle;
        private Label lblGrandTotalValue;
        private Button btnSave;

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
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.lblSupplier = new Label();
            this.cmbSupplier = new ComboBox();
            this.lblDate = new Label();
            this.dtpPurchaseDate = new DateTimePicker();
            this.lblPoInfo = new Label();
            this.grpAddItem = new GroupBox();
            this.lblProduct = new Label();
            this.cmbProduct = new ComboBox();
            this.lblQty = new Label();
            this.txtQty = new TextBox();
            this.lblUnitCost = new Label();
            this.txtUnitCost = new TextBox();
            this.btnAddItem = new Button();
            this.dgvItems = new DataGridView();
            this.colSku = new DataGridViewTextBoxColumn();
            this.colProductName = new DataGridViewTextBoxColumn();
            this.colQty = new DataGridViewTextBoxColumn();
            this.colUnitCost = new DataGridViewTextBoxColumn();
            this.colSubtotal = new DataGridViewTextBoxColumn();
            this.pnlFooter = new Panel();
            this.btnRemoveRow = new Button();
            this.btnClearAll = new Button();
            this.lblGrandTotalTitle = new Label();
            this.lblGrandTotalValue = new Label();
            this.btnSave = new Button();
            this.pnlHeader.SuspendLayout();
            this.grpAddItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSupplier);
            this.pnlHeader.Controls.Add(this.cmbSupplier);
            this.pnlHeader.Controls.Add(this.lblDate);
            this.pnlHeader.Controls.Add(this.dtpPurchaseDate);
            this.pnlHeader.Controls.Add(this.lblPoInfo);
            this.pnlHeader.Controls.Add(this.grpAddItem);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 185;
            this.pnlHeader.Padding = new Padding(16, 12, 16, 8);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(16, 10);
            this.lblTitle.Text = "Goods Receiving";
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new Point(16, 48);
            this.lblSupplier.Text = "Supplier";
            this.cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSupplier.Location = new Point(16, 68);
            this.cmbSupplier.Size = new Size(300, 25);
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new Point(338, 48);
            this.lblDate.Text = "Receiving Date";
            this.dtpPurchaseDate.Format = DateTimePickerFormat.Short;
            this.dtpPurchaseDate.Location = new Point(338, 68);
            this.dtpPurchaseDate.Size = new Size(160, 25);
            this.lblPoInfo.AutoSize = true;
            this.lblPoInfo.ForeColor = Color.DimGray;
            this.lblPoInfo.Location = new Point(520, 72);
            this.lblPoInfo.Text = "PO Number: Auto-generated on save (PO-YYYYMMDD-XXXX)";
            this.grpAddItem.Controls.Add(this.lblProduct);
            this.grpAddItem.Controls.Add(this.cmbProduct);
            this.grpAddItem.Controls.Add(this.lblQty);
            this.grpAddItem.Controls.Add(this.txtQty);
            this.grpAddItem.Controls.Add(this.lblUnitCost);
            this.grpAddItem.Controls.Add(this.txtUnitCost);
            this.grpAddItem.Controls.Add(this.btnAddItem);
            this.grpAddItem.Location = new Point(16, 104);
            this.grpAddItem.Size = new Size(948, 72);
            this.grpAddItem.Text = "Add Product Line";
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new Point(14, 20);
            this.lblProduct.Text = "Product";
            this.cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbProduct.Location = new Point(14, 38);
            this.cmbProduct.Size = new Size(410, 25);
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new Point(442, 20);
            this.lblQty.Text = "Quantity";
            this.txtQty.Location = new Point(442, 38);
            this.txtQty.Size = new Size(110, 25);
            this.txtQty.KeyPress += new KeyPressEventHandler(this.NumericTextBox_KeyPress);
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Location = new Point(570, 20);
            this.lblUnitCost.Text = "Unit Cost (Rp)";
            this.txtUnitCost.Location = new Point(570, 38);
            this.txtUnitCost.Size = new Size(160, 25);
            this.txtUnitCost.KeyPress += new KeyPressEventHandler(this.NumericTextBox_KeyPress);
            this.btnAddItem.BackColor = Color.FromArgb(0, 120, 215);
            this.btnAddItem.FlatStyle = FlatStyle.Flat;
            this.btnAddItem.ForeColor = Color.White;
            this.btnAddItem.Location = new Point(750, 35);
            this.btnAddItem.Size = new Size(180, 30);
            this.btnAddItem.Text = "+ Add Item";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            this.pnlFooter.BackColor = Color.WhiteSmoke;
            this.pnlFooter.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFooter.Controls.Add(this.btnRemoveRow);
            this.pnlFooter.Controls.Add(this.btnClearAll);
            this.pnlFooter.Controls.Add(this.lblGrandTotalTitle);
            this.pnlFooter.Controls.Add(this.lblGrandTotalValue);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Dock = DockStyle.Bottom;
            this.pnlFooter.Height = 72;
            this.btnRemoveRow.BackColor = Color.Firebrick;
            this.btnRemoveRow.Enabled = false;
            this.btnRemoveRow.FlatStyle = FlatStyle.Flat;
            this.btnRemoveRow.ForeColor = Color.White;
            this.btnRemoveRow.Location = new Point(16, 18);
            this.btnRemoveRow.Size = new Size(140, 34);
            this.btnRemoveRow.Text = "Remove Row";
            this.btnRemoveRow.UseVisualStyleBackColor = false;
            this.btnRemoveRow.Click += new System.EventHandler(this.btnRemoveRow_Click);
            this.btnClearAll.Location = new Point(168, 18);
            this.btnClearAll.Size = new Size(110, 34);
            this.btnClearAll.Text = "Reset Form";
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            this.lblGrandTotalTitle.AutoSize = true;
            this.lblGrandTotalTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblGrandTotalTitle.Location = new Point(490, 24);
            this.lblGrandTotalTitle.Text = "Grand Total:";
            this.lblGrandTotalValue.AutoSize = true;
            this.lblGrandTotalValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblGrandTotalValue.ForeColor = Color.FromArgb(0, 102, 204);
            this.lblGrandTotalValue.Location = new Point(600, 21);
            this.lblGrandTotalValue.Text = "Rp 0";
            this.btnSave.BackColor = Color.SeaGreen;
            this.btnSave.Enabled = false;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(804, 16);
            this.btnSave.Size = new Size(160, 38);
            this.btnSave.Text = "Save Receiving";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AutoGenerateColumns = false;
            this.dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = Color.White;
            this.dgvItems.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colSku,
                this.colProductName,
                this.colQty,
                this.colUnitCost,
                this.colSubtotal
            });
            this.dgvItems.Dock = DockStyle.Fill;
            this.dgvItems.MultiSelect = false;
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.SelectionChanged += new System.EventHandler(this.dgvItems_SelectionChanged);
            this.dgvItems.KeyDown += new KeyEventHandler(this.dgvItems_KeyDown);
            this.colSku.DataPropertyName = "Sku";
            this.colSku.FillWeight = 14F;
            this.colSku.HeaderText = "SKU";
            this.colProductName.DataPropertyName = "ProductName";
            this.colProductName.FillWeight = 36F;
            this.colProductName.HeaderText = "Product";
            this.colQty.DataPropertyName = "Qty";
            this.colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colQty.FillWeight = 12F;
            this.colQty.HeaderText = "Qty";
            this.colUnitCost.DataPropertyName = "FormattedUnitCost";
            this.colUnitCost.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colUnitCost.FillWeight = 18F;
            this.colUnitCost.HeaderText = "Unit Cost";
            this.colSubtotal.DataPropertyName = "FormattedSubtotal";
            this.colSubtotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colSubtotal.FillWeight = 20F;
            this.colSubtotal.HeaderText = "Subtotal";
            this.ClientSize = new Size(980, 560);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Text = "Goods Receiving";
            this.Load += new System.EventHandler(this.GoodsReceivingForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpAddItem.ResumeLayout(false);
            this.grpAddItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}