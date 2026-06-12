using System;
using System.Data;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Migrations
{
    /// <summary>
    /// Veritabanı şemasını oluşturur ve başlangıç verilerini ekler.
    /// </summary>
    public class DatabaseInitializer
    {
        private readonly DatabaseContext _context;

        public DatabaseInitializer(DatabaseContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            var conn = _context.GetConnection();
            CreateTables(conn);
            SeedData(conn);
        }

        private void CreateTables(IDbConnection conn)
        {
            var sql = @"
PRAGMA foreign_keys = ON;
PRAGMA journal_mode = WAL;

-- Users
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    PasswordSalt TEXT NOT NULL,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Email TEXT,
    Phone TEXT,
    RoleId INTEGER NOT NULL DEFAULT 3,
    IsActive INTEGER NOT NULL DEFAULT 1,
    LastLoginAt TEXT,
    ProfileImagePath TEXT,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0
);

-- Customers
CREATE TABLE IF NOT EXISTS Customers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    CompanyName TEXT,
    Phone TEXT,
    GSM TEXT,
    Email TEXT,
    TaxNumber TEXT,
    TaxOffice TEXT,
    Description TEXT,
    CustomerType INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    Tags TEXT,
    AssignedUserId INTEGER,
    LastContactDate TEXT,
    Source TEXT,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (AssignedUserId) REFERENCES Users(Id)
);

-- Addresses
CREATE TABLE IF NOT EXISTS Addresses (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId INTEGER NOT NULL,
    AddressType TEXT NOT NULL DEFAULT 'Fatura',
    Street TEXT,
    District TEXT,
    City TEXT,
    Province TEXT,
    PostalCode TEXT,
    Country TEXT DEFAULT 'Türkiye',
    IsPrimary INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);

-- CustomerNotes
CREATE TABLE IF NOT EXISTS CustomerNotes (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId INTEGER NOT NULL,
    NoteText TEXT NOT NULL,
    NoteType TEXT NOT NULL DEFAULT 'Genel',
    IsPinned INTEGER NOT NULL DEFAULT 0,
    UserId INTEGER NOT NULL,
    UserFullName TEXT,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- CallLogs
CREATE TABLE IF NOT EXISTS CallLogs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId INTEGER,
    CallerNumber TEXT,
    DialedNumber TEXT,
    Direction INTEGER NOT NULL DEFAULT 1,
    Status INTEGER NOT NULL DEFAULT 1,
    CallStartTime TEXT NOT NULL,
    CallEndTime TEXT,
    DurationSeconds INTEGER NOT NULL DEFAULT 0,
    UserId INTEGER,
    Notes TEXT,
    RecordingPath TEXT,
    IsAnswered INTEGER NOT NULL DEFAULT 0,
    CustomerName TEXT,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Tasks
CREATE TABLE IF NOT EXISTS Tasks (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    Description TEXT,
    CustomerId INTEGER,
    CustomerName TEXT,
    AssignedUserId INTEGER NOT NULL,
    AssignedUserName TEXT,
    Priority INTEGER NOT NULL DEFAULT 2,
    Status INTEGER NOT NULL DEFAULT 1,
    DueDate TEXT NOT NULL,
    CompletedAt TEXT,
    TaskType TEXT NOT NULL DEFAULT 'Genel',
    ReminderEnabled INTEGER NOT NULL DEFAULT 0,
    ReminderAt TEXT,
    ReminderSent INTEGER NOT NULL DEFAULT 0,
    RelatedCallLogId INTEGER,
    RelatedOpportunityId INTEGER,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (AssignedUserId) REFERENCES Users(Id)
);

-- Opportunities
CREATE TABLE IF NOT EXISTS Opportunities (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    CustomerId INTEGER NOT NULL,
    CustomerName TEXT,
    EstimatedValue REAL NOT NULL DEFAULT 0,
    ActualValue REAL,
    Stage INTEGER NOT NULL DEFAULT 1,
    Probability INTEGER NOT NULL DEFAULT 10,
    ExpectedCloseDate TEXT,
    ActualCloseDate TEXT,
    AssignedUserId INTEGER NOT NULL,
    AssignedUserName TEXT,
    Description TEXT,
    LostReason TEXT,
    Source TEXT,
    Status INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (AssignedUserId) REFERENCES Users(Id)
);

-- Products
CREATE TABLE IF NOT EXISTS Products (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Code TEXT,
    Name TEXT NOT NULL,
    Description TEXT,
    Category TEXT,
    Unit TEXT NOT NULL DEFAULT 'Adet',
    UnitPrice REAL NOT NULL DEFAULT 0,
    TaxRate REAL NOT NULL DEFAULT 18,
    IsActive INTEGER NOT NULL DEFAULT 1,
    StockQuantity REAL NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0
);

-- Offers
CREATE TABLE IF NOT EXISTS Offers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OfferNumber TEXT NOT NULL UNIQUE,
    CustomerId INTEGER NOT NULL,
    CustomerName TEXT,
    CustomerAddress TEXT,
    OpportunityId INTEGER,
    OfferDate TEXT NOT NULL,
    ValidUntil TEXT NOT NULL,
    Status INTEGER NOT NULL DEFAULT 1,
    SubTotal REAL NOT NULL DEFAULT 0,
    TaxRate REAL NOT NULL DEFAULT 18,
    TaxAmount REAL NOT NULL DEFAULT 0,
    DiscountAmount REAL NOT NULL DEFAULT 0,
    TotalAmount REAL NOT NULL DEFAULT 0,
    Currency TEXT NOT NULL DEFAULT 'TRY',
    Notes TEXT,
    Terms TEXT,
    PreparedByUserId INTEGER NOT NULL,
    PreparedByUserName TEXT,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);

-- OfferItems
CREATE TABLE IF NOT EXISTS OfferItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OfferId INTEGER NOT NULL,
    ProductId INTEGER,
    ProductName TEXT NOT NULL,
    Description TEXT,
    Unit TEXT NOT NULL DEFAULT 'Adet',
    Quantity REAL NOT NULL DEFAULT 1,
    UnitPrice REAL NOT NULL DEFAULT 0,
    DiscountPercent REAL NOT NULL DEFAULT 0,
    TaxRate REAL NOT NULL DEFAULT 18,
    LineTotal REAL NOT NULL DEFAULT 0,
    SortOrder INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (OfferId) REFERENCES Offers(Id)
);

