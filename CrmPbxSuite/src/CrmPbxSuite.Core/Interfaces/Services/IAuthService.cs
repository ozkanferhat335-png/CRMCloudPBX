using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Enums;

namespace CrmPbxSuite.Core.Interfaces.Services
{
    public interface IAuthService
    {
        User Login(string username, string password);
        void Logout();
        User GetCurrentUser();
        bool IsAuthenticated { get; }
        bool HasPermission(string permission);
        bool HasRole(UserRole role);
        void ChangePassword(int userId, string oldPassword, string newPassword);
        string HashPassword(string password, out string salt);
        bool VerifyPassword(string password, string hash, string salt);
    }
}
