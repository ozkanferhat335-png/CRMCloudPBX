using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Interfaces.Services
{
    public interface IOpportunityService
    {
        int Create(Opportunity opportunity);
        void Update(Opportunity opportunity);
        void Delete(int id);
        Opportunity GetById(int id);
        IEnumerable<Opportunity> GetByCustomer(int customerId);
        IEnumerable<Opportunity> GetActiveOpportunities();
        IEnumerable<Opportunity> GetByStage(OpportunityStage stage);
        void MoveToStage(int opportunityId, OpportunityStage newStage);
        void MarkAsWon(int opportunityId, decimal actualValue);
        void MarkAsLost(int opportunityId, string reason);
        decimal GetTotalPipelineValue();
        Dictionary<string, decimal> GetPipelineByStage();
        int GetActiveCount();
    }
}
