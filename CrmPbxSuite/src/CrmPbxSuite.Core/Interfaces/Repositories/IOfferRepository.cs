using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;

namespace CrmPbxSuite.Core.Interfaces.Repositories
{
    public interface IOfferRepository : IRepository<Offer>
    {
        IEnumerable<Offer> GetByCustomer(int customerId);
        Offer GetWithItems(int offerId);
        string GenerateOfferNumber();
        IEnumerable<Offer> GetByDateRange(System.DateTime start, System.DateTime end);
        decimal GetTotalSalesAmount(System.DateTime? startDate = null, System.DateTime? endDate = null);
    }
}
