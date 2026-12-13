using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public sealed class UserManager
    {
        public const int MinimumPasswordLength = 6;

        /// <summary>
        /// Role-less sign-in: the role comes from the account itself, so the caller
        /// (LoginForm) just opens the dashboard for whatever role is returned.
        /// Returns null when the name or password does not match an active account.
        /// </summary>
        public User Authenticate(string username, string password)
        {
            User user = RepositoryFactory.Users.FindByUsername((username ?? string.Empty).Trim());
            if (user == null || !user.IsActive ||
                !PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
                return null;
            return user;
        }

        /// <summary>Returns null when the name, password or role does not match an active account.</summary>
        public User Authenticate(string username, string password, UserRole role)
        {
            User user = RepositoryFactory.Users.FindByUsername((username ?? string.Empty).Trim());
            if (user == null || !user.IsActive || user.Role != role ||
                !PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
                return null;
            return user;
        }

        public IList<User> GetStaff()
        {
            return RepositoryFactory.Users.GetAll().Where(user => user.Role == UserRole.Staff)
                .OrderBy(user => user.Username, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public bool AddStaff(string username, string fullName, string password, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error) || !CheckNames(0, username, fullName, out error) ||
                !CheckPassword(password, out error))
                return false;

            var user = new Staff { Username = username.Trim(), FullName = fullName.Trim() };
            SetPassword(user, password);
            return ServiceGuard.Save(() => RepositoryFactory.Users.Add(user), "The account", out error);
        }

        public bool UpdateStaff(int userId, string username, string fullName, out string error)
        {
            User user;
            if (!ServiceGuard.RequireAdmin(out error) || !FindStaff(userId, out user, out error) ||
                !CheckNames(userId, username, fullName, out error))
                return false;

            user.Username = username.Trim();
            user.FullName = fullName.Trim();
            return ServiceGuard.Save(() => RepositoryFactory.Users.Update(user), "The account", out error);
        }

        public bool SetActive(int userId, bool active, out string error)
        {
            User user;
            if (!ServiceGuard.RequireAdmin(out error) || !FindStaff(userId, out user, out error))
                return false;

            user.IsActive = active;
            return ServiceGuard.Save(() => RepositoryFactory.Users.Update(user), "The account", out error);
        }

        public bool ResetPassword(int userId, string password, out string error)
        {
            User user;
            if (!ServiceGuard.RequireAdmin(out error) || !FindStaff(userId, out user, out error) ||
                !CheckPassword(password, out error))
                return false;

            SetPassword(user, password);
            return ServiceGuard.Save(() => RepositoryFactory.Users.Update(user), "The password", out error);
        }

        private static void SetPassword(User user, string password)
        {
            string salt;
            user.PasswordHash = PasswordHasher.Hash(password, out salt);
            user.PasswordSalt = salt;
        }

        private static bool FindStaff(int userId, out User user, out string error)
        {
            user = RepositoryFactory.Users.GetById(userId);
            error = user == null || user.Role != UserRole.Staff ? "Select a staff account first." : null;
            return error == null;
        }

        private static bool CheckNames(int userId, string username, string fullName, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName))
                error = "Username and full name are required.";
            else
            {
                User duplicate = RepositoryFactory.Users.FindByUsername(username.Trim());
                if (duplicate != null && duplicate.UserId != userId)
                    error = "That username is already in use.";
            }
            return error == null;
        }

        private static bool CheckPassword(string password, out string error)
        {
            error = string.IsNullOrWhiteSpace(password) || password.Length < MinimumPasswordLength
                ? "The password must be at least " + MinimumPasswordLength + " characters." : null;
            return error == null;
        }
    }
}
