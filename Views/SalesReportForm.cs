using NusaMartBackOfice.Controllers;
using NusaMartBackOfice.Models;

namespace NusaMartBackOfice.Views
{
    public partial class SalesReportForm : Form
    {
        private readonly BranchController _branchController;
        private readonly SalesReportController _reportController;

        public SalesReportForm()
        {
            InitializeComponent();
            _branchController = new BranchController();
            _reportController = new SalesReportController();
        }

        private void SalesReportForm_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpEndDate.Value = DateTime.Today;

            LoadBranches();
            LoadReportData();
        }

        private void LoadBranches()
        {
            var branches = _branchController.GetAllBranches(includeAllOption: true);
            cmbBranch.DataSource = branches;
            cmbBranch.DisplayMember = "DisplayName";
            cmbBranch.ValueMember = "Id";
            cmbBranch.SelectedIndex = 0;
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            if (dtpStartDate.Value.Date > dtpEndDate.Value.Date)
            {
                MessageBox.Show(
                    "Start date cannot be later than end date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            LoadReportData();
        }

        private void LoadReportData()
        {
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;
            int? branchId = (cmbBranch.SelectedValue is int id && id > 0) ? id : (int?)null;

            try
            {
                SalesSummary summary = _reportController.GetSalesSummary(startDate, endDate, branchId);
                lblCardRevenueValue.Text = summary.FormattedTotalRevenue;
                lblCardTransactionsValue.Text = summary.TransactionCount.ToString("N0");
                lblCardAverageValue.Text = summary.FormattedAverageValue;

                List<CategoryRevenueItem> categoryData = _reportController.GetRevenueByCategory(startDate, endDate, branchId);
                BindCategoryChart(categoryData);

                List<DailyRevenueItem> dailyData = _reportController.GetDailyRevenue(startDate, endDate, branchId);
                BindDailyChart(dailyData);

                List<TopProductItem> topProducts = _reportController.GetTop10Products(startDate, endDate, branchId);
                dgvTopProducts.DataSource = topProducts;
                dgvTopProducts.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load sales report:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindCategoryChart(List<CategoryRevenueItem> data)
        {
            var series = chartCategoryRevenue.Series["CategoryRevenue"];
            series.Points.Clear();

            foreach (var item in data)
            {
                series.Points.AddXY(item.CategoryName, item.Revenue);
            }

            chartCategoryRevenue.ChartAreas["CategoryArea"].RecalculateAxesScale();
        }

        private void BindDailyChart(List<DailyRevenueItem> data)
        {
            var series = chartDailyRevenue.Series["DailyRevenue"];
            series.Points.Clear();

            foreach (var item in data)
            {
                series.Points.AddXY(item.SaleDate, item.Revenue);
            }

            chartDailyRevenue.ChartAreas["DailyArea"].RecalculateAxesScale();
        }
    }
}