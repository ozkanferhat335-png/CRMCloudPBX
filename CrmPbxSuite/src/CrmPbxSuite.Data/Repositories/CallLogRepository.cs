using System;
using System.Collections.Generic;
using Dapper;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Repositories;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Repositories
{
    public class CallLogRepository : GenericRepository<CallLog>, ICallLogRepository
    {
        protected override string TableName => "CallLogs";

        public CallLogRepository(DatabaseContext context) : base(context) { }

        public override int Add(CallLog entity)
        {
            entity.CreatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                var sql = @"INSERT INTO CallLogs 
                    (CustomerId, CallerNumber, DialedNumber, Direction, Status, CallStartTime, CallEndTime,
                     DurationSeconds, UserId, Notes, RecordingPath, IsAnswered, CustomerName, CreatedAt, CreatedByUserId)
                    VALUES 
                    (@CustomerId, @CallerNumber, @DialedNumber, @Direction, @Status, @CallStartTime, @CallEndTime,
                     @DurationSeconds, @UserId, @Notes, @RecordingPath, @IsAnswered, @CustomerName, @CreatedAt, @CreatedByUserId);
                    SELECT last_insert_rowid();";
                return conn.ExecuteScalar<int>(sql, entity);
            }
        }

        public override void Update(CallLog entity)
        {
            entity.UpdatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                conn.Execute(@"UPDATE CallLogs SET
                    CustomerId = @CustomerId, Notes = @Notes, Status = @Status,
                    CallEndTime = @CallEndTime, DurationSeconds = @DurationSeconds,
                    IsAnswered = @IsAnswered, CustomerName = @CustomerName,
                    UpdatedAt = @UpdatedAt, UpdatedByUserId = @UpdatedByUserId
                    WHERE Id = @Id", entity);
            }
        }

        public IEnumerable<CallLog> GetByCustomer(int customerId)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<CallLog>(
                    "SELECT * FROM CallLogs WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY CallStartTime DESC",
                    new { Id = customerId });
            }
        }

        public IEnumerable<CallLog> GetByDateRange(DateTime start, DateTime end)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<CallLog>(@"
                    SELECT * FROM CallLogs 
                    WHERE CallStartTime >= @Start AND CallStartTime <= @End AND IsDeleted = 0
                    ORDER BY CallStartTime DESC",
                    new { Start = start.ToString("yyyy-MM-dd HH:mm:ss"), End = end.ToString("yyyy-MM-dd HH:mm:ss") });
            }
        }

        public IEnumerable<CallLog> GetByUser(int userId)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<CallLog>(
                    "SELECT * FROM CallLogs WHERE UserId = @UserId AND IsDeleted = 0 ORDER BY CallStartTime DESC",
                    new { UserId = userId });
            }
        }

        public IEnumerable<CallLog> GetMissedCalls(DateTime? date = null)
        {
            using (var conn = _context.GetConnection())
            {
                var dateFilter = date.HasValue
                    ? $"AND date(CallStartTime) = '{date.Value:yyyy-MM-dd}'"
                    : "";
                return conn.Query<CallLog>(
                    $"SELECT * FROM CallLogs WHERE Status = {(int)CallStatus.Missed} AND IsDeleted = 0 {dateFilter} ORDER BY CallStartTime DESC");
            }
        }

        public IEnumerable<CallLog> GetRecentCalls(int count)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<CallLog>(
                    $"SELECT * FROM CallLogs WHERE IsDeleted = 0 ORDER BY CallStartTime DESC LIMIT {count}");
            }
        }

        public IEnumerable<CallLog> GetByDirection(CallDirection direction)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<CallLog>(
                    "SELECT * FROM CallLogs WHERE Direction = @Dir AND IsDeleted = 0 ORDER BY CallStartTime DESC",
                    new { Dir = (int)direction });
            }
        }

        public int GetTodayCallCount()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.ExecuteScalar<int>(
                    "SELECT COUNT(*) FROM CallLogs WHERE date(CallStartTime) = date('now','localtime') AND IsDeleted = 0");
            }
        }

        public int GetMissedCallCountToday()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.ExecuteScalar<int>(
                    $"SELECT COUNT(*) FROM CallLogs WHERE Status = {(int)CallStatus.Missed} AND date(CallStartTime) = date('now','localtime') AND IsDeleted = 0");
            }
        }

        public Dictionary<string, int> GetCallStatsByHour(DateTime date)
        {
            using (var conn = _context.GetConnection())
            {
                var rows = conn.Query(
                    "SELECT strftime('%H', CallStartTime) as Hour, COUNT(*) as Count FROM CallLogs WHERE date(CallStartTime) = @Date AND IsDeleted = 0 GROUP BY Hour",
                    new { Date = date.ToString("yyyy-MM-dd") });
                var result = new Dictionary<string, int>();
                foreach (var row in rows)
                    result[row.Hour] = (int)row.Count;
                return result;
            }
        }

        public Dictionary<string, int> GetCallStatsByDay(DateTime startDate, DateTime endDate)
        {
            using (var conn = _context.GetConnection())
            {
                var rows = conn.Query(
                    "SELECT date(CallStartTime) as Day, COUNT(*) as Count FROM CallLogs WHERE date(CallStartTime) BETWEEN @Start AND @End AND IsDeleted = 0 GROUP BY Day ORDER BY Day",
                    new { Start = startDate.ToString("yyyy-MM-dd"), End = endDate.ToString("yyyy-MM-dd") });
                var result = new Dictionary<string, int>();
                foreach (var row in rows)
                    result[row.Day] = (int)row.Count;
                return result;
            }
        }
    }
}
