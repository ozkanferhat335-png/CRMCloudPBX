using System;
using System.Collections.Generic;
using Dapper;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Interfaces.Repositories;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        protected override string TableName => "Customers";

        public CustomerRepository(DatabaseContext context) : base(context) { }

        public override int Add(Customer entity)
        {
            entity.CreatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                var sql = @"INSERT INTO Customers 
                    (FirstName, LastName, CompanyName, Phone, GSM, Email, TaxNumber, TaxOffice, 
                     Description, CustomerType, Status, Tags, AssignedUserId, LastContactDate, Source,
                     CreatedAt, CreatedByUserId)
                    VALUES 
                    (@FirstName, @LastName, @CompanyName, @Phone, @GSM, @Email, @TaxNumber, @TaxOffice,
                     @Description, @CustomerType, @Status, @Tags, @AssignedUserId, @LastContactDate, @Source,
                     @CreatedAt, @CreatedByUserId);
                    SELECT last_insert_rowid();";
                return conn.ExecuteScalar<int>(sql, entity);
            }
        }

        public override void Update(Customer entity)
        {
            entity.UpdatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                var sql = @"UPDATE Customers SET
                    FirstName = @FirstName, LastName = @LastName, CompanyName = @CompanyName,
                    Phone = @Phone, GSM = @GSM, Email = @Email, TaxNumber = @TaxNumber,
                    TaxOffice = @TaxOffice, Description = @Description, CustomerType = @CustomerType,
                    Status = @Status, Tags = @Tags, AssignedUserId = @AssignedUserId,
                    LastContactDate = @LastContactDate, Source = @Source,
                    UpdatedAt = @UpdatedAt, UpdatedByUserId = @UpdatedByUserId
                    WHERE Id = @Id";
                conn.Execute(sql, entity);
            }
        }

        public Customer GetByPhone(string phone)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.QueryFirstOrDefault<Customer>(
                    "SELECT * FROM Customers WHERE (Phone = @Phone OR GSM = @Phone) AND IsDeleted = 0",
                    new { Phone = phone });
            }
        }

        public Customer GetByGSM(string gsm)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.QueryFirstOrDefault<Customer>(
                    "SELECT * FROM Customers WHERE GSM = @GSM AND IsDeleted = 0",
                    new { GSM = gsm });
            }
        }

        public IEnumerable<Customer> Search(string searchTerm)
        {
            using (var conn = _context.GetConnection())
            {
                var term = $"%{searchTerm}%";
                return conn.Query<Customer>(@"
                    SELECT * FROM Customers 
                    WHERE IsDeleted = 0 AND (
                        FirstName LIKE @Term OR LastName LIKE @Term OR
                        CompanyName LIKE @Term OR Phone LIKE @Term OR
                        GSM LIKE @Term OR Email LIKE @Term OR
                        TaxNumber LIKE @Term
                    )
                    ORDER BY CompanyName, LastName, FirstName
                    LIMIT 100", new { Term = term });
            }
        }

        public IEnumerable<Customer> GetByAssignedUser(int userId)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Customer>(
                    "SELECT * FROM Customers WHERE AssignedUserId = @UserId AND IsDeleted = 0 ORDER BY LastName",
                    new { UserId = userId });
            }
        }

        public IEnumerable<Customer> GetRecentCustomers(int count)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Customer>(
                    $"SELECT * FROM Customers WHERE IsDeleted = 0 ORDER BY CreatedAt DESC LIMIT {count}");
            }
        }

        public Customer GetWithFullDetails(int customerId)
        {
            using (var conn = _context.GetConnection())
            {
                var customer = conn.QueryFirstOrDefault<Customer>(
                    "SELECT * FROM Customers WHERE Id = @Id AND IsDeleted = 0", new { Id = customerId });

                if (customer != null)
                {
                    customer.Addresses = (System.Collections.Generic.List<Address>)conn.Query<Address>(
                        "SELECT * FROM Addresses WHERE CustomerId = @Id AND IsDeleted = 0", new { Id = customerId });
                    customer.Notes = (System.Collections.Generic.List<CustomerNote>)conn.Query<CustomerNote>(
                        "SELECT * FROM CustomerNotes WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY IsPinned DESC, CreatedAt DESC", new { Id = customerId });
                    customer.CallLogs = (System.Collections.Generic.List<CallLog>)conn.Query<CallLog>(
                        "SELECT * FROM CallLogs WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY CallStartTime DESC LIMIT 20", new { Id = customerId });
                    customer.Tasks = (System.Collections.Generic.List<Core.Entities.Task>)conn.Query<Core.Entities.Task>(
                        "SELECT * FROM Tasks WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY DueDate", new { Id = customerId });
                    customer.Opportunities = (System.Collections.Generic.List<Opportunity>)conn.Query<Opportunity>(
                        "SELECT * FROM Opportunities WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY CreatedAt DESC", new { Id = customerId });
                    customer.Offers = (System.Collections.Generic.List<Offer>)conn.Query<Offer>(
                        "SELECT * FROM Offers WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY OfferDate DESC", new { Id = customerId });
                }

                return customer;
            }
        }

        public IEnumerable<Customer> GetByTag(string tag)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Customer>(
                    "SELECT * FROM Customers WHERE Tags LIKE @Tag AND IsDeleted = 0",
                    new { Tag = $"%{tag}%" });
            }
        }
    }
}
