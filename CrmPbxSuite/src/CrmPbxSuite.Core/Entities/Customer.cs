using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Entities
{
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public string Phone { get; set; }
        public string GSM { get; set; }
        public string Email { get; set; }
        public string TaxNumber { get; set; }
        public string TaxOffice { get; set; }
        public string Description { get; set; }
        public CustomerType CustomerType { get; set; } = CustomerType.Individual;
        public CustomerStatus Status { get; set; } = CustomerStatus.Active;
        public string Tags { get; set; }
        public int? AssignedUserId { get; set; }
        public DateTime? LastContactDate { get; set; }
        public string Source { get; set; }

        // Navigation
        public Address PrimaryAddress { get; set; }
        public List<Address> Addresses { get; set; } = new List<Address>();
        public List<CustomerNote> Notes { get; set; } = new List<CustomerNote>();
        public List<CallLog> CallLogs { get; set; } = new List<CallLog>();
        public List<Task> Tasks { get; set; } = new List<Task>();
        public List<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
        public List<Offer> Offers { get; set; } = new List<Offer>();

        public string FullName => string.IsNullOrWhiteSpace(CompanyName)
            ? $"{FirstName} {LastName}"
            : $"{FirstName} {LastName} ({CompanyName})";

        public string DisplayName => !string.IsNullOrWhiteSpace(CompanyName)
            ? CompanyName
            : $"{FirstName} {LastName}";
    }
}
