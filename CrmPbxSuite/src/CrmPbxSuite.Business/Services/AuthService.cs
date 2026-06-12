using System;
using System.Security.Cryptography;
using System.Text;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.Data.Repositories;

namespace CrmPbxSuite.Business.Services
{
    /// <summary>
    /// Kimlik doğrulama ve yetkilendirme servisi.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly UserRepository _userRepository;
        private readonly AuditLogRepository _auditLogRepository;
        private User _currentUser;

        public AuthService(UserRepository userRepository, AuditLogRepository auditLogRepository)
        {
            _userRepository = userRepository;
            _auditLogRepository = auditLogRepository;
        }

        public bool IsAuthenticated => _currentUser != null;

        public User Login(string username, string password)
        {
            var user = _userRepository.GetByUsername(username);
            if (user == null || !user.IsActive)
                throw new UnauthorizedAccessException("Kullanıcı adı veya şifre hatalı.");

            if (!VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedAccessException("Kullanıcı adı veya şifre hatalı.");

            _currentUser = user;
            _userRepository.UpdateLastLogin(user.Id);

            _auditLogRepository.Log(new AuditLog
            {
                UserId = user.Id,
                UserName = user.FullName,
                Action = "LOGIN",
                Description = $"{user.Username} sisteme giriş yaptı."
            });

            return user;
        }

        public void Logout()
        {
            if (_currentUser != null)
            {
                _auditLogRepository.Log(new AuditLog
                {
                    UserId = _currentUser.Id,
                    UserName = _currentUser.FullName,
                    Action = "LOGOUT",
                    Description = $"{_currentUser.Username} sistemden çıkış yaptı."
                });
            }
            _currentUser = null;
        }

        public User GetCurrentUser() => _currentUser;

        public bool HasPermission(string permission)
        {
            if (_currentUser == null) return false;
            if (_currentUser.Role == UserRole.Admin) return true;

            // Role-based permission matrix
            switch (_currentUser.Role)
            {
                case UserRole.Manager:
                    return true; // Managers have all permissions except user management
                case UserRole.Operator:
                    return permission == Core.Constants.AppConstants.Permissions.ViewCustomers ||
                           permission == Core.Constants.AppConstants.Permissions.EditCustomers ||
                           permission == Core.Constants.AppConstants.Permissions.ViewCalls;
                case UserRole.SalesRep:
                    return permission == Core.Constants.AppConstants.Permissions.ViewCustomers ||
                           permission == Core.Constants.AppConstants.Permissions.EditCustomers ||
                           permission == Core.Constants.AppConstants.Permissions.ViewOffers ||
                           permission == Core.Constants.AppConstants.Permissions.EditOffers ||
                           permission == Core.Constants.AppConstants.Permissions.ViewOpportunities ||
                           permission == Core.Constants.AppConstants.Permissions.EditOpportunities;
                default:
                    return false;
            }
        }

        public bool HasRole(UserRole role)
        {
            return _currentUser?.Role == role || _currentUser?.Role == UserRole.Admin;
        }

        public void ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var user = _userRepository.GetById(userId);
            if (user == null) throw new Exception("Kullanıcı bulunamadı.");

            if (!VerifyPassword(oldPassword, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedAccessException("Mevcut şifre hatalı.");

            string salt;
            var hash = HashPassword(newPassword, out salt);
            _userRepository.UpdatePassword(userId, hash, salt);
        }

        public string HashPassword(string password, out string salt)
        {
            var saltBytes = new byte[32];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(saltBytes);
            salt = Convert.ToBase64String(saltBytes);

            using (var sha256 = SHA256.Create())
            {
                var combined = Encoding.UTF8.GetBytes(password + salt);
                var hash = sha256.ComputeHash(combined);
                return Convert.ToBase64String(hash);
            }
        }

        public bool VerifyPassword(string password, string hash, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                var combined = Encoding.UTF8.GetBytes(password + salt);
                var computedHash = Convert.ToBase64String(sha256.ComputeHash(combined));
                return computedHash == hash;
            }
        }
    }
}
