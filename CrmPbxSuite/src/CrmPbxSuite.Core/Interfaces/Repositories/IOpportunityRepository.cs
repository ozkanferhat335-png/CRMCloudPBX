using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Interfaces.Repositories
{
    public interface IOpportunityRepository : IRepository<Opportunity>
    {
        IEnumerable<Opportunity> GetByCustomer(int customerId);
        IEnumerable<Opportunity> GetByStage(OpportunityStage stage);
        IEnumerable<Opportunity> GetByAssignedUser(int userId);
        IEnumerable<Opportunity> GetActiveOpportunities();
        decimal GetTotalPipelineValue();
        Dictionary<string, decimal> GetPipelineByStage();
        int GetActiveOpportunityCount();
    }
}
