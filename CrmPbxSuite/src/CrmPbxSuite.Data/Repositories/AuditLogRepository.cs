using System;
using System.Collections.Generic;
using Dapper;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Repositories
{
    public class AuditLogRepository
    {
        private readonly DatabaseContext _context;

        public AuditLogRepository(DatabaseContext context)
        {
            _context = context;
        }

        public void Log(AuditLog entry)
        {
            entry.CreatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                conn.Execute(@"INSERT INTO AuditLogs 
                    (UserId, UserName, Action, EntityType, EntityId, OldValues, NewValues, IpAddress, CreatedAt, Description)
                    VALUES 
                    (@UserId, @UserName, @Action, @EntityType, @EntityId, @OldValues, @NewValues, @IpAddress, @CreatedAt, @Description)",
                    entry);
            }
        }

        public IEnumerable<AuditLog> GetByEntity(string entityType, int entityId)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<AuditLog>(
                    "SELECT * FROM AuditLogs WHERE EntityType = @Type AND EntityId = @Id ORDER BY CreatedAt DESC",
                    new { Type = entityType, Id = entityId });
            }
        }

        public IEnumerable<AuditLog> GetByUser(int userId, int limit = 100)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<AuditLog>(
                    $"SELECT * FROM AuditLogs WHERE UserId = @UserId ORDER BY CreatedAt DESC LIMIT {limit}",
                    new { UserId = userId });
            }
        }

        public IEnumerable<AuditLog> GetRecent(int limit = 200)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<AuditLog>(
                    $"SELECT * FROM AuditLogs ORDER BY CreatedAt DESC LIMIT {limit}");
            }
        }
    }
}
