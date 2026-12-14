using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public static class EquipmentHistoryManager
    {
        public static void Log(int equipmentId, string changeType, string oldValue, string newValue, string reason)
        {
            // Long review notes are preserved on the report. Keep the history field within its SQL limit.
            if (reason != null && reason.Length > 1000) reason = reason.Substring(0, 997) + "...";
            RepositoryFactory.EquipmentHistory.Add(new EquipmentHistory
            {
                EquipmentId = equipmentId,
                ChangeType = changeType,
                OldValue = oldValue ?? string.Empty,
                NewValue = newValue ?? string.Empty,
                Reason = reason ?? string.Empty,
                UserId = Session.CurrentUserId,
                ChangedAt = DateTime.Now
            });
        }

        internal static string BorrowerLabel(int id)
        {
            Borrower borrower = RepositoryFactory.Borrowers.GetById(id);
            return borrower == null ? "Borrower #" + id : borrower.BorrowerCode + " " + borrower.FullName;
        }

        internal static string Describe(Reservation entry)
        {
            return entry == null ? "" : string.Format("#{0} {1}, {2}, asset #{3}, {4} unit(s), {5:yyyy-MM-dd} to {6:yyyy-MM-dd}",
                entry.ReservationId, entry.Status, BorrowerLabel(entry.BorrowerId), entry.EquipmentId,
                entry.Quantity, entry.PickupDate, entry.ReturnDate);
        }

        public static IList<EquipmentHistory> GetByEquipment(int equipmentId)
        {
            return RepositoryFactory.EquipmentHistory.GetByEquipment(equipmentId);
        }
    }
}
