using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Interfaces.Services
{
    public interface ITaskService
    {
        int Create(Task task);
        void Update(Task task);
        void Delete(int id);
        Task GetById(int id);
        IEnumerable<Task> GetByCustomer(int customerId);
        IEnumerable<Task> GetByUser(int userId);
        IEnumerable<Task> GetTodayTasks(int? userId = null);
        IEnumerable<Task> GetOverdueTasks();
        IEnumerable<Task> GetUpcomingTasks(int days = 7, int? userId = null);
        void Complete(int taskId);
        void Cancel(int taskId);
        int GetPendingCount(int? userId = null);
        IEnumerable<Task> GetPendingReminders();
        void MarkReminderSent(int taskId);
    }
}
