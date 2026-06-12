using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.Data.Repositories;

namespace CrmPbxSuite.Business.Services
{
    public class TaskService : ITaskService
    {
        private readonly TaskRepository _taskRepository;
        private readonly IAuthService _authService;

        public TaskService(TaskRepository taskRepository, IAuthService authService)
        {
            _taskRepository = taskRepository;
            _authService = authService;
        }

        public int Create(Core.Entities.Task task)
        {
            var currentUser = _authService.GetCurrentUser();
            task.CreatedByUserId = currentUser?.Id;
            if (task.AssignedUserId == 0)
                task.AssignedUserId = currentUser?.Id ?? 1;
            return _taskRepository.Add(task);
        }

        public void Update(Core.Entities.Task task)
        {
            task.UpdatedByUserId = _authService.GetCurrentUser()?.Id;
            _taskRepository.Update(task);
        }

        public void Delete(int id) => _taskRepository.SoftDelete(id);

        public Core.Entities.Task GetById(int id) => _taskRepository.GetById(id);

        public IEnumerable<Core.Entities.Task> GetByCustomer(int customerId) =>
            _taskRepository.GetByCustomer(customerId);

        public IEnumerable<Core.Entities.Task> GetByUser(int userId) =>
            _taskRepository.GetByAssignedUser(userId);

        public IEnumerable<Core.Entities.Task> GetTodayTasks(int? userId = null) =>
            _taskRepository.GetTodayTasks(userId);

        public IEnumerable<Core.Entities.Task> GetOverdueTasks() =>
            _taskRepository.GetOverdueTasks();

        public IEnumerable<Core.Entities.Task> GetUpcomingTasks(int days = 7, int? userId = null) =>
            _taskRepository.GetUpcomingTasks(days, userId);

        public void Complete(int taskId)
        {
            var task = _taskRepository.GetById(taskId);
            if (task == null) return;
            task.Status = TaskStatus.Completed;
            task.CompletedAt = DateTime.Now;
            task.UpdatedByUserId = _authService.GetCurrentUser()?.Id;
            _taskRepository.Update(task);
        }

        public void Cancel(int taskId)
        {
            var task = _taskRepository.GetById(taskId);
            if (task == null) return;
            task.Status = TaskStatus.Cancelled;
            task.UpdatedByUserId = _authService.GetCurrentUser()?.Id;
            _taskRepository.Update(task);
        }

        public int GetPendingCount(int? userId = null) =>
            _taskRepository.GetPendingTaskCount(userId);

        public IEnumerable<Core.Entities.Task> GetPendingReminders() =>
            _taskRepository.GetPendingReminders();

        public void MarkReminderSent(int taskId)
        {
            var task = _taskRepository.GetById(taskId);
            if (task == null) return;
            task.ReminderSent = true;
            _taskRepository.Update(task);
        }
    }
}
