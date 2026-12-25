using Microsoft.Data.SqlClient;

namespace NusaMartBackOfice.Helpers
{
    public static class BusinessRules
    {
        public const string ActiveProductSqlCondition = "deleted_at IS NULL";

        public static string GenerateInvoiceNumber(SqlConnection conn, SqlTransaction tx, DateTime saleDate)
        {
            string prefix = $"INV-{saleDate:yyyy-MM-dd}-";
            string query = @"
                SELECT ISNULL(MAX(CAST(RIGHT(invoice_no, 4) AS INT)), 0)
                FROM sales
                WHERE invoice_no LIKE @Prefix + '%'";

            using (SqlCommand cmd = new SqlCommand(query, conn, tx))
            {
                cmd.Parameters.AddWithValue("@Prefix", prefix);
                int lastNumber = Convert.ToInt32(cmd.ExecuteScalar());
                return $"{prefix}{(lastNumber + 1):D4}";
            }
        }

        public static int CalculateEarnedPoints(long totalPaid)
        {
            if (totalPaid <= 0) return 0;
            return (int)(totalPaid / 10000);
        }

        public static long CalculateRedemptionDiscount(int pointsToRedeem)
        {
            if (pointsToRedeem < 100) return 0;
            int redeemableBundles = pointsToRedeem / 100;
            return redeemableBundles * 10000L;
        }

        public static bool IsLowStock(long stock, long minStock)
        {
            return stock <= minStock;
        }

        public static string GeneratePurchaseNumber(SqlConnection conn, SqlTransaction tx, DateTime purchaseDate)
        {
            string prefix = $"PO-{purchaseDate:yyyyMMdd}-";
            string query = @"
                SELECT ISNULL(MAX(CAST(RIGHT(purchase_no, 4) AS INT)), 0)
                FROM purchases WITH (UPDLOCK, HOLDLOCK)
                WHERE purchase_no LIKE @Prefix + '%'";

            using (SqlCommand cmd = new SqlCommand(query, conn, tx))
            {
                cmd.Parameters.AddWithValue("@Prefix", prefix);
                int lastNumber = Convert.ToInt32(cmd.ExecuteScalar());
                return $"{prefix}{(lastNumber + 1):D4}";
            }
        }
    }
}