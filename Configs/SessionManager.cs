using NusaMartBackOfice.Models;

namespace NusaMartBackOfice.Helpers
{
    public static class SessionManager
    {
        public static User CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin =>
            IsLoggedIn && (CurrentUser.RoleId == 1 ||
            string.Equals(CurrentUser.RoleName, "Admin", StringComparison.OrdinalIgnoreCase));

        public static bool IsWarehouse =>
            IsLoggedIn && (CurrentUser.RoleId == 2 ||
            string.Equals(CurrentUser.RoleName, "Warehouse", StringComparison.OrdinalIgnoreCase));

        public static bool IsCashier =>
            IsLoggedIn && (CurrentUser.RoleId == 3 ||
            string.Equals(CurrentUser.RoleName, "Cashier", StringComparison.OrdinalIgnoreCase));

        public static bool CanAccessMasterProduct => IsAdmin || IsWarehouse;
        public static bool IsMasterProductReadOnly => IsWarehouse;
        public static bool CanAccessMasterMember => IsAdmin;
        public static bool CanAccessGoodsReceiving => IsWarehouse;
        public static bool CanAccessSalesReport => IsAdmin;

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}