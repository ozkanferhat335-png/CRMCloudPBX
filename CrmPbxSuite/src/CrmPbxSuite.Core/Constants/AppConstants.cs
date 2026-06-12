namespace CrmPbxSuite.Core.Constants
{
    public static class AppConstants
    {
        public const string AppName = "CRM PBX Desktop Suite";
        public const string AppVersion = "1.0.0";
        public const string DatabaseFileName = "CrmPbxSuite.db";
        public const string LogFileName = "app.log";
        public const string BackupFolder = "Backups";
        public const string ReportsFolder = "Reports";
        public const string OffersFolder = "Offers";

        public static class Permissions
        {
            public const string ViewCustomers = "VIEW_CUSTOMERS";
            public const string EditCustomers = "EDIT_CUSTOMERS";
            public const string DeleteCustomers = "DELETE_CUSTOMERS";
            public const string ViewCalls = "VIEW_CALLS";
            public const string ViewReports = "VIEW_REPORTS";
            public const string ManageUsers = "MANAGE_USERS";
            public const string ManageSettings = "MANAGE_SETTINGS";
            public const string ViewOffers = "VIEW_OFFERS";
            public const string EditOffers = "EDIT_OFFERS";
            public const string ViewOpportunities = "VIEW_OPPORTUNITIES";
            public const string EditOpportunities = "EDIT_OPPORTUNITIES";
        }

        public static class Settings
        {
            public const string CompanyName = "CompanyName";
            public const string CompanyPhone = "CompanyPhone";
            public const string CompanyEmail = "CompanyEmail";
            public const string CompanyAddress = "CompanyAddress";
            public const string TelephonyType = "TelephonyType";
            public const string SipServer = "SipServer";
            public const string SipPort = "SipPort";
            public const string SipUsername = "SipUsername";
            public const string SipPassword = "SipPassword";
            public const string ComPort = "ComPort";
            public const string ComBaudRate = "ComBaudRate";
            public const string AutoBackup = "AutoBackup";
            public const string BackupInterval = "BackupInterval";
            public const string SmtpServer = "SmtpServer";
            public const string SmtpPort = "SmtpPort";
            public const string SmtpUsername = "SmtpUsername";
            public const string SmtpPassword = "SmtpPassword";
            public const string DefaultTaxRate = "DefaultTaxRate";
            public const string DefaultCurrency = "DefaultCurrency";
            public const string OfferValidDays = "OfferValidDays";
        }
    }
}
