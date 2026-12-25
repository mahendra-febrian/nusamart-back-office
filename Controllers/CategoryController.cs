using Microsoft.Data.SqlClient;
using NusaMartBackOfice.Helpers;
using NusaMartBackOfice.Models;

namespace NusaMartBackOfice.Controllers
{
    public class CategoryController
    {
        public List<Category> GetAllCategories(bool includeAllOption = false)
        {
            var categories = new List<Category>();

            if (includeAllOption)
            {
                categories.Add(new Category { Id = 0, Name = "All" });
            }

            const string sql = "SELECT id, name FROM categories ORDER BY name ASC";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Name = reader.GetString(reader.GetOrdinal("name"))
                        });
                    }
                }
            }

            return categories;
        }
    }
}