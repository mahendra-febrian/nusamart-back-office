using NusaMartBackOfice.Controllers;
using NusaMartBackOfice.Models;
using System.ComponentModel;
using System.Globalization;

namespace NusaMartBackOfice.Views
{
    public partial class GoodsReceivingForm : Form
    {
        private static readonly NumberFormatInfo RupiahNumberFormat = new NumberFormatInfo
        {
            NumberGroupSeparator = ".",
            NumberDecimalDigits = 0
        };

        private readonly SupplierController _supplierController;
        private readonly ProductController _productController;
        private readonly PurchaseController _purchaseController;
        private readonly BindingList<PurchaseDetail> _cartItems;

        public GoodsReceivingForm()
        {
            InitializeComponent();
            _supplierController = new SupplierController();
            _productController = new ProductController();
            _purchaseController = new PurchaseController();
            _cartItems = new BindingList<PurchaseDetail>();
        }

        private void GoodsReceivingForm_Load(object sender, EventArgs e)
        {
            dtpPurchaseDate.Value = DateTime.Today;
            dtpPurchaseDate.MaxDate = DateTime.Today;

            LoadSuppliers();
            LoadActiveProducts();

            dgvItems.DataSource = _cartItems;
            UpdateTotalsAndButtons();
        }

        private void LoadSuppliers()
        {
            var suppliers = _supplierController.GetAllSuppliers();
            cmbSupplier.DataSource = suppliers;
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember = "Id";
            if (cmbSupplier.Items.Count > 0)
            {
                cmbSupplier.SelectedIndex = 0;
            }
        }

        private void LoadActiveProducts()
        {
            var products = _productController.GetProducts();
            cmbProduct.DataSource = products;
            cmbProduct.DisplayMember = "SkuAndName";
            cmbProduct.ValueMember = "Id";
            if (cmbProduct.Items.Count > 0)
            {
                cmbProduct.SelectedIndex = 0;
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (!(cmbProduct.SelectedItem is Product selectedProduct))
            {
                MessageBox.Show("Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!long.TryParse(txtQty.Text.Trim(), out long qty) || qty <= 0)
            {
                MessageBox.Show("Quantity must be a number greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                return;
            }

            if (!long.TryParse(txtUnitCost.Text.Trim(), out long unitCost) || unitCost <= 0)
            {
                MessageBox.Show("Unit cost must be a number greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnitCost.Focus();
                return;
            }

            var existingItem = _cartItems.FirstOrDefault(i => i.ProductId == selectedProduct.Id);
            if (existingItem != null)
            {
                existingItem.Qty += qty;
                existingItem.UnitCost = unitCost;
                _cartItems.ResetBindings();
            }
            else
            {
                _cartItems.Add(new PurchaseDetail
                {
                    ProductId = selectedProduct.Id,
                    Sku = selectedProduct.Sku,
                    ProductName = selectedProduct.Name,
                    Qty = qty,
                    UnitCost = unitCost
                });
            }

            txtQty.Clear();
            txtUnitCost.Clear();
            cmbProduct.Focus();

            UpdateTotalsAndButtons();
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            RemoveSelectedRow();
        }

        private void dgvItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvItems.SelectedRows.Count > 0)
            {
                RemoveSelectedRow();
                e.Handled = true;
            }
        }

        private void RemoveSelectedRow()
        {
            if (dgvItems.SelectedRows.Count == 0) return;

            if (dgvItems.SelectedRows[0].DataBoundItem is PurchaseDetail item)
            {
                _cartItems.Remove(item);
                UpdateTotalsAndButtons();
            }
        }

        private void dgvItems_SelectionChanged(object sender, EventArgs e)
        {
            btnRemoveRow.Enabled = dgvItems.SelectedRows.Count > 0 && _cartItems.Count > 0;
        }

        private void UpdateTotalsAndButtons()
        {
            long grandTotal = _cartItems.Sum(i => i.Subtotal);
            lblGrandTotalValue.Text = $"Rp {grandTotal.ToString("N0", RupiahNumberFormat)}";

            btnSave.Enabled = _cartItems.Count > 0;
            btnRemoveRow.Enabled = dgvItems.SelectedRows.Count > 0 && _cartItems.Count > 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!(cmbSupplier.SelectedValue is int supplierId) || supplierId <= 0)
            {
                MessageBox.Show("Please select a supplier.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Please add at least one product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var result = _purchaseController.SaveGoodsReceiving(
                    supplierId,
                    dtpPurchaseDate.Value.Date,
                    _cartItems.ToList());

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                lblPoInfo.Text = $"Last Saved PO: {result.PurchaseNo}";
                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (_cartItems.Count > 0)
            {
                DialogResult confirm = MessageBox.Show(
                    "Clear all entered items?",
                    "Confirm Reset",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;
            }

            ResetForm();
        }

        private void ResetForm()
        {
            _cartItems.Clear();
            txtQty.Clear();
            txtUnitCost.Clear();
            dtpPurchaseDate.MaxDate = DateTime.Today;
            dtpPurchaseDate.Value = DateTime.Today;
            if (cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
            LoadActiveProducts();
            UpdateTotalsAndButtons();
        }

        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}