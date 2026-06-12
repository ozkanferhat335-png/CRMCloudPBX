using System;
using System.Collections.Generic;
using Dapper;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Repositories;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Repositories
{
    public class TaskRepository : GenericRepository<Core.Entities.Task>, ITaskRepository
    {
        protected override string TableName => "Tasks";

        public TaskRepository(DatabaseContext context) : base(context) { }

        public override int Add(Core.Entities.Task entity)
        {
            entity.CreatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                var sql = @"INSERT INTO Tasks 
                    (Title, Description, CustomerId, CustomerName, AssignedUserId, AssignedUserName,
                     Priority, Status, DueDate, TaskType, ReminderEnabled, ReminderAt, 
                     RelatedCallLogId, RelatedOpportunityId, CreatedAt, CreatedByUserId)
                    VALUES 
                    (@Title, @Description, @CustomerId, @CustomerName, @AssignedUserId, @AssignedUserName,
                     @Priority, @Status, @DueDate, @TaskType, @ReminderEnabled, @ReminderAt,
                     @RelatedCallLogId, @RelatedOpportunityId, @CreatedAt, @CreatedByUserId);
                    SELECT last_insert_rowid();";
                return conn.ExecuteScalar<int>(sql, entity);
            }
        }

        public override void Update(Core.Entities.Task entity)
        {
            entity.UpdatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                conn.Execute(@"UPDATE Tasks SET
                    Title = @Title, Description = @Description, CustomerId = @CustomerId,
                    CustomerName = @CustomerName, AssignedUserId = @AssignedUserId,
                    AssignedUserName = @AssignedUserName, Priority = @Priority, Status = @Status,
                    DueDate = @DueDate, CompletedAt = @CompletedAt, TaskType = @TaskType,
                    ReminderEnabled = @ReminderEnabled, ReminderAt = @ReminderAt,
                    ReminderSent = @ReminderSent, UpdatedAt = @UpdatedAt, UpdatedByUserId = @UpdatedByUserId
                    WHERE Id = @Id", entity);
            }
        }

        public IEnumerable<Core.Entities.Task> GetByCustomer(int customerId)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Core.Entities.Task>(
                    "SELECT * FROM Tasks WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY DueDate",
                    new { Id = customerId });
            }
        }

        public IEnumerable<Core.Entities.Task> GetByAssignedUser(int userId)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Core.Entities.Task>(
                    "SELECT * FROM Tasks WHERE AssignedUserId = @UserId AND IsDeleted = 0 ORDER BY DueDate",
                    new { UserId = userId });
            }
        }

        public IEnumerable<Core.Entities.Task> GetByStatus(TaskStatus status)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Core.Entities.Task>(
                    "SELECT * FROM Tasks WHERE Status = @Status AND IsDeleted = 0 ORDER BY DueDate",
                    new { Status = (int)status });
            }
        }

        public IEnumerable<Core.Entities.Task> GetOverdueTasks()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Core.Entities.Task>(@"
                    SELECT * FROM Tasks 
                    WHERE DueDate < datetime('now','localtime') 
                    AND Status NOT IN (3, 4) AND IsDeleted = 0 
                    ORDER BY DueDate");
            }
        }

        public IEnumerable<Core.Entities.Task> GetTodayTasks(int? userId = null)
        {
            using (var conn = _context.GetConnection())
            {
                var userFilter = userId.HasValue ? $"AND AssignedUserId = {userId.Value}" : "";
                return conn.Query<Core.Entities.Task>(
                    $"SELECT * FROM Tasks WHERE date(DueDate) = date('now','localtime') AND IsDeleted = 0 {userFilter} ORDER BY Priority DESC, DueDate");
            }
        }

        public IEnumerable<Core.Entities.Task> GetUpcomingTasks(int days, int? userId = null)
        {
            using (var conn = _context.GetConnection())
            {
                var userFilter = userId.HasValue ? $"AND AssignedUserId = {userId.Value}" : "";
                return conn.Query<Core.Entities.Task>(
                    $"SELECT * FROM Tasks WHERE DueDate BETWEEN datetime('now','localtime') AND datetime('now','+{days} days','localtime') AND Status NOT IN (3,4) AND IsDeleted = 0 {userFilter} ORDER BY DueDate");
            }
        }

        public IEnumerable<Core.Entities.Task> GetPendingReminders()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Core.Entities.Task>(@"
                    SELECT * FROM Tasks 
                    WHERE ReminderEnabled = 1 AND ReminderSent = 0 
                    AND ReminderAt <= datetime('now','localtime')
                    AND Status NOT IN (3, 4) AND IsDeleted = 0");
            }
        }

        public int GetPendingTaskCount(int? userId = null)
        {
            using (var conn = _context.GetConnection())
            {
                var userFilter = userId.HasValue ? $"AND AssignedUserId = {userId.Value}" : "";
                return conn.ExecuteScalar<int>(
                    $"SELECT COUNT(*) FROM Tasks WHERE Status IN (1, 2) AND IsDeleted = 0 {userFilter}");
            }
        }
    }
}
