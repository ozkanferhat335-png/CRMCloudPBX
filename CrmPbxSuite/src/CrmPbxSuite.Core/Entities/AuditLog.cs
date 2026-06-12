using System;

namespace CrmPbxSuite.Core.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; }
        public string Action { get; set; }       // CREATE, UPDATE, DELETE, LOGIN, LOGOUT
        public string EntityType { get; set; }   // Customer, CallLog, Task, etc.
        public int? EntityId { get; set; }
        public string OldValues { get; set; }    // JSON
        public string NewValues { get; set; }    // JSON
        public string IpAddress { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Description { get; set; }
    }
}
