using Microsoft.Data.SqlClient;
using NusaMartBackOfice.Helpers;
using NusaMartBackOfice.Models;

namespace NusaMartBackOfice.Controllers
{
    public class BranchController
    {
        public List<Branch> GetAllBranches(bool includeAllOption = true)
        {
            var branches = new List<Branch>();

            if (includeAllOption)
            {
                branches.Add(new Branch { Id = 0, Code = "ALL", Name = "All Branches", City = string.Empty });
            }

            const string sql = "SELECT id, code, name, city FROM branches ORDER BY code ASC";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        branches.Add(new Branch
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Code = reader.GetString(reader.GetOrdinal("code")),
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            City = reader.GetString(reader.GetOrdinal("city"))
                        });
                    }
                }
            }

            return branches;
        }
    }
}