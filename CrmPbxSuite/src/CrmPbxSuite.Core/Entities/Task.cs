using System;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Entities
{
    public class Task : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int AssignedUserId { get; set; }
        public string AssignedUserName { get; set; }
        public TaskPriority Priority { get; set; } = TaskPriority.Normal;
        public TaskStatus Status { get; set; } = TaskStatus.Pending;
        public DateTime DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string TaskType { get; set; } = "Genel"; // Genel, Arama, Ziyaret, Email
        public bool ReminderEnabled { get; set; } = false;
        public DateTime? ReminderAt { get; set; }
        public bool ReminderSent { get; set; } = false;
        public int? RelatedCallLogId { get; set; }
        public int? RelatedOpportunityId { get; set; }
    }
}
