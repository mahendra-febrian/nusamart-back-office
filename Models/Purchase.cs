namespace NusaMartBackOfice.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public string PurchaseNo { get; set; }
        public int SupplierId { get; set; }
        public int UserId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public long Total { get; set; }
        public List<PurchaseDetail> Details { get; set; } = new List<PurchaseDetail>();
    }
}