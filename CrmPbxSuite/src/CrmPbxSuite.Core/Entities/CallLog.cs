using System;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Entities
{
    public class CallLog : BaseEntity
    {
        public int? CustomerId { get; set; }
        public string CallerNumber { get; set; }
        public string DialedNumber { get; set; }
        public CallDirection Direction { get; set; }
        public CallStatus Status { get; set; }
        public DateTime CallStartTime { get; set; }
        public DateTime? CallEndTime { get; set; }
        public int DurationSeconds { get; set; }
        public int? UserId { get; set; }
        public string Notes { get; set; }
        public string RecordingPath { get; set; }
        public bool IsAnswered { get; set; }

        public string CustomerName { get; set; }
        public string DurationFormatted => TimeSpan.FromSeconds(DurationSeconds).ToString(@"mm\:ss");
    }
}
