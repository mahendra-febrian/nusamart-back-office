using System.Globalization;

namespace NusaMartBackOfice.Models
{
    public class PurchaseDetail
    {
        private static readonly NumberFormatInfo RupiahNumberFormat = new NumberFormatInfo
        {
            NumberGroupSeparator = ".",
            NumberDecimalDigits = 0
        };

        public int ProductId { get; set; }
        public string Sku { get; set; }
        public string ProductName { get; set; }
        public long Qty { get; set; }
        public long UnitCost { get; set; }

        public long Subtotal => Qty * UnitCost;
        public string FormattedUnitCost => $"Rp {UnitCost.ToString("N0", RupiahNumberFormat)}";
        public string FormattedSubtotal => $"Rp {Subtotal.ToString("N0", RupiahNumberFormat)}";
    }
}