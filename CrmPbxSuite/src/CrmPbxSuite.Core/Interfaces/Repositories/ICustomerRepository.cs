using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;

namespace CrmPbxSuite.Core.Interfaces.Repositories
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Customer GetByPhone(string phone);
        Customer GetByGSM(string gsm);
        IEnumerable<Customer> Search(string searchTerm);
        IEnumerable<Customer> GetByAssignedUser(int userId);
        IEnumerable<Customer> GetRecentCustomers(int count);
        Customer GetWithFullDetails(int customerId);
        IEnumerable<Customer> GetByTag(string tag);
    }
}