-- Notifications
CREATE TABLE IF NOT EXISTS Notifications (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    Title TEXT NOT NULL,
    Message TEXT NOT NULL,
    NotificationType TEXT NOT NULL DEFAULT 'System',
    IsRead INTEGER NOT NULL DEFAULT 0,
    ReadAt TEXT,
    RelatedEntityId INTEGER,
    RelatedEntityType TEXT,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    UpdatedByUserId INTEGER,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Settings
CREATE TABLE IF NOT EXISTS Settings (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Key TEXT NOT NULL UNIQUE,
    Value TEXT,
    Category TEXT NOT NULL DEFAULT 'General',
    Description TEXT,
    DataType TEXT NOT NULL DEFAULT 'string'
);

-- AuditLogs
CREATE TABLE IF NOT EXISTS AuditLogs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER,
    UserName TEXT,
    Action TEXT NOT NULL,
    EntityType TEXT,
    EntityId INTEGER,
    OldValues TEXT,
    NewValues TEXT,
    IpAddress TEXT,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    Description TEXT
);

-- Indexes
CREATE INDEX IF NOT EXISTS idx_customers_phone ON Customers(Phone);
CREATE INDEX IF NOT EXISTS idx_customers_gsm ON Customers(GSM);
CREATE INDEX IF NOT EXISTS idx_customers_company ON Customers(CompanyName);
CREATE INDEX IF NOT EXISTS idx_calllogs_customer ON CallLogs(CustomerId);
CREATE INDEX IF NOT EXISTS idx_calllogs_starttime ON CallLogs(CallStartTime);
CREATE INDEX IF NOT EXISTS idx_calllogs_caller ON CallLogs(CallerNumber);
CREATE INDEX IF NOT EXISTS idx_tasks_customer ON Tasks(CustomerId);
CREATE INDEX IF NOT EXISTS idx_tasks_assigned ON Tasks(AssignedUserId);
CREATE INDEX IF NOT EXISTS idx_tasks_duedate ON Tasks(DueDate);
CREATE INDEX IF NOT EXISTS idx_opportunities_customer ON Opportunities(CustomerId);
CREATE INDEX IF NOT EXISTS idx_opportunities_stage ON Opportunities(Stage);
CREATE INDEX IF NOT EXISTS idx_offers_customer ON Offers(CustomerId);
CREATE INDEX IF NOT EXISTS idx_notifications_user ON Notifications(UserId);
CREATE INDEX IF NOT EXISTS idx_auditlogs_user ON AuditLogs(UserId);
CREATE INDEX IF NOT EXISTS idx_auditlogs_entity ON AuditLogs(EntityType, EntityId);
";
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }

        private void SeedData(IDbConnection conn)
        {
            // Check if already seeded
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Users";
                var count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count > 0) return;
            }

            // Default admin user (password: Admin123!)
            var seedSql = @"
