using System;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Entities
{
    public class Opportunity : BaseEntity
    {
        public string Title { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal EstimatedValue { get; set; }
        public decimal? ActualValue { get; set; }
        public OpportunityStage Stage { get; set; } = OpportunityStage.Lead;
        public int Probability { get; set; } = 10; // 0-100
        public DateTime? ExpectedCloseDate { get; set; }
        public DateTime? ActualCloseDate { get; set; }
        public int AssignedUserId { get; set; }
        public string AssignedUserName { get; set; }
        public string Description { get; set; }
        public string LostReason { get; set; }
        public string Source { get; set; }
        public OpportunityStatus Status { get; set; } = OpportunityStatus.Open;
    }
}
