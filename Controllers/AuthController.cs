using Microsoft.Data.SqlClient;
using NusaMartBackOfice.Helpers;
using NusaMartBackOfice.Models;

namespace NusaMartBackOfice.Controllers
{
    public class AuthResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
        public User User { get; set; }
    }

    public class AuthController
    {
        public AuthResult Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return new AuthResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Email and password are required."
                };
            }

            User user = GetUserByEmail(email.Trim());

            string inputHash = SecurityConfig.ComputeSha256(password);
            if (user == null || !string.Equals(user.PasswordHash, inputHash, StringComparison.OrdinalIgnoreCase))
            {
                return new AuthResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Email or password is incorrect"
                };
            }

            if (!user.IsActive)
            {
                return new AuthResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Your account is inactive"
                };
            }

            SessionManager.CurrentUser = user;

            return new AuthResult
            {
                IsSuccess = true,
                User = user
            };
        }

        private User GetUserByEmail(string email)
        {
            const string sql = @"
                SELECT u.id, u.role_id, r.name AS role_name, u.full_name,
                       u.email, u.password_hash, u.is_active, u.created_at
                FROM users u
                INNER JOIN roles r ON u.role_id = r.id
                WHERE u.email = @Email";

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new User
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("id")),
                        RoleId = reader.GetInt32(reader.GetOrdinal("role_id")),
                        RoleName = reader.GetString(reader.GetOrdinal("role_name")),
                        FullName = reader.GetString(reader.GetOrdinal("full_name")),
                        Email = reader.GetString(reader.GetOrdinal("email")),
                        PasswordHash = reader.IsDBNull(reader.GetOrdinal("password_hash"))
                            ? string.Empty
                            : reader.GetString(reader.GetOrdinal("password_hash")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at"))
                    };
                }
            }
        }
    }
}