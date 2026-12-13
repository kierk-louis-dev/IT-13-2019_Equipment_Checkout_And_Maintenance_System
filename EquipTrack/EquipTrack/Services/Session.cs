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
        public static int CurrentUserId { get; set; }
        public static string CurrentUserName { get; set; }
        public static UserRole CurrentRole { get; set; }

        public static bool IsSignedIn => CurrentUserId > 0;

        /// <summary>CurrentRole alone is not enough: its default value is Admin.</summary>
        public static bool IsAdmin => IsSignedIn && CurrentRole == UserRole.Admin;

        public static void SignIn(User user)
        {
            CurrentUserId = user.UserId;
            CurrentUserName = user.Username;
            CurrentRole = user.Role;
        }

        public static void Clear()
        {
            CurrentUserId = 0;
            CurrentUserName = null;
            CurrentRole = UserRole.Staff;
        }
    }
}
