using System;

namespace CrmPbxSuite.Core.Entities
{
    /// <summary>
    /// Tüm entity sınıflarının türediği temel sınıf.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedByUserId { get; set; }
        public int? UpdatedByUserId { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
