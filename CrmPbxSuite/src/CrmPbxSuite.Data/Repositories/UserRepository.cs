using System;
using System.Collections.Generic;
using Dapper;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Repositories
{
    public class UserRepository : GenericRepository<User>
    {
        protected override string TableName => "Users";

        public UserRepository(DatabaseContext context) : base(context) { }

        public override int Add(User entity)
        {
            entity.CreatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                var sql = @"INSERT INTO Users 
                    (Username, PasswordHash, PasswordSalt, FirstName, LastName, Email, Phone,
                     RoleId, IsActive, CreatedAt, CreatedByUserId)
                    VALUES 
                    (@Username, @PasswordHash, @PasswordSalt, @FirstName, @LastName, @Email, @Phone,
                     @RoleId, @IsActive, @CreatedAt, @CreatedByUserId);
                    SELECT last_insert_rowid();";
                return conn.ExecuteScalar<int>(sql, entity);
            }
        }

        public override void Update(User entity)
        {
            entity.UpdatedAt = DateTime.Now;
            using (var conn = _context.GetConnection())
            {
                conn.Execute(@"UPDATE Users SET
                    FirstName = @FirstName, LastName = @LastName, Email = @Email, Phone = @Phone,
                    RoleId = @RoleId, IsActive = @IsActive, ProfileImagePath = @ProfileImagePath,
                    UpdatedAt = @UpdatedAt, UpdatedByUserId = @UpdatedByUserId
                    WHERE Id = @Id", entity);
            }
        }

        public User GetByUsername(string username)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.QueryFirstOrDefault<User>(
                    "SELECT * FROM Users WHERE Username = @Username AND IsDeleted = 0",
                    new { Username = username });
            }
        }

        public void UpdatePassword(int userId, string hash, string salt)
        {
            using (var conn = _context.GetConnection())
            {
                conn.Execute(
                    "UPDATE Users SET PasswordHash = @Hash, PasswordSalt = @Salt, UpdatedAt = @Now WHERE Id = @Id",
                    new { Hash = hash, Salt = salt, Now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Id = userId });
            }
        }

        public void UpdateLastLogin(int userId)
        {
            using (var conn = _context.GetConnection())
            {
                conn.Execute(
                    "UPDATE Users SET LastLoginAt = @Now WHERE Id = @Id",
                    new { Now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Id = userId });
            }
        }

        public IEnumerable<User> GetActiveUsers()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<User>(
                    "SELECT * FROM Users WHERE IsActive = 1 AND IsDeleted = 0 ORDER BY FirstName");
            }
        }
    }
}
