using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Interfaces.Repositories
{
    public interface ITaskRepository : IRepository<Task>
    {
        IEnumerable<Task> GetByCustomer(int customerId);
        IEnumerable<Task> GetByAssignedUser(int userId);
        IEnumerable<Task> GetByStatus(TaskStatus status);
        IEnumerable<Task> GetOverdueTasks();
        IEnumerable<Task> GetTodayTasks(int? userId = null);
        IEnumerable<Task> GetUpcomingTasks(int days, int? userId = null);
        IEnumerable<Task> GetPendingReminders();
        int GetPendingTaskCount(int? userId = null);
    }
}
