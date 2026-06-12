using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.Data.Repositories;

namespace CrmPbxSuite.Business.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly CustomerRepository _customerRepository;
        private readonly AuditLogRepository _auditLogRepository;
        private readonly IAuthService _authService;

        public CustomerService(CustomerRepository customerRepository,
            AuditLogRepository auditLogRepository, IAuthService authService)
        {
            _customerRepository = customerRepository;
            _auditLogRepository = auditLogRepository;
            _authService = authService;
        }

        public Customer GetById(int id) => _customerRepository.GetById(id);

        public Customer GetByPhone(string phone) => _customerRepository.GetByPhone(phone);

        public Customer GetWithFullDetails(int customerId) =>
            _customerRepository.GetWithFullDetails(customerId);

        public IEnumerable<Customer> Search(string searchTerm) =>
            _customerRepository.Search(searchTerm);

        public IEnumerable<Customer> GetAll() => _customerRepository.GetAll();

        public IEnumerable<Customer> GetRecentCustomers(int count = 10) =>
            _customerRepository.GetRecentCustomers(count);

        public int Create(Customer customer)
        {
            var currentUser = _authService.GetCurrentUser();
            customer.CreatedByUserId = currentUser?.Id;
            var id = _customerRepository.Add(customer);

            _auditLogRepository.Log(new AuditLog
            {
                UserId = currentUser?.Id,
                UserName = currentUser?.FullName,
                Action = "CREATE",
                EntityType = "Customer",
                EntityId = id,
                Description = $"Yeni müşteri oluşturuldu: {customer.FullName}"
            });

            return id;
        }

        public void Update(Customer customer)
        {
            var currentUser = _authService.GetCurrentUser();
            customer.UpdatedByUserId = currentUser?.Id;
            _customerRepository.Update(customer);

            _auditLogRepository.Log(new AuditLog
            {
                UserId = currentUser?.Id,
                UserName = currentUser?.FullName,
                Action = "UPDATE",
                EntityType = "Customer",
                EntityId = customer.Id,
                Description = $"Müşteri güncellendi: {customer.FullName}"
            });
        }

        public void Delete(int id)
        {
            var currentUser = _authService.GetCurrentUser();
            _customerRepository.SoftDelete(id);

            _auditLogRepository.Log(new AuditLog
            {
                UserId = currentUser?.Id,
                UserName = currentUser?.FullName,
                Action = "DELETE",
                EntityType = "Customer",
                EntityId = id,
                Description = $"Müşteri silindi. ID: {id}"
            });
        }

        public void AddNote(CustomerNote note)
        {
            var currentUser = _authService.GetCurrentUser();
            note.UserId = currentUser?.Id ?? 0;
            note.UserFullName = currentUser?.FullName;
            note.CreatedAt = DateTime.Now;
            note.CreatedByUserId = currentUser?.Id;

            // Use a simple inline repository for notes
            using (var ctx = new Data.Context.DatabaseContext())
            {
                var conn = ctx.GetConnection();
                conn.Execute(@"INSERT INTO CustomerNotes 
                    (CustomerId, NoteText, NoteType, IsPinned, UserId, UserFullName, CreatedAt, CreatedByUserId)
                    VALUES (@CustomerId, @NoteText, @NoteType, @IsPinned, @UserId, @UserFullName, @CreatedAt, @CreatedByUserId)",
                    note);
            }
        }

        public void UpdateNote(CustomerNote note)
        {
            using (var ctx = new Data.Context.DatabaseContext())
            {
                var conn = ctx.GetConnection();
                conn.Execute(@"UPDATE CustomerNotes SET NoteText = @NoteText, NoteType = @NoteType, 
                    IsPinned = @IsPinned, UpdatedAt = @UpdatedAt WHERE Id = @Id",
                    new { note.NoteText, note.NoteType, note.IsPinned, UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), note.Id });
            }
        }

        public void DeleteNote(int noteId)
        {
            using (var ctx = new Data.Context.DatabaseContext())
            {
                var conn = ctx.GetConnection();
                conn.Execute("UPDATE CustomerNotes SET IsDeleted = 1 WHERE Id = @Id", new { Id = noteId });
            }
        }

        public IEnumerable<CustomerNote> GetNotes(int customerId)
        {
            using (var ctx = new Data.Context.DatabaseContext())
            {
                var conn = ctx.GetConnection();
                return conn.Query<CustomerNote>(
                    "SELECT * FROM CustomerNotes WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY IsPinned DESC, CreatedAt DESC",
                    new { Id = customerId });
            }
        }

        public void AddAddress(Address address)
        {
            using (var ctx = new Data.Context.DatabaseContext())
            {
                var conn = ctx.GetConnection();
                conn.Execute(@"INSERT INTO Addresses 
                    (CustomerId, AddressType, Street, District, City, Province, PostalCode, Country, IsPrimary, CreatedAt)
                    VALUES (@CustomerId, @AddressType, @Street, @District, @City, @Province, @PostalCode, @Country, @IsPrimary, @CreatedAt)",
                    new { address.CustomerId, address.AddressType, address.Street, address.District, address.City, address.Province, address.PostalCode, address.Country, address.IsPrimary, CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
            }
        }

        public void UpdateAddress(Address address)
        {
            using (var ctx = new Data.Context.DatabaseContext())
            {
                var conn = ctx.GetConnection();
                conn.Execute(@"UPDATE Addresses SET AddressType = @AddressType, Street = @Street, 
                    District = @District, City = @City, Province = @Province, PostalCode = @PostalCode, 
                    Country = @Country, IsPrimary = @IsPrimary, UpdatedAt = @UpdatedAt WHERE Id = @Id",
                    new { address.AddressType, address.Street, address.District, address.City, address.Province, address.PostalCode, address.Country, address.IsPrimary, UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), address.Id });
            }
        }

        public IEnumerable<Address> GetAddresses(int customerId)
        {
            using (var ctx = new Data.Context.DatabaseContext())
            {
                var conn = ctx.GetConnection();
                return conn.Query<Address>(
                    "SELECT * FROM Addresses WHERE CustomerId = @Id AND IsDeleted = 0",
                    new { Id = customerId });
            }
        }
    }
}
