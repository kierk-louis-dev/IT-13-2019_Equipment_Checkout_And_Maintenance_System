using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    /// <summary>Creates the default accounts when there are no users yet.</summary>
    public static class DatabaseSeeder
    {
        public static void Seed()
        {
            RepositoryFactory.RunInTransaction(() =>
            {
                if (RepositoryFactory.Users.GetAll().Count > 0)
                    return;

                // A clean or cleared database also needs its standard department list.
                if (RepositoryFactory.Departments.GetAll().Count == 0)
                    foreach (string name in DepartmentManager.DefaultNames)
                        RepositoryFactory.Departments.Add(new Department { Name = name });

                AddUser(new Admin(), "admin", "Administrator, System", "admin123");
                AddUser(new Staff(), "staff", "Staff, Equipment", "staff123");
            });
        }

        private static void AddUser(User user, string username, string fullName, string password)
        {
            string salt;
            user.PasswordHash = PasswordHasher.Hash(password, out salt);
            user.PasswordSalt = salt;
            user.Username = username;
            user.FullName = fullName;
            user.IsActive = true;
            RepositoryFactory.Users.Add(user);
        }
    }
}
