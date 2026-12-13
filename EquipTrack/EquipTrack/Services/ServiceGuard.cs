using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    /// <summary>Shared by managers so failures always come back as a message, never a crash.</summary>
    internal static class ServiceGuard
    {
        public static bool Save(Action work, string what, out string error)
        {
            try
            {
                RepositoryFactory.RunInTransaction(work);
                error = null;
                return true;
            }
            catch (Exception ex)
            {
                error = what + " could not be saved: " + ex.Message;
                return false;
            }
        }

        public static bool RequireAdmin(out string error)
        {
            error = Session.IsAdmin ? null : "Only an administrator can do this.";
            return error == null;
        }

        public static string UserName(int userId)
        {
            User user = RepositoryFactory.Users.GetById(userId);
            return user == null ? "Unknown" : user.FullName;
        }
    }
}
