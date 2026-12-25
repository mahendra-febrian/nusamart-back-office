using Microsoft.Data.SqlClient;
using NusaMartBackOfice.Helpers;
using NusaMartBackOfice.Models;

namespace NusaMartBackOfice.Controllers
{
    public class SupplierController
    {
        public List<Supplier> GetAllSuppliers()
        {
            var suppliers = new List<Supplier>();
            const string sql = "SELECT id, name, phone, address FROM suppliers ORDER BY name ASC";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        suppliers.Add(new Supplier
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            Phone = reader.GetString(reader.GetOrdinal("phone")),
                            Address = reader.GetString(reader.GetOrdinal("address"))
                        });
                    }
                }
            }

            return suppliers;
        }
    }
}