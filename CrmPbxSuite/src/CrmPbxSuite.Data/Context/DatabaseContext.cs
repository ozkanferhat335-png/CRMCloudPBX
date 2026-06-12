using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using CrmPbxSuite.Core.Constants;

namespace CrmPbxSuite.Data.Context
{
    /// <summary>
    /// SQLite veritabanı bağlantı yöneticisi.
    /// </summary>
    public class DatabaseContext : IDisposable
    {
        private readonly string _connectionString;
        private SQLiteConnection _connection;
        private bool _disposed = false;

        public DatabaseContext(string databasePath = null)
        {
            if (string.IsNullOrEmpty(databasePath))
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var appFolder = Path.Combine(appData, AppConstants.AppName);
                Directory.CreateDirectory(appFolder);
                databasePath = Path.Combine(appFolder, AppConstants.DatabaseFileName);
            }

            _connectionString = $"Data Source={databasePath};Version=3;Foreign Keys=True;Journal Mode=WAL;";
        }

        public IDbConnection GetConnection()
        {
            if (_connection == null)
            {
                _connection = new SQLiteConnection(_connectionString);
            }

            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            return _connection;
        }

        public string ConnectionString => _connectionString;

        public void Dispose()
        {
            if (!_disposed)
            {
                _connection?.Close();
                _connection?.Dispose();
                _disposed = true;
            }
        }
    }
}
