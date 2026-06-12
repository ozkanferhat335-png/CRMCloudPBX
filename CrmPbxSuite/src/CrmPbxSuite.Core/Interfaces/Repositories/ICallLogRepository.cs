using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Interfaces.Repositories
{
    public interface ICallLogRepository : IRepository<CallLog>
    {
        IEnumerable<CallLog> GetByCustomer(int customerId);
        IEnumerable<CallLog> GetByDateRange(DateTime start, DateTime end);
        IEnumerable<CallLog> GetByUser(int userId);
        IEnumerable<CallLog> GetMissedCalls(DateTime? date = null);
        IEnumerable<CallLog> GetRecentCalls(int count);
        IEnumerable<CallLog> GetByDirection(CallDirection direction);
        int GetTodayCallCount();
        int GetMissedCallCountToday();
        Dictionary<string, int> GetCallStatsByHour(DateTime date);
        Dictionary<string, int> GetCallStatsByDay(DateTime startDate, DateTime endDate);
    }
}
