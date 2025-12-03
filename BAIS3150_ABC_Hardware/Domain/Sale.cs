namespace BAIS3150_ABC_Hardware.Domain
{
    public class Sale
    {
        public int SaleNumber { get; set; }
        public DateTime SaleDate { get; set; }
        public string SalesPerson { get; set; } = string.Empty;
        public string CustomerID { get; set; } = string.Empty;
        public decimal SubTotal { get; set; }
        public decimal GST { get; set; }
        public decimal SaleTotal { get; set; }
        public List<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}