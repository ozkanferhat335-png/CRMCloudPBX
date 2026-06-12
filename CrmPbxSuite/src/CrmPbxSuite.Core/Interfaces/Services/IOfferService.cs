using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;

namespace CrmPbxSuite.Core.Interfaces.Services
{
    public interface IOfferService
    {
        int Create(Offer offer);
        void Update(Offer offer);
        void Delete(int id);
        Offer GetById(int id);
        Offer GetWithItems(int id);
        IEnumerable<Offer> GetByCustomer(int customerId);
        IEnumerable<Offer> GetByDateRange(DateTime start, DateTime end);
        string GenerateOfferNumber();
        void CalculateTotals(Offer offer);
        byte[] GeneratePdf(int offerId);
        void SendByEmail(int offerId, string toEmail);
        decimal GetTotalSalesAmount(DateTime? startDate = null, DateTime? endDate = null);
    }
}
