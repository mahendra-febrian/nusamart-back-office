using Microsoft.Data.SqlClient;
using NusaMartBackOfice.Helpers;
using NusaMartBackOfice.Models;
using System.Text.RegularExpressions;

namespace NusaMartBackOfice.Controllers
{
    public class OperationResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    public class ProductController
    {
        private static readonly Regex SkuRegex = new Regex(@"^NSM-\d{5}$", RegexOptions.Compiled);

        public List<Product> GetProducts(string searchKeyword = "", int? categoryId = null)
        {
            var products = new List<Product>();

            string sql = $@"
                SELECT p.id, p.sku, p.name, p.category_id, c.name AS category_name,
                       p.price, p.stock, p.min_stock, p.image_url, p.deleted_at
                FROM products p
                INNER JOIN categories c ON p.category_id = c.id
                WHERE p.{BusinessRules.ActiveProductSqlCondition}";

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                sql += " AND p.category_id = @CategoryId";
            }

            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                sql += " AND (p.sku LIKE @Keyword OR p.name LIKE @Keyword)";
            }

            sql += " ORDER BY p.sku ASC";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId.Value);
                }

                if (!string.IsNullOrWhiteSpace(searchKeyword))
                {
                    cmd.Parameters.AddWithValue("@Keyword", $"%{searchKeyword.Trim()}%");
                }

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Sku = reader.GetString(reader.GetOrdinal("sku")),
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                            CategoryName = reader.GetString(reader.GetOrdinal("category_name")),
                            Price = reader.GetInt64(reader.GetOrdinal("price")),
                            Stock = reader.GetInt64(reader.GetOrdinal("stock")),
                            MinStock = reader.GetInt64(reader.GetOrdinal("min_stock")),
                            ImageUrl = reader.IsDBNull(reader.GetOrdinal("image_url"))
                                ? null
                                : reader.GetString(reader.GetOrdinal("image_url")),
                            DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at"))
                                ? (DateTime?)null
                                : reader.GetDateTime(reader.GetOrdinal("deleted_at"))
                        });
                    }
                }
            }

            return products;
        }

        public OperationResult InsertProduct(string sku, string name, int categoryId, string priceText, string minStockText)
        {
            if (!ValidateInputs(sku, name, categoryId, priceText, minStockText, null,
                out long price, out long minStock, out string error))
            {
                return new OperationResult { IsSuccess = false, Message = error };
            }

            const string sql = @"
                INSERT INTO products (sku, name, category_id, price, stock, min_stock, deleted_at)
                VALUES (@Sku, @Name, @CategoryId, @Price, 0, @MinStock, NULL)";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Sku", sku.Trim());
                cmd.Parameters.AddWithValue("@Name", name.Trim());
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@MinStock", minStock);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return new OperationResult { IsSuccess = true, Message = "Product added successfully." };
        }

        public OperationResult UpdateProduct(int id, string sku, string name, int categoryId, string priceText, string minStockText)
        {
            if (id <= 0)
            {
                return new OperationResult { IsSuccess = false, Message = "Please select a product to update." };
            }

            if (!ValidateInputs(sku, name, categoryId, priceText, minStockText, id,
                out long price, out long minStock, out string error))
            {
                return new OperationResult { IsSuccess = false, Message = error };
            }

            string sql = $@"
                UPDATE products
                SET sku = @Sku,
                    name = @Name,
                    category_id = @CategoryId,
                    price = @Price,
                    min_stock = @MinStock
                WHERE id = @Id AND {BusinessRules.ActiveProductSqlCondition}";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Sku", sku.Trim());
                cmd.Parameters.AddWithValue("@Name", name.Trim());
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@MinStock", minStock);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    return new OperationResult { IsSuccess = false, Message = "Product not found or already deleted." };
                }
            }

            return new OperationResult { IsSuccess = true, Message = "Product updated successfully." };
        }

        public OperationResult SoftDeleteProduct(int id)
        {
            if (id <= 0)
            {
                return new OperationResult { IsSuccess = false, Message = "Please select a product to delete." };
            }

            string sql = $@"
                UPDATE products
                SET deleted_at = GETDATE()
                WHERE id = @Id AND {BusinessRules.ActiveProductSqlCondition}";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    return new OperationResult { IsSuccess = false, Message = "Product not found or already deleted." };
                }
            }

            return new OperationResult { IsSuccess = true, Message = "Product deleted successfully." };
        }

        private bool ValidateInputs(
            string sku,
            string name,
            int categoryId,
            string priceText,
            string minStockText,
            int? excludeProductId,
            out long price,
            out long minStock,
            out string errorMessage)
        {
            price = 0;
            minStock = 0;
            errorMessage = string.Empty;

            string cleanSku = (sku ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanSku))
            {
                errorMessage = "SKU is required.";
                return false;
            }
            if (!SkuRegex.IsMatch(cleanSku))
            {
                errorMessage = "SKU must follow format NSM-XXXXX (e.g. NSM-00012).";
                return false;
            }

            string cleanName = (name ?? string.Empty).Trim();
            if (cleanName.Length < 3 || cleanName.Length > 100)
            {
                errorMessage = "Product name must be between 3 and 100 characters.";
                return false;
            }

            if (categoryId <= 0)
            {
                errorMessage = "Please select a valid category.";
                return false;
            }

            if (!long.TryParse((priceText ?? string.Empty).Trim(), out price) || price <= 0)
            {
                errorMessage = "Price must be a valid number greater than 0.";
                return false;
            }

            if (!long.TryParse((minStockText ?? string.Empty).Trim(), out minStock) || minStock <= 0)
            {
                errorMessage = "Min stock must be a valid number greater than 0.";
                return false;
            }

            if (IsDuplicateSku(cleanSku, excludeProductId))
            {
                errorMessage = $"SKU '{cleanSku}' is already used by another active product.";
                return false;
            }

            return true;
        }

        private bool IsDuplicateSku(string sku, int? excludeProductId)
        {
            string sql = $@"
                SELECT COUNT(1)
                FROM products
                WHERE sku = @Sku AND {BusinessRules.ActiveProductSqlCondition}";

            if (excludeProductId.HasValue)
            {
                sql += " AND id <> @ExcludeId";
            }

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Sku", sku);
                if (excludeProductId.HasValue)
                {
                    cmd.Parameters.AddWithValue("@ExcludeId", excludeProductId.Value);
                }

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
    }
}