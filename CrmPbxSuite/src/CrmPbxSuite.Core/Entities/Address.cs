namespace CrmPbxSuite.Core.Entities
{
    public class Address : BaseEntity
    {
        public int CustomerId { get; set; }
        public string AddressType { get; set; } = "Fatura"; // Fatura, Teslimat, Diğer
        public string Street { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; } = "Türkiye";
        public bool IsPrimary { get; set; } = false;
    }
}
