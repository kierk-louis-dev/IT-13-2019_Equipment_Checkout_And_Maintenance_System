using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public sealed class PolicyManager
    {
        public Policy Get()
        {
            return RepositoryFactory.Policy.Get();
        }

        public bool Save(Policy policy, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error))
                return false;
            if (policy == null || policy.DefaultBorrowingLimit < 0 || policy.DefaultBorrowingLimit > 20)
                error = "The default borrowing limit must be between 0 (no limit) and 20.";
            else if (policy.DefaultLoanDays < 1 || policy.DefaultLoanDays > 365)
                error = "The default loan period must be between 1 and 365 days.";
            else if (policy.PenaltyPerDay < 0)
                error = "The penalty per day cannot be negative.";
            else if (policy.ReminderIntervalDays < 1 || policy.ReminderIntervalDays > 365)
                error = "Choose a reminder interval of 1 to 365 days.";
            else if (policy.GraceDays < 0 || policy.GraceDays > 60)
                error = "Grace days must be between 0 and 60.";
            if (error != null)
                return false;
            return ServiceGuard.Save(() => RepositoryFactory.Policy.Save(policy), "The policy", out error);
        }
    }
}
