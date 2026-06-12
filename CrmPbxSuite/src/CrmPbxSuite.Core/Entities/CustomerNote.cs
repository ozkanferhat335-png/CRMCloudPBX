namespace CrmPbxSuite.Core.Entities
{
    public class CustomerNote : BaseEntity
    {
        public int CustomerId { get; set; }
        public string NoteText { get; set; }
        public string NoteType { get; set; } = "Genel"; // Genel, Önemli, Takip
        public bool IsPinned { get; set; } = false;
        public int UserId { get; set; }
        public string UserFullName { get; set; }
    }
}
