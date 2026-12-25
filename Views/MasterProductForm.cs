using NusaMartBackOfice.Controllers;
using NusaMartBackOfice.Helpers;
using NusaMartBackOfice.Models;

namespace NusaMartBackOfice.Views
{
    public partial class MasterProductForm : Form
    {
        private readonly ProductController _productController;
        private readonly CategoryController _categoryController;
        private int? _selectedProductId = null;
        private bool _isInitializing = false;

        public MasterProductForm()
        {
            InitializeComponent();
            _productController = new ProductController();
            _categoryController = new CategoryController();
        }

        private void MasterProductForm_Load(object sender, EventArgs e)
        {
            _isInitializing = true;
            LoadCategories();
            _isInitializing = false;

            LoadProducts();
            ResetFormState();
        }

        private void LoadCategories()
        {
            var filterCategories = _categoryController.GetAllCategories(includeAllOption: true);
            cmbFilterCategory.DataSource = filterCategories;
            cmbFilterCategory.DisplayMember = "Name";
            cmbFilterCategory.ValueMember = "Id";
            cmbFilterCategory.SelectedIndex = 0;

            var inputCategories = _categoryController.GetAllCategories(includeAllOption: false);
            cmbCategory.DataSource = inputCategories;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
        }

        private void LoadProducts()
        {
            int? selectedCategoryId = null;
            if (cmbFilterCategory.SelectedValue is int catId && catId > 0)
            {
                selectedCategoryId = catId;
            }

            var products = _productController.GetProducts(txtSearch.Text, selectedCategoryId);
            dgvProducts.DataSource = products;
            dgvProducts.ClearSelection();
        }

        private void ResetFormState()
        {
            _selectedProductId = null;
            txtSku.Clear();
            txtName.Clear();
            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
            txtPrice.Clear();
            txtStock.Text = "0";
            txtMinStock.Clear();
            dgvProducts.ClearSelection();

            UpdateControlStates();
        }

        private void UpdateControlStates()
        {
            bool isReadOnlyRole = SessionManager.IsMasterProductReadOnly;

            if (isReadOnlyRole)
            {
                lblHeader.Text = "Master Product (View Only)";
                txtSku.ReadOnly = true;
                txtName.ReadOnly = true;
                cmbCategory.Enabled = false;
                txtPrice.ReadOnly = true;
                txtMinStock.ReadOnly = true;

                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnClear.Enabled = false;
                return;
            }

            bool hasSelection = _selectedProductId.HasValue;

            txtSku.ReadOnly = false;
            txtName.ReadOnly = false;
            cmbCategory.Enabled = true;
            txtPrice.ReadOnly = false;
            txtMinStock.ReadOnly = false;

            txtStock.ReadOnly = true;

            btnAdd.Enabled = !hasSelection;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            btnClear.Enabled = true;
        }

        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvProducts.Columns[e.ColumnIndex].DataPropertyName == "Status")
            {
                string status = e.Value?.ToString();
                if (string.Equals(status, "LOW STOCK", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.SelectionForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dgvProducts.Font, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.SeaGreen;
                    e.CellStyle.SelectionForeColor = Color.White;
                }
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProducts.Rows.Count) return;

            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is Product product)
            {
                _selectedProductId = product.Id;
                txtSku.Text = product.Sku;
                txtName.Text = product.Name;
                cmbCategory.SelectedValue = product.CategoryId;
                txtPrice.Text = product.Price.ToString();
                txtStock.Text = product.Stock.ToString();
                txtMinStock.Text = product.MinStock.ToString();

                UpdateControlStates();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_isInitializing) return;
            LoadProducts();
            ResetFormState();
        }

        private void cmbFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing) return;
            LoadProducts();
            ResetFormState();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsMasterProductReadOnly) return;

            try
            {
                var result = _productController.InsertProduct(
                    txtSku.Text,
                    txtName.Text,
                    Convert.ToInt32(cmbCategory.SelectedValue ?? 0),
                    txtPrice.Text,
                    txtMinStock.Text);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
                ResetFormState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add product:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsMasterProductReadOnly || !_selectedProductId.HasValue) return;

            try
            {
                var result = _productController.UpdateProduct(
                    _selectedProductId.Value,
                    txtSku.Text,
                    txtName.Text,
                    Convert.ToInt32(cmbCategory.SelectedValue ?? 0),
                    txtPrice.Text,
                    txtMinStock.Text);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
                ResetFormState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update product:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsMasterProductReadOnly || !_selectedProductId.HasValue) return;

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete product '{txtName.Text}' ({txtSku.Text})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var result = _productController.SoftDeleteProduct(_selectedProductId.Value);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(result.Message, "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
                ResetFormState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete product:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetFormState();
            txtSku.Focus();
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