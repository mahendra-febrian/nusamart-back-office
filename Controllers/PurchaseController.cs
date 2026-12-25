using Microsoft.Data.SqlClient;
using NusaMartBackOfice.Helpers;
using NusaMartBackOfice.Models;

namespace NusaMartBackOfice.Controllers
{
    public class PurchaseSaveResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string PurchaseNo { get; set; }
    }

    public class PurchaseController
    {
        public PurchaseSaveResult SaveGoodsReceiving(int supplierId, DateTime purchaseDate, IList<PurchaseDetail> items)
        {
            if (!SessionManager.IsLoggedIn)
            {
                return new PurchaseSaveResult
                {
                    IsSuccess = false,
                    Message = "Session expired. Please log in again."
                };
            }

            if (supplierId <= 0)
            {
                return new PurchaseSaveResult
                {
                    IsSuccess = false,
                    Message = "Please select a supplier."
                };
            }

            if (purchaseDate.Date > DateTime.Today)
            {
                return new PurchaseSaveResult
                {
                    IsSuccess = false,
                    Message = "Purchase date cannot be in the future."
                };
            }

            if (items == null || items.Count == 0)
            {
                return new PurchaseSaveResult
                {
                    IsSuccess = false,
                    Message = "Please add at least one product before saving."
                };
            }

            foreach (var item in items)
            {
                if (item.ProductId <= 0 || item.Qty <= 0 || item.UnitCost <= 0)
                {
                    return new PurchaseSaveResult
                    {
                        IsSuccess = false,
                        Message = $"Invalid quantity or unit cost for product '{item.ProductName}'."
                    };
                }
            }

            long grandTotal = items.Sum(i => i.Subtotal);

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                conn.Open();

                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        string purchaseNo = BusinessRules.GeneratePurchaseNumber(conn, tx, purchaseDate.Date);

                        const string insertPurchaseSql = @"
                            INSERT INTO purchases (purchase_no, supplier_id, user_id, purchase_date, total)
                            OUTPUT INSERTED.id
                            VALUES (@PurchaseNo, @SupplierId, @UserId, @PurchaseDate, @Total)";

                        int purchaseId;
                        using (SqlCommand cmdHeader = new SqlCommand(insertPurchaseSql, conn, tx))
                        {
                            cmdHeader.Parameters.AddWithValue("@PurchaseNo", purchaseNo);
                            cmdHeader.Parameters.AddWithValue("@SupplierId", supplierId);
                            cmdHeader.Parameters.AddWithValue("@UserId", SessionManager.CurrentUser.Id);
                            cmdHeader.Parameters.AddWithValue("@PurchaseDate", purchaseDate.Date);
                            cmdHeader.Parameters.AddWithValue("@Total", grandTotal);

                            purchaseId = Convert.ToInt32(cmdHeader.ExecuteScalar());
                        }

                        const string insertDetailSql = @"
                            INSERT INTO purchase_details (purchase_id, product_id, qty, unit_cost)
                            VALUES (@PurchaseId, @ProductId, @Qty, @UnitCost)";

                        string updateStockSql = $@"
                            UPDATE products
                            SET stock = stock + @Qty
                            WHERE id = @ProductId AND {BusinessRules.ActiveProductSqlCondition}";

                        foreach (var item in items)
                        {
                            using (SqlCommand cmdDetail = new SqlCommand(insertDetailSql, conn, tx))
                            {
                                cmdDetail.Parameters.AddWithValue("@PurchaseId", purchaseId);
                                cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                                cmdDetail.Parameters.AddWithValue("@Qty", item.Qty);
                                cmdDetail.Parameters.AddWithValue("@UnitCost", item.UnitCost);
                                cmdDetail.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdStock = new SqlCommand(updateStockSql, conn, tx))
                            {
                                cmdStock.Parameters.AddWithValue("@Qty", item.Qty);
                                cmdStock.Parameters.AddWithValue("@ProductId", item.ProductId);

                                int updatedRows = cmdStock.ExecuteNonQuery();
                                if (updatedRows == 0)
                                {
                                    throw new InvalidOperationException(
                                        $"Product '{item.Sku} - {item.ProductName}' is inactive or no longer exists.");
                                }
                            }
                        }

                        tx.Commit();

                        return new PurchaseSaveResult
                        {
                            IsSuccess = true,
                            PurchaseNo = purchaseNo,
                            Message = $"Goods receiving saved successfully.\nPO Number: {purchaseNo}"
                        };
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        return new PurchaseSaveResult
                        {
                            IsSuccess = false,
                            Message = $"Transaction rolled back. Failed to save goods receiving:\n{ex.Message}"
                        };
                    }
                }
            }
        }
    }
}