using Microsoft.Data.SqlClient;
using NusaMartBackOfice.Helpers;
using NusaMartBackOfice.Models;
using NusaMartBackOfice.Helpers;
using System;
using System.Collections.Generic;

namespace NusaMartBackOfice.Controllers
{
    public class SalesReportController
    {
        // A5.2 & A5.5: Summary metrics using COUNT, SUM, and AVG
        public SalesSummary GetSalesSummary(DateTime startDate, DateTime endDate, int? branchId)
        {
            string sql = @"
                SELECT
                    ISNULL(SUM(CAST(s.total AS BIGINT)), 0) AS total_revenue,
                    COUNT(s.id) AS transaction_count,
                    ISNULL(AVG(CAST(s.total AS DECIMAL(18, 2))), 0) AS avg_transaction_value
                FROM sales s
                WHERE s.sale_date >= @StartDate AND s.sale_date <= @EndDate";

            if (branchId.HasValue && branchId.Value > 0)
            {
                sql += " AND s.branch_id = @BranchId";
            }

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddFilterParameters(cmd, startDate, endDate, branchId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new SalesSummary
                        {
                            TotalRevenue = Convert.ToInt64(reader["total_revenue"]),
                            TransactionCount = Convert.ToInt32(reader["transaction_count"]),
                            AverageTransactionValue = Convert.ToDecimal(reader["avg_transaction_value"])
                        };
                    }
                }
            }

            return new SalesSummary();
        }

        // A5.3 & A5.5: Revenue per category using JOIN + SUM + GROUP BY
        public List<CategoryRevenueItem> GetRevenueByCategory(DateTime startDate, DateTime endDate, int? branchId)
        {
            var results = new List<CategoryRevenueItem>();

            string branchClause = (branchId.HasValue && branchId.Value > 0)
                ? "AND s.branch_id = @BranchId"
                : string.Empty;

            string sql = $@"
                SELECT
                    c.name AS category_name,
                    ISNULL(SUM(sd.qty * sd.unit_price), 0) AS category_revenue
                FROM categories c
                LEFT JOIN products p ON p.category_id = c.id
                LEFT JOIN sale_details sd ON sd.product_id = p.id
                LEFT JOIN sales s ON sd.sale_id = s.id
                    AND s.sale_date >= @StartDate
                    AND s.sale_date <= @EndDate
                    {branchClause}
                GROUP BY c.id, c.name
                ORDER BY category_revenue DESC, c.name ASC";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddFilterParameters(cmd, startDate, endDate, branchId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new CategoryRevenueItem
                        {
                            CategoryName = reader.GetString(reader.GetOrdinal("category_name")),
                            Revenue = Convert.ToInt64(reader["category_revenue"])
                        });
                    }
                }
            }

            return results;
        }

        // A5.3 & A5.5: Daily revenue trend using SUM + GROUP BY sale_date
        public List<DailyRevenueItem> GetDailyRevenue(DateTime startDate, DateTime endDate, int? branchId)
        {
            var results = new List<DailyRevenueItem>();

            string sql = @"
                SELECT
                    s.sale_date,
                    ISNULL(SUM(CAST(s.total AS BIGINT)), 0) AS daily_revenue
                FROM sales s
                WHERE s.sale_date >= @StartDate AND s.sale_date <= @EndDate";

            if (branchId.HasValue && branchId.Value > 0)
            {
                sql += " AND s.branch_id = @BranchId";
            }

            sql += " GROUP BY s.sale_date ORDER BY s.sale_date ASC";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddFilterParameters(cmd, startDate, endDate, branchId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new DailyRevenueItem
                        {
                            SaleDate = reader.GetDateTime(reader.GetOrdinal("sale_date")),
                            Revenue = Convert.ToInt64(reader["daily_revenue"])
                        });
                    }
                }
            }

            return results;
        }

        // A5.4 & A5.5: Top 10 best-selling products (qty & revenue) using JOIN + SUM + GROUP BY
        public List<TopProductItem> GetTop10Products(DateTime startDate, DateTime endDate, int? branchId)
        {
            var results = new List<TopProductItem>();

            string sql = @"
                SELECT TOP 10
                    p.sku,
                    p.name AS product_name,
                    c.name AS category_name,
                    SUM(sd.qty) AS total_qty,
                    SUM(sd.qty * sd.unit_price) AS total_revenue
                FROM sale_details sd
                INNER JOIN sales s ON sd.sale_id = s.id
                INNER JOIN products p ON sd.product_id = p.id
                INNER JOIN categories c ON p.category_id = c.id
                WHERE s.sale_date >= @StartDate AND s.sale_date <= @EndDate";

            if (branchId.HasValue && branchId.Value > 0)
            {
                sql += " AND s.branch_id = @BranchId";
            }

            sql += @"
                GROUP BY p.id, p.sku, p.name, c.name
                ORDER BY total_qty DESC, total_revenue DESC";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddFilterParameters(cmd, startDate, endDate, branchId);
                conn.Open();

                int rank = 1;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new TopProductItem
                        {
                            Rank = rank++,
                            Sku = reader.GetString(reader.GetOrdinal("sku")),
                            ProductName = reader.GetString(reader.GetOrdinal("product_name")),
                            CategoryName = reader.GetString(reader.GetOrdinal("category_name")),
                            TotalQty = Convert.ToInt64(reader["total_qty"]),
                            TotalRevenue = Convert.ToInt64(reader["total_revenue"])
                        });
                    }
                }
            }

            return results;
        }

        private void AddFilterParameters(SqlCommand cmd, DateTime startDate, DateTime endDate, int? branchId)
        {
            cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
            cmd.Parameters.AddWithValue("@EndDate", endDate.Date);

            if (branchId.HasValue && branchId.Value > 0)
            {
                cmd.Parameters.AddWithValue("@BranchId", branchId.Value);
            }
        }
    }
}