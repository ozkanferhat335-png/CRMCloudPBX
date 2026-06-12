using System;

namespace CrmPbxSuite.Core.Entities
{
    public class Notification : BaseEntity
    {
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string NotificationType { get; set; } // Task, Call, Opportunity, System
        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }
        public int? RelatedEntityId { get; set; }
        public string RelatedEntityType { get; set; }
    }
}
