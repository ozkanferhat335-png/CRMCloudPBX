namespace CrmPbxSuite.Core.Entities
{
    public class Setting
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Category { get; set; }  // General, Telephony, Email, Backup
        public string Description { get; set; }
        public string DataType { get; set; } = "string"; // string, int, bool, json
    }
}
