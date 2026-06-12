using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;

namespace CrmPbxSuite.Core.Interfaces.Services
{
    public interface ICustomerService
    {
        Customer GetById(int id);
        Customer GetByPhone(string phone);
        Customer GetWithFullDetails(int customerId);
        IEnumerable<Customer> Search(string searchTerm);
        IEnumerable<Customer> GetAll();
        IEnumerable<Customer> GetRecentCustomers(int count = 10);
        int Create(Customer customer);
        void Update(Customer customer);
        void Delete(int id);
        void AddNote(CustomerNote note);
        void UpdateNote(CustomerNote note);
        void DeleteNote(int noteId);
        IEnumerable<CustomerNote> GetNotes(int customerId);
        void AddAddress(Address address);
        void UpdateAddress(Address address);
        IEnumerable<Address> GetAddresses(int customerId);
    }
}
