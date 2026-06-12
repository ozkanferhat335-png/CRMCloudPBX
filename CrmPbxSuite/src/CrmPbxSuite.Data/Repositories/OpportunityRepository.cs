using System;
using System.Collections.Generic;
using Dapper;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Repositories;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Repositories
{
    public class OpportunityRepository : GenericRepository<Opportunity>, IOpportunityRepository
    {
        protected override string TableName => "Opportunities";

        public OpportunityRepository(DatabaseContext context) : base(context) { }

        public override int Add(Opportunity entity)
        {
            entity.CreatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                var sql = @"INSERT INTO Opportunities 
                    (Title, CustomerId, CustomerName, EstimatedValue, ActualValue, Stage, Probability,
                     ExpectedCloseDate, ActualCloseDate, AssignedUserId, AssignedUserName, Description,
                     LostReason, Source, Status, CreatedAt, CreatedByUserId)
                    VALUES 
                    (@Title, @CustomerId, @CustomerName, @EstimatedValue, @ActualValue, @Stage, @Probability,
                     @ExpectedCloseDate, @ActualCloseDate, @AssignedUserId, @AssignedUserName, @Description,
                     @LostReason, @Source, @Status, @CreatedAt, @CreatedByUserId);
                    SELECT last_insert_rowid();";
                return conn.ExecuteScalar<int>(sql, entity);
            }
        }

        public override void Update(Opportunity entity)
        {
            entity.UpdatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                conn.Execute(@"UPDATE Opportunities SET
                    Title = @Title, CustomerId = @CustomerId, CustomerName = @CustomerName,
                    EstimatedValue = @EstimatedValue, ActualValue = @ActualValue, Stage = @Stage,
                    Probability = @Probability, ExpectedCloseDate = @ExpectedCloseDate,
                    ActualCloseDate = @ActualCloseDate, AssignedUserId = @AssignedUserId,
                    AssignedUserName = @AssignedUserName, Description = @Description,
                    LostReason = @LostReason, Source = @Source, Status = @Status,
                    UpdatedAt = @UpdatedAt, UpdatedByUserId = @UpdatedByUserId
                    WHERE Id = @Id", entity);
            }
        }

        public IEnumerable<Opportunity> GetByCustomer(int customerId)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Opportunity>(
                    "SELECT * FROM Opportunities WHERE CustomerId = @Id AND IsDeleted = 0 ORDER BY CreatedAt DESC",
                    new { Id = customerId });
            }
        }

        public IEnumerable<Opportunity> GetByStage(OpportunityStage stage)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Opportunity>(
                    "SELECT * FROM Opportunities WHERE Stage = @Stage AND IsDeleted = 0 ORDER BY EstimatedValue DESC",
                    new { Stage = (int)stage });
            }
        }

        public IEnumerable<Opportunity> GetByAssignedUser(int userId)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Opportunity>(
                    "SELECT * FROM Opportunities WHERE AssignedUserId = @UserId AND IsDeleted = 0 ORDER BY CreatedAt DESC",
                    new { UserId = userId });
            }
        }

        public IEnumerable<Opportunity> GetActiveOpportunities()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Opportunity>(
                    "SELECT * FROM Opportunities WHERE Status = 1 AND IsDeleted = 0 ORDER BY Stage, EstimatedValue DESC");
            }
        }

        public decimal GetTotalPipelineValue()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.ExecuteScalar<decimal>(
                    "SELECT COALESCE(SUM(EstimatedValue), 0) FROM Opportunities WHERE Status = 1 AND IsDeleted = 0");
            }
        }

        public Dictionary<string, decimal> GetPipelineByStage()
        {
            using (var conn = _context.GetConnection())
            {
                var rows = conn.Query(
                    "SELECT Stage, SUM(EstimatedValue) as Total FROM Opportunities WHERE Status = 1 AND IsDeleted = 0 GROUP BY Stage");
                var result = new Dictionary<string, decimal>();
                foreach (var row in rows)
                {
                    var stageName = ((OpportunityStage)(int)row.Stage).ToString();
                    result[stageName] = (decimal)row.Total;
                }
                return result;
            }
        }

        public int GetActiveOpportunityCount()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.ExecuteScalar<int>(
                    "SELECT COUNT(*) FROM Opportunities WHERE Status = 1 AND IsDeleted = 0");
            }
        }
    }
}
