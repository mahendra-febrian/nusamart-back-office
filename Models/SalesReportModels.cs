using System.Globalization;

namespace NusaMartBackOfice.Models
{
    public static class CurrencyFormatter
    {
        private static readonly NumberFormatInfo RupiahFormat = new NumberFormatInfo
        {
            NumberGroupSeparator = ".",
            NumberDecimalDigits = 0
        };

        public static string FormatRp(long amount) => $"Rp {amount.ToString("N0", RupiahFormat)}";
        public static string FormatRp(decimal amount) => $"Rp {Math.Round(amount, 0).ToString("N0", RupiahFormat)}";
    }

    public class SalesSummary
    {
        public long TotalRevenue { get; set; }
        public int TransactionCount { get; set; }
        public decimal AverageTransactionValue { get; set; }

        public string FormattedTotalRevenue => CurrencyFormatter.FormatRp(TotalRevenue);
        public string FormattedAverageValue => CurrencyFormatter.FormatRp(AverageTransactionValue);
    }

    public class CategoryRevenueItem
    {
        public string CategoryName { get; set; }
        public long Revenue { get; set; }
    }

    public class DailyRevenueItem
    {
        public DateTime SaleDate { get; set; }
        public long Revenue { get; set; }
    }

    public class TopProductItem
    {
        public int Rank { get; set; }
        public string Sku { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public long TotalQty { get; set; }
        public long TotalRevenue { get; set; }

        public string FormattedRevenue => CurrencyFormatter.FormatRp(TotalRevenue);
    }
}