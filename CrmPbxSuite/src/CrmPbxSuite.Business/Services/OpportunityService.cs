using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.Data.Repositories;

namespace CrmPbxSuite.Business.Services
{
    public class OpportunityService : IOpportunityService
    {
        private readonly OpportunityRepository _opportunityRepository;
        private readonly IAuthService _authService;

        public OpportunityService(OpportunityRepository opportunityRepository, IAuthService authService)
        {
            _opportunityRepository = opportunityRepository;
            _authService = authService;
        }

        public int Create(Opportunity opportunity)
        {
            var currentUser = _authService.GetCurrentUser();
            opportunity.CreatedByUserId = currentUser?.Id;
            if (opportunity.AssignedUserId == 0)
                opportunity.AssignedUserId = currentUser?.Id ?? 1;
            return _opportunityRepository.Add(opportunity);
        }

        public void Update(Opportunity opportunity)
        {
            opportunity.UpdatedByUserId = _authService.GetCurrentUser()?.Id;
            _opportunityRepository.Update(opportunity);
        }

        public void Delete(int id) => _opportunityRepository.SoftDelete(id);

        public Opportunity GetById(int id) => _opportunityRepository.GetById(id);

        public IEnumerable<Opportunity> GetByCustomer(int customerId) =>
            _opportunityRepository.GetByCustomer(customerId);

        public IEnumerable<Opportunity> GetActiveOpportunities() =>
            _opportunityRepository.GetActiveOpportunities();

        public IEnumerable<Opportunity> GetByStage(OpportunityStage stage) =>
            _opportunityRepository.GetByStage(stage);

        public void MoveToStage(int opportunityId, OpportunityStage newStage)
        {
            var opp = _opportunityRepository.GetById(opportunityId);
            if (opp == null) return;
            opp.Stage = newStage;
            // Update probability based on stage
            opp.Probability = GetDefaultProbability(newStage);
            _opportunityRepository.Update(opp);
        }

        public void MarkAsWon(int opportunityId, decimal actualValue)
        {
            var opp = _opportunityRepository.GetById(opportunityId);
            if (opp == null) return;
            opp.Stage = OpportunityStage.ClosedWon;
            opp.Status = OpportunityStatus.Won;
            opp.ActualValue = actualValue;
            opp.ActualCloseDate = DateTime.Now;
            opp.Probability = 100;
            _opportunityRepository.Update(opp);
        }

        public void MarkAsLost(int opportunityId, string reason)
        {
            var opp = _opportunityRepository.GetById(opportunityId);
            if (opp == null) return;
            opp.Stage = OpportunityStage.ClosedLost;
            opp.Status = OpportunityStatus.Lost;
            opp.LostReason = reason;
            opp.ActualCloseDate = DateTime.Now;
            opp.Probability = 0;
            _opportunityRepository.Update(opp);
        }

        public decimal GetTotalPipelineValue() => _opportunityRepository.GetTotalPipelineValue();

        public Dictionary<string, decimal> GetPipelineByStage() =>
            _opportunityRepository.GetPipelineByStage();

        public int GetActiveCount() => _opportunityRepository.GetActiveOpportunityCount();

        private int GetDefaultProbability(OpportunityStage stage)
        {
            switch (stage)
            {
                case OpportunityStage.Lead: return 10;
                case OpportunityStage.Qualified: return 25;
                case OpportunityStage.Proposal: return 50;
                case OpportunityStage.Negotiation: return 75;
                case OpportunityStage.ClosedWon: return 100;
                case OpportunityStage.ClosedLost: return 0;
                default: return 10;
            }
        }
    }
}
