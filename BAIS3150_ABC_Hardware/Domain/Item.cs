namespace BAIS3150_ABC_Hardware.Domain
{
    public class Item
    {
        public string ItemCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public bool Deleted { get; set; } = false;
        public int QuantityOnHand  { get; set; }
    }
}