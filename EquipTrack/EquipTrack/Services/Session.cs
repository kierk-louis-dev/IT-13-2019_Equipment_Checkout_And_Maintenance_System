using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    /// <summary>The signed-in user. Set at login, cleared at logout.</summary>
    public static class Session
    {
        public static int CurrentUserId { get; private set; }
        public static string CurrentUserName { get; private set; }
        public static UserRole CurrentRole { get; private set; }

        public static bool IsSignedIn => CurrentUserId > 0;

        /// <summary>CurrentRole alone is not enough: its default value is Admin.</summary>
        public static bool IsAdmin { get; private set; }

        public static void SignIn(User user)
        {
            CurrentUserId = user.UserId;
            CurrentUserName = user.Username;
            CurrentRole = user.Role;
            IsAdmin = IsSignedIn && user.CanManageEquipment();
        }

        public static void Clear()
        {
            CurrentUserId = 0;
            CurrentUserName = null;
            CurrentRole = UserRole.Staff;
            IsAdmin = false;
        }
    }
}
