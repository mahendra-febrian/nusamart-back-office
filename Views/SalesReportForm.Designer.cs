using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace NusaMartBackOfice.Views
{
    partial class SalesReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Label lblBranch;
        private ComboBox cmbBranch;
        private Button btnApplyFilter;
        private TableLayoutPanel tlpCards;
        private Panel cardRevenue;
        private Label lblCardRevenueTitle;
        private Label lblCardRevenueValue;
        private Panel cardTransactions;
        private Label lblCardTransactionsTitle;
        private Label lblCardTransactionsValue;
        private Panel cardAverage;
        private Label lblCardAverageTitle;
        private Label lblCardAverageValue;
        private TableLayoutPanel tlpCharts;
        private Chart chartCategoryRevenue;
        private Chart chartDailyRevenue;
        private Panel pnlBottomGrid;
        private Label lblTopProductsTitle;
        private DataGridView dgvTopProducts;
        private DataGridViewTextBoxColumn colRank;
        private DataGridViewTextBoxColumn colSku;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colQtySold;
        private DataGridViewTextBoxColumn colRevenue;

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
            ChartArea catArea = new ChartArea("CategoryArea");
            Series catSeries = new Series("CategoryRevenue");
            Title catTitle = new Title("Revenue per Category");
            ChartArea dailyArea = new ChartArea("DailyArea");
            Series dailySeries = new Series("DailyRevenue");
            Title dailyTitle = new Title("Daily Revenue");
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.lblStartDate = new Label();
            this.dtpStartDate = new DateTimePicker();
            this.lblEndDate = new Label();
            this.dtpEndDate = new DateTimePicker();
            this.lblBranch = new Label();
            this.cmbBranch = new ComboBox();
            this.btnApplyFilter = new Button();
            this.tlpCards = new TableLayoutPanel();
            this.cardRevenue = new Panel();
            this.lblCardRevenueTitle = new Label();
            this.lblCardRevenueValue = new Label();
            this.cardTransactions = new Panel();
            this.lblCardTransactionsTitle = new Label();
            this.lblCardTransactionsValue = new Label();
            this.cardAverage = new Panel();
            this.lblCardAverageTitle = new Label();
            this.lblCardAverageValue = new Label();
            this.tlpCharts = new TableLayoutPanel();
            this.chartCategoryRevenue = new Chart();
            this.chartDailyRevenue = new Chart();
            this.pnlBottomGrid = new Panel();
            this.lblTopProductsTitle = new Label();
            this.dgvTopProducts = new DataGridView();
            this.colRank = new DataGridViewTextBoxColumn();
            this.colSku = new DataGridViewTextBoxColumn();
            this.colProductName = new DataGridViewTextBoxColumn();
            this.colCategory = new DataGridViewTextBoxColumn();
            this.colQtySold = new DataGridViewTextBoxColumn();
            this.colRevenue = new DataGridViewTextBoxColumn();
            this.pnlHeader.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardTransactions.SuspendLayout();
            this.cardAverage.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartCategoryRevenue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDailyRevenue)).BeginInit();
            this.pnlBottomGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopProducts)).BeginInit();
            this.SuspendLayout();
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblStartDate);
            this.pnlHeader.Controls.Add(this.dtpStartDate);
            this.pnlHeader.Controls.Add(this.lblEndDate);
            this.pnlHeader.Controls.Add(this.dtpEndDate);
            this.pnlHeader.Controls.Add(this.lblBranch);
            this.pnlHeader.Controls.Add(this.cmbBranch);
            this.pnlHeader.Controls.Add(this.btnApplyFilter);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 82;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(16, 10);
            this.lblTitle.Text = "Sales Report";
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new Point(16, 48);
            this.lblStartDate.Text = "From:";
            this.dtpStartDate.Format = DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new Point(62, 45);
            this.dtpStartDate.Size = new Size(135, 25);
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new Point(214, 48);
            this.lblEndDate.Text = "To:";
            this.dtpEndDate.Format = DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new Point(244, 45);
            this.dtpEndDate.Size = new Size(135, 25);
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new Point(398, 48);
            this.lblBranch.Text = "Branch:";
            this.cmbBranch.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBranch.Location = new Point(454, 45);
            this.cmbBranch.Size = new Size(250, 25);
            this.btnApplyFilter.BackColor = Color.FromArgb(0, 120, 215);
            this.btnApplyFilter.FlatStyle = FlatStyle.Flat;
            this.btnApplyFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnApplyFilter.ForeColor = Color.White;
            this.btnApplyFilter.Location = new Point(722, 43);
            this.btnApplyFilter.Size = new Size(125, 29);
            this.btnApplyFilter.Text = "Apply Filter";
            this.btnApplyFilter.UseVisualStyleBackColor = false;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);
            this.tlpCards.ColumnCount = 3;
            this.tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            this.tlpCards.Controls.Add(this.cardRevenue, 0, 0);
            this.tlpCards.Controls.Add(this.cardTransactions, 1, 0);
            this.tlpCards.Controls.Add(this.cardAverage, 2, 0);
            this.tlpCards.Dock = DockStyle.Top;
            this.tlpCards.Height = 88;
            this.tlpCards.Padding = new Padding(12, 4, 12, 4);
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.cardRevenue.BackColor = Color.FromArgb(240, 248, 255);
            this.cardRevenue.BorderStyle = BorderStyle.FixedSingle;
            this.cardRevenue.Controls.Add(this.lblCardRevenueTitle);
            this.cardRevenue.Controls.Add(this.lblCardRevenueValue);
            this.cardRevenue.Dock = DockStyle.Fill;
            this.cardRevenue.Margin = new Padding(4);
            this.lblCardRevenueTitle.AutoSize = true;
            this.lblCardRevenueTitle.ForeColor = Color.DimGray;
            this.lblCardRevenueTitle.Location = new Point(14, 12);
            this.lblCardRevenueTitle.Text = "TOTAL REVENUE";
            this.lblCardRevenueValue.AutoSize = true;
            this.lblCardRevenueValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblCardRevenueValue.ForeColor = Color.FromArgb(0, 102, 204);
            this.lblCardRevenueValue.Location = new Point(14, 36);
            this.lblCardRevenueValue.Text = "Rp 0";
            this.cardTransactions.BackColor = Color.FromArgb(240, 255, 244);
            this.cardTransactions.BorderStyle = BorderStyle.FixedSingle;
            this.cardTransactions.Controls.Add(this.lblCardTransactionsTitle);
            this.cardTransactions.Controls.Add(this.lblCardTransactionsValue);
            this.cardTransactions.Dock = DockStyle.Fill;
            this.cardTransactions.Margin = new Padding(4);
            this.lblCardTransactionsTitle.AutoSize = true;
            this.lblCardTransactionsTitle.ForeColor = Color.DimGray;
            this.lblCardTransactionsTitle.Location = new Point(14, 12);
            this.lblCardTransactionsTitle.Text = "NUMBER OF TRANSACTIONS";
            this.lblCardTransactionsValue.AutoSize = true;
            this.lblCardTransactionsValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblCardTransactionsValue.ForeColor = Color.SeaGreen;
            this.lblCardTransactionsValue.Location = new Point(14, 36);
            this.lblCardTransactionsValue.Text = "0";
            this.cardAverage.BackColor = Color.FromArgb(255, 250, 240);
            this.cardAverage.BorderStyle = BorderStyle.FixedSingle;
            this.cardAverage.Controls.Add(this.lblCardAverageTitle);
            this.cardAverage.Controls.Add(this.lblCardAverageValue);
            this.cardAverage.Dock = DockStyle.Fill;
            this.cardAverage.Margin = new Padding(4);
            this.lblCardAverageTitle.AutoSize = true;
            this.lblCardAverageTitle.ForeColor = Color.DimGray;
            this.lblCardAverageTitle.Location = new Point(14, 12);
            this.lblCardAverageTitle.Text = "AVERAGE TRANSACTION VALUE";
            this.lblCardAverageValue.AutoSize = true;
            this.lblCardAverageValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblCardAverageValue.ForeColor = Color.DarkOrange;
            this.lblCardAverageValue.Location = new Point(14, 36);
            this.lblCardAverageValue.Text = "Rp 0";
            this.pnlBottomGrid.Controls.Add(this.dgvTopProducts);
            this.pnlBottomGrid.Controls.Add(this.lblTopProductsTitle);
            this.pnlBottomGrid.Dock = DockStyle.Bottom;
            this.pnlBottomGrid.Height = 225;
            this.pnlBottomGrid.Padding = new Padding(16, 4, 16, 12);
            this.lblTopProductsTitle.AutoSize = true;
            this.lblTopProductsTitle.Dock = DockStyle.Top;
            this.lblTopProductsTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblTopProductsTitle.Padding = new Padding(0, 2, 0, 6);
            this.lblTopProductsTitle.Text = "Top 10 Best-Selling Products";
            this.dgvTopProducts.AllowUserToAddRows = false;
            this.dgvTopProducts.AllowUserToDeleteRows = false;
            this.dgvTopProducts.AutoGenerateColumns = false;
            this.dgvTopProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopProducts.BackgroundColor = Color.White;
            this.dgvTopProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colRank,
                this.colSku,
                this.colProductName,
                this.colCategory,
                this.colQtySold,
                this.colRevenue
            });
            this.dgvTopProducts.Dock = DockStyle.Fill;
            this.dgvTopProducts.MultiSelect = false;
            this.dgvTopProducts.ReadOnly = true;
            this.dgvTopProducts.RowHeadersVisible = false;
            this.dgvTopProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.colRank.DataPropertyName = "Rank";
            this.colRank.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.colRank.FillWeight = 7F;
            this.colRank.HeaderText = "#";
            this.colSku.DataPropertyName = "Sku";
            this.colSku.FillWeight = 13F;
            this.colSku.HeaderText = "SKU";
            this.colProductName.DataPropertyName = "ProductName";
            this.colProductName.FillWeight = 32F;
            this.colProductName.HeaderText = "Product";
            this.colCategory.DataPropertyName = "CategoryName";
            this.colCategory.FillWeight = 20F;
            this.colCategory.HeaderText = "Category";
            this.colQtySold.DataPropertyName = "TotalQty";
            this.colQtySold.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colQtySold.FillWeight = 11F;
            this.colQtySold.HeaderText = "Qty Sold";
            this.colRevenue.DataPropertyName = "FormattedRevenue";
            this.colRevenue.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colRevenue.FillWeight = 17F;
            this.colRevenue.HeaderText = "Revenue";
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpCharts.Controls.Add(this.chartCategoryRevenue, 0, 0);
            this.tlpCharts.Controls.Add(this.chartDailyRevenue, 1, 0);
            this.tlpCharts.Dock = DockStyle.Fill;
            this.tlpCharts.Padding = new Padding(12, 4, 12, 4);
            this.tlpCharts.RowCount = 1;
            this.tlpCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            catArea.AxisX.Interval = 1;
            catArea.AxisX.LabelStyle.Angle = -25;
            catArea.AxisX.MajorGrid.Enabled = false;
            catArea.AxisY.LabelStyle.Format = "Rp #,##0";
            catArea.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            this.chartCategoryRevenue.ChartAreas.Add(catArea);
            this.chartCategoryRevenue.Dock = DockStyle.Fill;
            this.chartCategoryRevenue.Margin = new Padding(4);
            catSeries.ChartArea = "CategoryArea";
            catSeries.ChartType = SeriesChartType.Column;
            catSeries.Color = Color.FromArgb(0, 120, 215);
            catSeries.ToolTip = "#VALX: Rp #VALY{N0}";
            this.chartCategoryRevenue.Series.Add(catSeries);
            catTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.chartCategoryRevenue.Titles.Add(catTitle);
            dailyArea.AxisX.LabelStyle.Format = "dd MMM";
            dailyArea.AxisX.MajorGrid.LineColor = Color.WhiteSmoke;
            dailyArea.AxisY.LabelStyle.Format = "Rp #,##0";
            dailyArea.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            this.chartDailyRevenue.ChartAreas.Add(dailyArea);
            this.chartDailyRevenue.Dock = DockStyle.Fill;
            this.chartDailyRevenue.Margin = new Padding(4);
            dailySeries.BorderWidth = 3;
            dailySeries.ChartArea = "DailyArea";
            dailySeries.ChartType = SeriesChartType.Line;
            dailySeries.Color = Color.SeaGreen;
            dailySeries.MarkerSize = 6;
            dailySeries.MarkerStyle = MarkerStyle.Circle;
            dailySeries.ToolTip = "#VALX{dd MMM yyyy}: Rp #VALY{N0}";
            dailySeries.XValueType = ChartValueType.Date;
            this.chartDailyRevenue.Series.Add(dailySeries);
            dailyTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.chartDailyRevenue.Titles.Add(dailyTitle);
            this.ClientSize = new Size(1000, 620);
            this.Controls.Add(this.tlpCharts);
            this.Controls.Add(this.pnlBottomGrid);
            this.Controls.Add(this.tlpCards);
            this.Controls.Add(this.pnlHeader);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Text = "Sales Report";
            this.Load += new System.EventHandler(this.SalesReportForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlpCards.ResumeLayout(false);
            this.cardRevenue.ResumeLayout(false);
            this.cardRevenue.PerformLayout();
            this.cardTransactions.ResumeLayout(false);
            this.cardTransactions.PerformLayout();
            this.cardAverage.ResumeLayout(false);
            this.cardAverage.PerformLayout();
            this.tlpCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartCategoryRevenue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDailyRevenue)).EndInit();
            this.pnlBottomGrid.ResumeLayout(false);
            this.pnlBottomGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopProducts)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}