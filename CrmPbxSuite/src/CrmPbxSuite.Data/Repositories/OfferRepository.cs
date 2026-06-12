using System;
using System.Collections.Generic;
using Dapper;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Interfaces.Repositories;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Repositories
{
    public class OfferRepository : GenericRepository<Offer>, IOfferRepository
    {
        protected override string TableName => "Offers";

        public OfferRepository(DatabaseContext context) : base(context) { }

        public override int Add(Offer entity)
        {
            entity.CreatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                var sql = @"INSERT INTO Offers 
                    (OfferNumber, CustomerId, CustomerName, CustomerAddress, OpportunityId, OfferDate,
                     ValidUntil, Status, SubTotal, TaxRate, TaxAmount, DiscountAmount, TotalAmount,
                     Currency, Notes, Terms, PreparedByUserId, PreparedByUserName, CreatedAt, CreatedByUserId)
                    VALUES 
                    (@OfferNumber, @CustomerId, @CustomerName, @CustomerAddress, @OpportunityId, @OfferDate,
                     @ValidUntil, @Status, @SubTotal, @TaxRate, @TaxAmount, @DiscountAmount, @TotalAmount,
                     @Currency, @Notes, @Terms, @PreparedByUserId, @PreparedByUserName, @CreatedAt, @CreatedByUserId);
                    SELECT last_insert_rowid();";
                var offerId = conn.ExecuteScalar<int>(sql, entity);

                // Insert items
                foreach (var item in entity.Items)
                {
                    item.OfferId = offerId;
                    item.CreatedAt = DateTime.Now;
                    conn.Execute(@"INSERT INTO OfferItems 
                        (OfferId, ProductId, ProductName, Description, Unit, Quantity, UnitPrice,
                         DiscountPercent, TaxRate, LineTotal, SortOrder, CreatedAt)
                        VALUES 
                        (@OfferId, @ProductId, @ProductName, @Description, @Unit, @Quantity, @UnitPrice,
                         @DiscountPercent, @TaxRate, @LineTotal, @SortOrder, @CreatedAt)", item);
                }

                return offerId;
            }
        }

        public override void Update(Offer entity)
        {
            entity.UpdatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                conn.Execute(@"UPDATE Offers SET
                    CustomerName = @CustomerName, CustomerAddress = @CustomerAddress,
                    ValidUntil = @ValidUntil, Status = @Status, SubTotal = @SubTotal,
                    TaxRate = @TaxRate, TaxAmount = @TaxAmount, DiscountAmount = @DiscountAmount,
                    TotalAmount = @TotalAmount, Currency = @Currency, Notes = @Notes, Terms = @Terms,
                    UpdatedAt = @UpdatedAt, UpdatedByUserId = @UpdatedByUserId
                    WHERE Id = @Id", entity);

                // Update items - delete and re-insert
                conn.Execute("DELETE FROM OfferItems WHERE OfferId = @Id", new { Id = entity.Id });
                foreach (var item in entity.Items)
                {
                    item.OfferId = entity.Id;
                    item.CreatedAt = DateTime.Now;
                    conn.Execute(@"INSERT INTO OfferItems 
                        (OfferId, ProductId, ProductName, Description, Unit, Quantity, UnitPrice,
                         DiscountPercent, TaxRate, LineTotal, SortOrder, CreatedAt)
                        VALUES 
                        (@OfferId, @ProductId, @ProductName, @Description, @Unit, @Quantity, @UnitPrice,
                         @DiscountPercent, @TaxRate, @LineTotal, @SortOrder, @CreatedAt)", item);
                }
            }
        }

        public IEnumerable<Offer> GetByCustomer(int customerId)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Offer>(
                    "SELECT * FROM Offers WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY OfferDate DESC",
                    new { Id = customerId });
            }
        }

        public Offer GetWithItems(int offerId)
        {
            using (var conn = _context.GetConnection())
            {
                var offer = conn.QueryFirstOrDefault<Offer>(
                    "SELECT * FROM Offers WHERE Id = @Id AND IsDeleted = 0", new { Id = offerId });
                if (offer != null)
                {
                    offer.Items = (System.Collections.Generic.List<OfferItem>)conn.Query<OfferItem>(
                        "SELECT * FROM OfferItems WHERE OfferId = @Id AND IsDeleted = 0 ORDER BY SortOrder",
                        new { Id = offerId });
                }
                return offer;
            }
        }

        public string GenerateOfferNumber()
        {
            using (var conn = _context.GetConnection())
            {
                var year = DateTime.Now.Year;
                var count = conn.ExecuteScalar<int>(
                    "SELECT COUNT(*) FROM Offers WHERE strftime('%Y', CreatedAt) = @Year",
                    new { Year = year.ToString() });
                return $"TKL-{year}-{(count + 1):D4}";
            }
        }

        public IEnumerable<Offer> GetByDateRange(DateTime start, DateTime end)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Offer>(@"
                    SELECT * FROM Offers 
                    WHERE OfferDate >= @Start AND OfferDate <= @End AND IsDeleted = 0
                    ORDER BY OfferDate DESC",
                    new { Start = start.ToString("yyyy-MM-dd"), End = end.ToString("yyyy-MM-dd") });
            }
        }

        public decimal GetTotalSalesAmount(DateTime? startDate = null, DateTime? endDate = null)
        {
            using (var conn = _context.GetConnection())
            {
                var dateFilter = "";
                if (startDate.HasValue)
                    dateFilter += $" AND OfferDate >= '{startDate.Value:yyyy-MM-dd}'";
                if (endDate.HasValue)
                    dateFilter += $" AND OfferDate <= '{endDate.Value:yyyy-MM-dd}'";

                return conn.ExecuteScalar<decimal>(
                    $"SELECT COALESCE(SUM(TotalAmount), 0) FROM Offers WHERE Status = 3 AND IsDeleted = 0 {dateFilter}");
            }
        }
    }
}
