namespace CrmPbxSuite.Core.Enums
{
    public enum UserRole
    {
        Admin = 1,
        Manager = 2,
        Operator = 3,
        SalesRep = 4
    }

    public enum CustomerType
    {
        Individual = 1,
        Corporate = 2
    }

    public enum CustomerStatus
    {
        Active = 1,
        Passive = 2,
        Blocked = 3,
        Potential = 4
    }

    public enum CallDirection
    {
        Inbound = 1,
        Outbound = 2
    }

    public enum CallStatus
    {
        Answered = 1,
        Missed = 2,
        Busy = 3,
        NoAnswer = 4,
        Voicemail = 5
    }

    public enum TaskPriority
    {
        Low = 1,
        Normal = 2,
        High = 3,
        Critical = 4
    }

    public enum TaskStatus
    {
        Pending = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4,
        Postponed = 5
    }

    public enum OpportunityStage
    {
        Lead = 1,
        Qualified = 2,
        Proposal = 3,
        Negotiation = 4,
        ClosedWon = 5,
        ClosedLost = 6
    }

    public enum OpportunityStatus
    {
        Open = 1,
        Won = 2,
        Lost = 3,
        OnHold = 4
    }

    public enum OfferStatus
    {
        Draft = 1,
        Sent = 2,
        Accepted = 3,
        Rejected = 4,
        Expired = 5,
        Revised = 6
    }

    public enum TelephonyType
    {
        SIP = 1,
        CloudPBX = 2,
        IPPBX = 3,
        AnalogAdapter = 4,
        CallerID = 5,
        Modem = 6
    }
}
