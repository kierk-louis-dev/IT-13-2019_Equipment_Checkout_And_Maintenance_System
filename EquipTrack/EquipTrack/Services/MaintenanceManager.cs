using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public sealed class MaintenanceManager
    {
        public static bool IsOpen(MaintenanceStatus status)
        {
            return status != MaintenanceStatus.Completed && status != MaintenanceStatus.Cancelled;
        }

        /// <summary>Reported, Scheduled, In Progress, then Completed. Any open order can be cancelled.</summary>
        public static IList<MaintenanceStatus> NextStatuses(MaintenanceStatus current)
        {
            switch (current)
            {
                case MaintenanceStatus.Reported:
                    return new[] { MaintenanceStatus.Scheduled, MaintenanceStatus.Cancelled };
                case MaintenanceStatus.Scheduled:
                    return new[] { MaintenanceStatus.InProgress, MaintenanceStatus.Cancelled };
                case MaintenanceStatus.InProgress:
                    return new[] { MaintenanceStatus.Completed, MaintenanceStatus.Cancelled };
                default:
                    return new MaintenanceStatus[0];
            }
        }

        public IList<MaintenanceRequest> GetAll()
        {
            return RepositoryFactory.Maintenance.GetAll().OrderByDescending(item => item.ReportedAt).ToList();
        }

        public MaintenanceRequest GetById(int requestId)
        {
            return RepositoryFactory.Maintenance.GetById(requestId);
        }

        public IList<MaintenanceRecord> RecordsFor(int equipmentId)
        {
            return RepositoryFactory.MaintenanceRecords.GetAll().Where(item => item.EquipmentId == equipmentId)
                .OrderByDescending(item => item.CompletedDate).ToList();
        }

        internal static bool Blocks(MaintenanceRequest order, DateTime through)
        {
            // A damaged unit stays out of circulation even if its repair appointment is later.
            return IsOpen(order.Status) && ((order.AffectedUnits.HasValue && !order.BlocksFromSchedule) ||
                order.Status != MaintenanceStatus.Scheduled || !order.ScheduledDate.HasValue ||
                order.ScheduledDate.Value.Date <= through.Date);
        }

        public bool CanStart(MaintenanceRequest request)
        {
            return request != null && request.EquipmentId > 0 && !string.IsNullOrWhiteSpace(request.IssueDescription);
        }

        /// <summary>Equipment a new work order may be opened for.</summary>
        public IList<Equipment> ServiceableEquipment()
        {
            return RepositoryFactory.Equipment.GetAll().Where(item => item.Status == EquipmentStatus.Available ||
                item.Status == EquipmentStatus.Reserved || item.Status == EquipmentStatus.UnderMaintenance).ToList();
        }

        internal bool ReportDamage(int equipmentId, int[] units, string details, out string error)
        {
            if (!Session.IsSignedIn || units == null || units.Length == 0 || string.IsNullOrWhiteSpace(details))
            {
                error = "Sign in, select the damaged units and describe the issue.";
                return false;
            }
            var request = new MaintenanceRequest { EquipmentId = equipmentId, UnitNumbers = units,
                IssueDescription = details.Trim() };
            string failure = null;
            if (!ServiceGuard.Save(() =>
            {
                if (!CreateLocked(request, out failure)) return;
                var item = WorkflowData.Equipment.GetById(equipmentId);
                foreach (int number in units)
                {
                    string label = $"{item.AssetTag}-{number:D3}";
                    var report = new DamageReport { EquipmentId = equipmentId, ReportedAt = request.ReportedAt,
                        Description = $"{label} • Work order #{request.MaintenanceRequestId} • {request.IssueDescription}" };
                    WorkflowData.DamageReports.Add(report);
                    EquipmentHistoryManager.Log(equipmentId, "Damage reported", label + " in stock",
                        $"{label} • Damage #{report.DamageReportId} • Work order #{request.MaintenanceRequestId}",
                        request.IssueDescription);
                }
            }, "The damage report", out error)) return false;
            error = failure;
            return error == null;
        }

        public bool Create(MaintenanceRequest request, out string error)
        {
            string validation = null;
            if (!ServiceGuard.Save(() => CreateLocked(request, out validation), "The work order", out error)) return false;
            error = validation;
            return error == null;
        }

        private bool CreateLocked(MaintenanceRequest request, out string error)
        {
            error = null;
            Equipment equipment = null;
            if (!CanStart(request))
                error = "Select equipment and describe the maintenance issue.";
            else if ((equipment = RepositoryFactory.Equipment.GetById(request.EquipmentId)) == null)
                error = "The selected equipment could not be found.";
            else if (equipment.Status == EquipmentStatus.CheckedOut || equipment.Status == EquipmentStatus.Retired || equipment.Status == EquipmentStatus.Lost)
                error = "This equipment cannot be sent to maintenance in its current status.";
            else if (request.Cost < 0)
                error = "Cost cannot be negative.";
            else if (request.ScheduledDate.HasValue && request.ScheduledDate.Value.Date < DateTime.Today)
                error = "The scheduled date cannot be in the past.";
            if (error != null)
                return false;

            var free = UnitTracking.Available(equipment.EquipmentId, DateTime.MaxValue).Select(u => u.Number).ToArray();
            if (request.UnitNumbers.Length == 0)
                request.UnitNumbers = free.Take(request.AffectedUnits ?? equipment.Quantity).ToArray();
            if (!UnitTracking.Valid(request.UnitNumbers, request.AffectedUnits ?? request.UnitNumbers.Length, free))
            {
                error = "Choose active units that are not borrowed or already assigned to maintenance.";
                return false;
            }
            request.AffectedUnits = request.UnitNumbers.Length;
            request.BlocksFromSchedule = request.ScheduledDate.HasValue;
            EquipmentStatus previousStatus = equipment.Status;
            // An item already under maintenance keeps the status remembered by its other open order.
            MaintenanceRequest sibling = RepositoryFactory.Maintenance.GetAll().FirstOrDefault(item =>
                item.EquipmentId == equipment.EquipmentId && IsOpen(item.Status));
            request.EquipmentStatusBeforeMaintenance = previousStatus != EquipmentStatus.UnderMaintenance ? previousStatus
                : sibling?.EquipmentStatusBeforeMaintenance ?? EquipmentStatus.Available;
            request.Status = request.ScheduledDate.HasValue ? MaintenanceStatus.Scheduled : MaintenanceStatus.Reported;
            if (Blocks(request, DateTime.Today) && request.AffectedUnits == equipment.Quantity)
                equipment.Status = EquipmentStatus.UnderMaintenance;

            return ServiceGuard.Save(() =>
            {
                RepositoryFactory.Maintenance.Add(request);
                RepositoryFactory.Equipment.Update(equipment);
                string reason = "Work order #" + request.MaintenanceRequestId + ": " + request.IssueDescription;
                EquipmentHistoryManager.Log(equipment.EquipmentId, "Work order", string.Empty, request.Status.ToString(), reason);
                if (previousStatus != equipment.Status)
                    EquipmentHistoryManager.Log(equipment.EquipmentId, "Status", previousStatus.ToString(), equipment.Status.ToString(), reason);
            }, "The work order", out error);
        }

        /// <summary>
        /// details carries the editable values: technician, vendor, cost, work performed,
        /// scheduled date (when scheduling) and completed date (when completing).
        /// </summary>
        public bool UpdateStatus(int requestId, MaintenanceStatus status, MaintenanceRequest details, out string error)
        {
            string validation = null;
            if (!ServiceGuard.Save(() => UpdateLocked(requestId, status, details, out validation), "Work order update", out error)) return false;
            error = validation;
            return error == null;
        }

        private bool UpdateLocked(int requestId, MaintenanceStatus status, MaintenanceRequest details, out string error)
        {
            error = null;
            MaintenanceRequest request = GetById(requestId);
            if (request == null)
                error = "Select a work order first.";
            else if (details == null || !NextStatuses(request.Status).Contains(status))
                error = "A " + request.Status + " work order cannot be changed to " + status + ".";
            else if (details.Cost < 0)
                error = "Cost cannot be negative.";
            else if (status == MaintenanceStatus.Scheduled && (!details.ScheduledDate.HasValue || details.ScheduledDate.Value.Date < DateTime.Today))
                error = "Choose a scheduled date that is today or later.";
            else if (status == MaintenanceStatus.Completed && (string.IsNullOrWhiteSpace(details.AssignedTechnician) || string.IsNullOrWhiteSpace(details.WorkPerformed)))
                error = "Technician and work performed are required to complete a work order.";
            else if (status == MaintenanceStatus.Completed && ((details.CompletedDate ?? DateTime.Today).Date > DateTime.Today ||
                (details.CompletedDate ?? DateTime.Today).Date < request.ReportedAt.Date))
                error = "The completed date must be between the reported date and today.";
            if (error != null)
                return false;

            if (status == MaintenanceStatus.InProgress && request.UnitNumbers.Any(
                UnitTracking.Busy(request.EquipmentId, DateTime.Today, requestId).Contains))
            {
                error = "Return the selected units before starting maintenance.";
                return false;
            }
            MaintenanceStatus previousStatus = request.Status;
            request.Status = status;
            request.AssignedTechnician = (details.AssignedTechnician ?? string.Empty).Trim();
            request.Vendor = (details.Vendor ?? string.Empty).Trim();
            request.Cost = details.Cost;
            request.WorkPerformed = (details.WorkPerformed ?? string.Empty).Trim();
            if (status == MaintenanceStatus.Scheduled)
                request.ScheduledDate = details.ScheduledDate.Value.Date;
            request.CompletedDate = status == MaintenanceStatus.Completed ? (details.CompletedDate ?? DateTime.Today).Date : (DateTime?)null;

            Equipment equipment = RepositoryFactory.Equipment.GetById(request.EquipmentId);
            EquipmentStatus? restored = null;
            if (equipment != null && equipment.Status != EquipmentStatus.Lost && equipment.Status != EquipmentStatus.Retired)
            {
                var open = RepositoryFactory.Maintenance.GetAll().Where(item =>
                    item.MaintenanceRequestId != requestId && item.EquipmentId == request.EquipmentId)
                    .Concat(new[] { request }).Where(item => Blocks(item, DateTime.Today)).ToList();
                int outCount = RepositoryFactory.Checkouts.GetActive().SelectMany(c => c.Items)
                    .Where(i => i.EquipmentId == equipment.EquipmentId).Sum(i => i.Quantity);
                if (status == MaintenanceStatus.InProgress && !request.AffectedUnits.HasValue && outCount > 0)
                {
                    error = "Return the outstanding units before starting whole-asset maintenance.";
                    return false;
                }
                EquipmentStatus effective = open.Any(item => !item.AffectedUnits.HasValue) ||
                    open.Sum(item => item.AffectedUnits ?? 0) >= equipment.Quantity
                    ? EquipmentStatus.UnderMaintenance
                    : outCount >= equipment.Quantity ? EquipmentStatus.CheckedOut : EquipmentStatus.Available;
                if (equipment.Status != effective) restored = effective;
            }

            return ServiceGuard.Save(() =>
            {
                RepositoryFactory.Maintenance.Update(request);
                string reason = "Work order #" + requestId + " " + status;
                EquipmentHistoryManager.Log(request.EquipmentId, "Work order", previousStatus.ToString(), status.ToString(), reason);
                if (status == MaintenanceStatus.Completed)
                    RepositoryFactory.MaintenanceRecords.Add(new MaintenanceRecord
                    {
                        MaintenanceRequestId = requestId,
                        EquipmentId = request.EquipmentId,
                        CompletedDate = request.CompletedDate.Value,
                        Technician = request.AssignedTechnician,
                        Vendor = request.Vendor,
                        Cost = request.Cost,
                        WorkPerformed = request.WorkPerformed
                    });
                if (restored.HasValue)
                {
                    var oldStatus = equipment.Status;
                    equipment.Status = restored.Value;
                    RepositoryFactory.Equipment.Update(equipment);
                    EquipmentHistoryManager.Log(equipment.EquipmentId, "Status", oldStatus.ToString(), restored.Value.ToString(), reason);
                }
            }, "The work order update", out error);
        }
    }
}
