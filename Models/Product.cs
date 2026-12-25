using NusaMartBackOfice.Helpers;
using System.Globalization;

namespace NusaMartBackOfice.Models
{
    public class Product
    {
        private static readonly NumberFormatInfo RupiahNumberFormat = new NumberFormatInfo
        {
            NumberGroupSeparator = ".",
            NumberDecimalDigits = 0
        };

        public int Id { get; set; }
        public string Sku { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public long Price { get; set; }
        public long Stock { get; set; }
        public long MinStock { get; set; }
        public string ImageUrl { get; set; }
        public DateTime? DeletedAt { get; set; }

        public string FormattedPrice => $"Rp {Price.ToString("N0", RupiahNumberFormat)}";

        public bool IsLowStock => BusinessRules.IsLowStock(Stock, MinStock);
        public string Status => IsLowStock ? "LOW STOCK" : "OK";
        public string SkuAndName => $"{Sku} - {Name}";
    }
}