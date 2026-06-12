namespace CrmPbxSuite.Core.Entities
{
    public class Product : BaseEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Unit { get; set; } = "Adet";
        public decimal UnitPrice { get; set; }
        public decimal TaxRate { get; set; } = 18;
        public bool IsActive { get; set; } = true;
        public decimal StockQuantity { get; set; }
    }
}
