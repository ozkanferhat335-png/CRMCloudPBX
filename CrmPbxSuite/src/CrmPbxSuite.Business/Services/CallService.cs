using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.Data.Repositories;

namespace CrmPbxSuite.Business.Services
{
    public class CallService : ICallService
    {
        private readonly CallLogRepository _callLogRepository;
        private readonly ICustomerService _customerService;
        private readonly IAuthService _authService;

        // Event fired when an incoming call is detected
        public event EventHandler<IncomingCallEventArgs> IncomingCallDetected;

        public CallService(CallLogRepository callLogRepository,
            ICustomerService customerService, IAuthService authService)
        {
            _callLogRepository = callLogRepository;
            _customerService = customerService;
            _authService = authService;
        }

        public int LogCall(CallLog callLog)
        {
            var currentUser = _authService.GetCurrentUser();
            callLog.UserId = callLog.UserId ?? currentUser?.Id;
            callLog.CreatedByUserId = currentUser?.Id;
            return _callLogRepository.Add(callLog);
        }

        public void UpdateCall(CallLog callLog)
        {
            callLog.UpdatedByUserId = _authService.GetCurrentUser()?.Id;
            _callLogRepository.Update(callLog);
        }

        public CallLog GetById(int id) => _callLogRepository.GetById(id);

        public IEnumerable<CallLog> GetByCustomer(int customerId) =>
            _callLogRepository.GetByCustomer(customerId);

        public IEnumerable<CallLog> GetRecentCalls(int count = 20) =>
            _callLogRepository.GetRecentCalls(count);

        public IEnumerable<CallLog> GetMissedCalls() =>
            _callLogRepository.GetMissedCalls();

        public IEnumerable<CallLog> GetByDateRange(DateTime start, DateTime end) =>
            _callLogRepository.GetByDateRange(start, end);

        public int GetTodayCallCount() => _callLogRepository.GetTodayCallCount();

        public int GetMissedCallCountToday() => _callLogRepository.GetMissedCallCountToday();

        public Dictionary<string, int> GetCallStatsByDay(DateTime startDate, DateTime endDate) =>
            _callLogRepository.GetCallStatsByDay(startDate, endDate);

        public void HandleIncomingCall(string callerNumber)
        {
            // Normalize phone number
            var normalized = NormalizePhoneNumber(callerNumber);

            // Look up customer
            var customer = _customerService.GetByPhone(normalized);

            // Log the call
            var callLog = new CallLog
            {
                CallerNumber = callerNumber,
                Direction = CallDirection.Inbound,
                Status = CallStatus.Missed, // Will be updated when answered
                CallStartTime = DateTime.Now,
                IsAnswered = false,
                CustomerId = customer?.Id,
                CustomerName = customer?.DisplayName
            };
            var callId = LogCall(callLog);

            // Fire event for UI
            IncomingCallDetected?.Invoke(this, new IncomingCallEventArgs
            {
                CallerNumber = callerNumber,
                Customer = customer,
                CallLogId = callId
            });
        }

        private string NormalizePhoneNumber(string phone)
        {
            if (string.IsNullOrEmpty(phone)) return phone;
            // Remove spaces, dashes, parentheses
            var normalized = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            // Handle Turkish numbers
            if (normalized.StartsWith("+90")) normalized = normalized.Substring(3);
            if (normalized.StartsWith("90") && normalized.Length == 12) normalized = normalized.Substring(2);
            return normalized;
        }
    }

    public class IncomingCallEventArgs : EventArgs
    {
        public string CallerNumber { get; set; }
        public Customer Customer { get; set; }
        public int CallLogId { get; set; }
    }
}
