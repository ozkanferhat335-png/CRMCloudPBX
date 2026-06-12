using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Interfaces.Services
{
    public interface ICallService
    {
        int LogCall(CallLog callLog);
        void UpdateCall(CallLog callLog);
        CallLog GetById(int id);
        IEnumerable<CallLog> GetByCustomer(int customerId);
        IEnumerable<CallLog> GetRecentCalls(int count = 20);
        IEnumerable<CallLog> GetMissedCalls();
        IEnumerable<CallLog> GetByDateRange(DateTime start, DateTime end);
        int GetTodayCallCount();
        int GetMissedCallCountToday();
        Dictionary<string, int> GetCallStatsByDay(DateTime startDate, DateTime endDate);
        void HandleIncomingCall(string callerNumber);
    }
}
