using System;
using System.Collections.Generic;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.Data.Context;
using CrmPbxSuite.Data.Repositories;

namespace CrmPbxSuite.Business.Helpers
{
    /// <summary>
    /// Basit Dependency Injection / Service Locator implementasyonu.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();
        private static DatabaseContext _dbContext;

        public static void Initialize(string databasePath = null)
        {
            _dbContext = new DatabaseContext(databasePath);

            // Initialize database
            var initializer = new Data.Migrations.DatabaseInitializer(_dbContext);
            initializer.Initialize();

            // Repositories
            var customerRepo = new CustomerRepository(_dbContext);
            var callLogRepo = new CallLogRepository(_dbContext);
            var taskRepo = new TaskRepository(_dbContext);
            var opportunityRepo = new OpportunityRepository(_dbContext);
            var offerRepo = new OfferRepository(_dbContext);
            var userRepo = new UserRepository(_dbContext);
            var settingRepo = new SettingRepository(_dbContext);
            var auditRepo = new AuditLogRepository(_dbContext);

            // Services
            var authService = new Services.AuthService(userRepo, auditRepo);
            var customerService = new Services.CustomerService(customerRepo, auditRepo, authService);
            var callService = new Services.CallService(callLogRepo, customerService, authService);
            var taskService = new Services.TaskService(taskRepo, authService);
            var opportunityService = new Services.OpportunityService(opportunityRepo, authService);
            var offerService = new Services.OfferService(offerRepo, settingRepo, authService);

            // Register
            Register<IAuthService>(authService);
            Register<ICustomerService>(customerService);
            Register<ICallService>(callService);
            Register<ITaskService>(taskService);
            Register<IOpportunityService>(opportunityService);
            Register<IOfferService>(offerService);
            Register<SettingRepository>(settingRepo);
            Register<AuditLogRepository>(auditRepo);
            Register<UserRepository>(userRepo);
            Register<Services.CallService>(callService); // For event subscription
        }

        public static void Register<T>(T service)
        {
            _services[typeof(T)] = service;
        }

        public static T Get<T>()
        {
            if (_services.TryGetValue(typeof(T), out var service))
                return (T)service;
            throw new InvalidOperationException($"Service {typeof(T).Name} not registered.");
        }

        public static DatabaseContext GetDbContext() => _dbContext;
    }
}
