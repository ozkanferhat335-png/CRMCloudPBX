using System.Collections.Generic;
using Dapper;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Repositories
{
    public class SettingRepository
    {
        private readonly DatabaseContext _context;

        public SettingRepository(DatabaseContext context)
        {
            _context = context;
        }

        public string GetValue(string key, string defaultValue = null)
        {
            using (var conn = _context.GetConnection())
            {
                var val = conn.ExecuteScalar<string>(
                    "SELECT Value FROM Settings WHERE Key = @Key", new { Key = key });
                return val ?? defaultValue;
            }
        }

        public void SetValue(string key, string value)
        {
            using (var conn = _context.GetConnection())
            {
                conn.Execute(@"INSERT OR REPLACE INTO Settings (Key, Value) VALUES (@Key, @Value)",
                    new { Key = key, Value = value });
            }
        }

        public IEnumerable<Setting> GetByCategory(string category)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Setting>(
                    "SELECT * FROM Settings WHERE Category = @Category ORDER BY Key",
                    new { Category = category });
            }
        }

        public IEnumerable<Setting> GetAll()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<Setting>("SELECT * FROM Settings ORDER BY Category, Key");
            }
        }
    }
}