INSERT INTO Users (Username, PasswordHash, PasswordSalt, FirstName, LastName, Email, RoleId, IsActive)
VALUES ('admin', 'AQAAAAEAACcQAAAAEK9...hash...', 'salt123', 'Sistem', 'Yöneticisi', 'admin@crmpbx.com', 1, 1);

INSERT INTO Settings (Key, Value, Category, Description, DataType) VALUES
('CompanyName', 'Şirket Adı', 'General', 'Şirket adı', 'string'),
('CompanyPhone', '', 'General', 'Şirket telefonu', 'string'),
('CompanyEmail', '', 'General', 'Şirket e-postası', 'string'),
('CompanyAddress', '', 'General', 'Şirket adresi', 'string'),
('TelephonyType', '5', 'Telephony', 'Telefon sistemi tipi', 'int'),
('ComPort', 'COM1', 'Telephony', 'Seri port', 'string'),
('ComBaudRate', '9600', 'Telephony', 'Baud hızı', 'int'),
('SipServer', '', 'Telephony', 'SIP sunucu adresi', 'string'),
('SipPort', '5060', 'Telephony', 'SIP port', 'int'),
('SipUsername', '', 'Telephony', 'SIP kullanıcı adı', 'string'),
('SipPassword', '', 'Telephony', 'SIP şifresi', 'string'),
('AutoBackup', 'true', 'Backup', 'Otomatik yedekleme', 'bool'),
('BackupInterval', '24', 'Backup', 'Yedekleme aralığı (saat)', 'int'),
('SmtpServer', '', 'Email', 'SMTP sunucu', 'string'),
('SmtpPort', '587', 'Email', 'SMTP port', 'int'),
('SmtpUsername', '', 'Email', 'SMTP kullanıcı adı', 'string'),
('SmtpPassword', '', 'Email', 'SMTP şifresi', 'string'),
('DefaultTaxRate', '18', 'Sales', 'Varsayılan KDV oranı', 'int'),
('DefaultCurrency', 'TRY', 'Sales', 'Varsayılan para birimi', 'string'),
('OfferValidDays', '30', 'Sales', 'Teklif geçerlilik süresi (gün)', 'int');

INSERT INTO Products (Code, Name, Category, Unit, UnitPrice, TaxRate) VALUES
('SRV001', 'Danışmanlık Hizmeti', 'Hizmet', 'Saat', 500.00, 18),
('SRV002', 'Teknik Destek', 'Hizmet', 'Saat', 300.00, 18),
('PRD001', 'Örnek Ürün 1', 'Ürün', 'Adet', 1000.00, 18);
";
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = seedSql;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
