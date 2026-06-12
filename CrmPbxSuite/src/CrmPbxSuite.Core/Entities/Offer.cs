using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Entities
{
    public class Offer : BaseEntity
    {
        public string OfferNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public int? OpportunityId { get; set; }
        public DateTime OfferDate { get; set; } = DateTime.Now;
        public DateTime ValidUntil { get; set; }
        public OfferStatus Status { get; set; } = OfferStatus.Draft;
        public decimal SubTotal { get; set; }
        public decimal TaxRate { get; set; } = 18;
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "TRY";
        public string Notes { get; set; }
        public string Terms { get; set; }
        public int PreparedByUserId { get; set; }
        public string PreparedByUserName { get; set; }

        public List<OfferItem> Items { get; set; } = new List<OfferItem>();
    }

    public class OfferItem : BaseEntity
    {
        public int OfferId { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string Unit { get; set; } = "Adet";
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal TaxRate { get; set; } = 18;
        public decimal LineTotal { get; set; }
        public int SortOrder { get; set; }
    }
}
