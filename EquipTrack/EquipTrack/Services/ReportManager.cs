using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public sealed class ReportManager
    {
        public static readonly string[] ReportNames =
        {
            "Inventory by category",
            "Inventory by location",
            "Inventory by status",
            "Active, overdue and upcoming checkouts",
            "Equipment utilization",
            "Most frequently borrowed items",
            "Maintenance schedule",
            "Repair history and maintenance costs"
        };

        public int CountByStatus(EquipmentStatus status)
        {
            return Inventory(new ReportFilter()).Where(item => item.Status == status).Sum(item => item.Quantity);
        }

        public IList<Checkout> OverdueCheckouts()
        {
            return RepositoryFactory.Checkouts.GetActive().Where(item => item.IsOverdue()).OrderBy(item => item.DueDate).ToList();
        }

        public int OverdueItemCount()
        {
            return OverdueCheckouts().SelectMany(c => c.Items).Sum(line => line.Quantity);
        }

        public int ReservationsForReview()
        {
            return RepositoryFactory.Reservations.GetAll().Count(item => item.Status == ReservationStatus.Pending)
                + new ReservationManager().PromotableWaitlist().Count;
        }

        public IList<MaintenanceRequest> ScheduledMaintenance()
        {
            return RepositoryFactory.Maintenance.GetAll().Where(item => item.Status == MaintenanceStatus.Scheduled)
                .OrderBy(item => item.ScheduledDate).ToList();
        }

        /// <summary>Date filters apply to the activity reports, not to the inventory snapshots.</summary>
        public static bool SupportsDates(int report)
        {
            return report >= 3;
        }

        /// <summary>Status choices for a report, as stored enum names or checkout row types.</summary>
        public static string[] StatusOptions(int report)
        {
            if (report == 3)
                return new[] { "Overdue", "Active", "Upcoming" };
            if (report == 6)
                return new[] { "Reported", "Scheduled", "InProgress" };
            if (report == 7)
                return Enum.GetNames(typeof(MaintenanceStatus));
            return Enum.GetNames(typeof(EquipmentStatus));
        }

        public ReportTable Build(int report, ReportFilter filter)
        {
            filter = filter ?? new ReportFilter();
            if (!filter.ValidDates) throw new ArgumentException("From date must not exceed To date.", nameof(filter));
            switch (report)
            {
                case 0: return InventoryGrouped("Inventory by category", "Category", item => item.Category, filter);
                case 1: return InventoryGrouped("Inventory by location", "Storage location", item => item.StorageLocation, filter);
                case 2: return InventoryByStatus(filter);
                case 3: return CheckoutsReport(filter);
                case 4: return UtilizationReport(filter);
                case 5: return MostBorrowedReport(filter);
                case 6: return MaintenanceScheduleReport(filter);
                default: return RepairHistoryReport(filter);
            }
        }

        public static string SpaceOut(string value)
        {
            return Regex.Replace(value ?? string.Empty, "(?<=[a-z])(?=[A-Z])", " ");
        }

        /// <summary>Equipment matching the category, location and equipment-status filters.</summary>
        private static List<Equipment> Inventory(ReportFilter filter)
        {
            return ReservationManager.InventoryToday(RepositoryFactory.Equipment.GetAll().Where(filter.Matches)).Where(item =>
                (filter.Status == null || item.Status.ToString() == filter.Status)).ToList();
        }

        private static bool Overlaps(ReportFilter filter, DateTime start, DateTime end)
        {
            return (filter.From == null || end.Date >= filter.From.Value.Date) && (filter.To == null || start.Date <= filter.To.Value.Date);
        }

        private static string Date(DateTime? value)
        {
            return value.HasValue ? value.Value.ToShortDateString() : "-";
        }

        private static string BorrowerName(int borrowerId)
        {
            Borrower borrower = RepositoryFactory.Borrowers.GetById(borrowerId);
            return borrower == null ? "Unknown borrower" : borrower.FullName;
        }

        private static Equipment FindEquipment(int equipmentId)
        {
            return RepositoryFactory.Equipment.GetById(equipmentId);
        }

        private static string EquipmentLabel(int equipmentId)
        {
            Equipment item = FindEquipment(equipmentId);
            return item == null ? "Unknown equipment" : item.Name + " (" + item.AssetTag + ")";
        }

        private static string Number(int value)
        {
            return value.ToString(CultureInfo.CurrentCulture);
        }

        private static string Percent(double value)
        {
            return value.ToString("0.0", CultureInfo.CurrentCulture) + "%";
        }

        private static int QuantityOf(IEnumerable<Equipment> items, params EquipmentStatus[] statuses)
        {
            return items.Where(item => statuses.Contains(item.Status)).Sum(item => item.Quantity);
        }

        // ------------------------------------------------------------------ 1-3 inventory

        private static ReportTable InventoryGrouped(string title, string firstHeader, Func<Equipment, string> keySelector, ReportFilter filter)
        {
            var table = new ReportTable
            {
                Title = title,
                Headers = new[] { firstHeader, "Item records", "Total quantity", "Available", "Reserved", "Checked out", "Under maintenance", "Lost / retired" },
                Weights = new float[] { 160, 80, 90, 80, 80, 90, 110, 90 },
                NumericColumns = new[] { 1, 2, 3, 4, 5, 6, 7 },
                EmptyMessage = "No equipment matches these filters."
            };

            List<Equipment> all = Inventory(filter);
            var groups = all
                .GroupBy(item => string.IsNullOrWhiteSpace(keySelector(item)) ? "(Not set)" : keySelector(item).Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase);
            foreach (var group in groups)
            {
                table.Rows.Add(new[]
                {
                    group.Key,
                    Number(group.Select(x => x.EquipmentId).Distinct().Count()),
                    Number(group.Sum(item => item.Quantity)),
                    Number(QuantityOf(group, EquipmentStatus.Available)),
                    Number(QuantityOf(group, EquipmentStatus.Reserved)),
                    Number(QuantityOf(group, EquipmentStatus.CheckedOut)),
                    Number(QuantityOf(group, EquipmentStatus.UnderMaintenance)),
                    Number(QuantityOf(group, EquipmentStatus.Lost, EquipmentStatus.Retired))
                });
            }

            if (table.Rows.Count > 0)
            {
                table.Rows.Add(new[]
                {
                    "Total",
                    Number(all.Select(x => x.EquipmentId).Distinct().Count()),
                    Number(all.Sum(item => item.Quantity)),
                    Number(QuantityOf(all, EquipmentStatus.Available)),
                    Number(QuantityOf(all, EquipmentStatus.Reserved)),
                    Number(QuantityOf(all, EquipmentStatus.CheckedOut)),
                    Number(QuantityOf(all, EquipmentStatus.UnderMaintenance)),
                    Number(QuantityOf(all, EquipmentStatus.Lost, EquipmentStatus.Retired))
                });
            }
            table.Summary = groups.Count() + " group(s), " + all.Sum(item => item.Quantity) + " unit(s) in total";
            return table;
        }

        private static ReportTable InventoryByStatus(ReportFilter filter)
        {
            var table = new ReportTable
            {
                Title = "Inventory by status",
                Headers = new[] { "Status", "Item records", "Total quantity", "Share of inventory" },
                Weights = new float[] { 200, 100, 110, 130 },
                NumericColumns = new[] { 1, 2, 3 },
                EmptyMessage = "No equipment matches these filters."
            };

            List<Equipment> all = Inventory(filter);
            int totalQuantity = all.Sum(item => item.Quantity);
            if (all.Count > 0)
            {
                foreach (EquipmentStatus status in Enum.GetValues(typeof(EquipmentStatus)).Cast<EquipmentStatus>())
                {
                    List<Equipment> matching = all.Where(item => item.Status == status).ToList();
                    int quantity = matching.Sum(item => item.Quantity);
                    table.Rows.Add(new[]
                    {
                        SpaceOut(status.ToString()),
                        Number(matching.Count),
                        Number(quantity),
                        Percent(totalQuantity == 0 ? 0 : quantity * 100.0 / totalQuantity)
                    });
                }
                table.Rows.Add(new[] { "Total", Number(all.Select(x => x.EquipmentId).Distinct().Count()), Number(totalQuantity), Percent(totalQuantity == 0 ? 0 : 100) });
            }
            table.Summary = totalQuantity + " unit(s) across " + all.Select(x => x.EquipmentId).Distinct().Count() + " item record(s)";
            return table;
        }

        // ------------------------------------------------------------------ 4 checkouts

        private static ReportTable CheckoutsReport(ReportFilter filter)
        {
            var table = new ReportTable
            {
                Title = "Active, overdue and upcoming checkouts",
                Headers = new[] { "Type", "Borrower", "Equipment", "Start", "Due / return", "Detail" },
                Weights = new float[] { 90, 150, 200, 90, 100, 170 },
                EmptyMessage = "No active, overdue or upcoming checkouts."
            };

            DateTime today = DateTime.Today;
            var overdue = new List<string[]>();
            var active = new List<string[]>();
            foreach (Checkout checkout in RepositoryFactory.Checkouts.GetActive().Where(item => Overlaps(filter, item.CheckoutDate, item.DueDate)).OrderBy(item => item.DueDate))
            {
                foreach (CheckoutItem line in checkout.Items.Where(entry => filter.Matches(FindEquipment(entry.EquipmentId))))
                {
                    int daysLeft = (checkout.DueDate.Date - today).Days;
                    if (checkout.IsOverdue())
                    {
                        overdue.Add(new[]
                        {
                            "Overdue", BorrowerName(checkout.BorrowerId), line.Quantity + " × " + EquipmentLabel(line.EquipmentId),
                            checkout.CheckoutDate.ToShortDateString(), checkout.DueDate.ToShortDateString(),
                            "Overdue by " + checkout.OverdueDays() + " day(s)"
                        });
                    }
                    else
                    {
                        active.Add(new[]
                        {
                            "Active", BorrowerName(checkout.BorrowerId), line.Quantity + " × " + EquipmentLabel(line.EquipmentId),
                            checkout.CheckoutDate.ToShortDateString(), checkout.DueDate.ToShortDateString(),
                            daysLeft == 0 ? "Due today" : "Due in " + daysLeft + " day(s)"
                        });
                    }
                }
            }

            var upcoming = new List<string[]>();
            foreach (Reservation reservation in RepositoryFactory.Reservations.GetAll()
                .Where(item => (item.Status == ReservationStatus.Pending || item.Status == ReservationStatus.Confirmed) && item.PickupDate.Date >= today &&
                    Overlaps(filter, item.PickupDate, item.ReturnDate) && filter.Matches(FindEquipment(item.EquipmentId)))
                .OrderBy(item => item.PickupDate))
            {
                int daysAway = (reservation.PickupDate.Date - today).Days;
                upcoming.Add(new[]
                {
                    "Upcoming", BorrowerName(reservation.BorrowerId), EquipmentLabel(reservation.EquipmentId),
                    reservation.PickupDate.ToShortDateString(), reservation.ReturnDate.ToShortDateString(),
                    (daysAway == 0 ? "Pickup today" : "Pickup in " + daysAway + " day(s)") + " - " + reservation.Status
                });
            }

            if (filter.Status != null)
            {
                if (filter.Status != "Overdue") overdue.Clear();
                if (filter.Status != "Active") active.Clear();
                if (filter.Status != "Upcoming") upcoming.Clear();
            }
            table.Rows.AddRange(overdue);
            table.Rows.AddRange(active);
            table.Rows.AddRange(upcoming);
            table.Summary = overdue.Count + " overdue  |  " + active.Count + " active  |  " + upcoming.Count + " upcoming reservation(s)";
            return table;
        }

        // ------------------------------------------------------------------ 5-6 usage

        private static IEnumerable<KeyValuePair<Checkout, CheckoutItem>> AllCheckoutLines()
        {
            foreach (Checkout checkout in RepositoryFactory.Checkouts.GetAll())
                foreach (CheckoutItem line in checkout.Items)
                    yield return new KeyValuePair<Checkout, CheckoutItem>(checkout, line);
        }

        private static ReportTable UtilizationReport(ReportFilter filter)
        {
            DateTime today = DateTime.Today;
            DateTime windowEnd = filter.To.HasValue && filter.To.Value.Date < today ? filter.To.Value.Date : today;
            DateTime windowStart = filter.From?.Date ?? windowEnd.AddDays(-29);
            int windowDays = Math.Max(1, (windowEnd - windowStart).Days + 1);
            var table = new ReportTable
            {
                Title = filter.From.HasValue || filter.To.HasValue
                    ? "Equipment utilization (" + windowStart.ToShortDateString() + " - " + windowEnd.ToShortDateString() + ")"
                    : "Equipment utilization (last 30 days)",
                Headers = new[] { "Asset tag", "Equipment", "Category", "Times checked out", "Unit-days out", "Utilization", "Status" },
                Weights = new float[] { 90, 190, 110, 110, 120, 90, 110 },
                NumericColumns = new[] { 3, 4, 5 },
                EmptyMessage = "No equipment matches these filters."
            };

            List<KeyValuePair<Checkout, CheckoutItem>> allLines = AllCheckoutLines().ToList();
            var rows = new List<Tuple<double, string, string[]>>();
            // One numbered assessment closes one unit on the receipt date. Older whole-line
            // assessments use the checkout close date, as do units without individual records.
            var received = RepositoryFactory.Returns.GetAll().SelectMany(r => r.Items
                .Where(a => a.UnitNumber > 0)
                .Select(a => new { r.CheckoutId, a.EquipmentId, r.ReturnedAt }))
                .ToLookup(a => (a.CheckoutId, a.EquipmentId), a => a.ReturnedAt.Date);
            var selected = Inventory(filter).ToLookup(e => e.EquipmentId);
            foreach (Equipment item in RepositoryFactory.Equipment.GetAll().Where(e => selected.Contains(e.EquipmentId) &&
                (filter.Status != null || e.Status != EquipmentStatus.Retired)))
            {
                var lines = allLines.Where(pair => pair.Value.EquipmentId == item.EquipmentId &&
                    Overlaps(new ReportFilter { From = windowStart, To = windowEnd }, pair.Key.CheckoutDate, pair.Key.ActualReturnDate ?? today)).ToList();
                int daysOut = 0;
                foreach (var pair in lines)
                {
                    DateTime start = pair.Key.CheckoutDate.Date > windowStart ? pair.Key.CheckoutDate.Date : windowStart;
                    var dates = received[(pair.Key.CheckoutId, item.EquipmentId)];
                    int remaining = pair.Value.Quantity;
                    foreach (var date in dates)
                    {
                        remaining--;
                        DateTime end = date < windowEnd ? date : windowEnd;
                        if (end >= start) daysOut += (end - start).Days + 1;
                    }
                    DateTime returned = (pair.Key.ActualReturnDate ?? today).Date;
                    DateTime last = returned < windowEnd ? returned : windowEnd;
                    if (last >= start) daysOut += ((last - start).Days + 1) * remaining;
                }
                double capacity = (double)windowDays * item.Quantity;
                double utilization = capacity > 0 ? Math.Min(100, daysOut * 100.0 / capacity) : 0;
                rows.Add(Tuple.Create(utilization, item.Name ?? string.Empty, new[]
                {
                    item.AssetTag, item.Name, item.Category, Number(lines.Count), Number(daysOut), Percent(utilization), string.Join(", ", selected[item.EquipmentId].Select(x => SpaceOut(x.Status.ToString())))
                }));
            }

            foreach (var row in rows.OrderByDescending(r => r.Item1).ThenBy(r => r.Item2, StringComparer.OrdinalIgnoreCase))
                table.Rows.Add(row.Item3);
            int inUse = rows.Count(r => r.Item1 > 0);
            table.Summary = inUse + " of " + rows.Count + " item(s) were out on loan during " + windowDays + " day(s)";
            return table;
        }

        private static ReportTable MostBorrowedReport(ReportFilter filter)
        {
            var table = new ReportTable
            {
                Title = "Most frequently borrowed items",
                Headers = new[] { "Rank", "Asset tag", "Equipment", "Category", "Times borrowed", "Last borrowed" },
                Weights = new float[] { 60, 100, 220, 130, 110, 110 },
                NumericColumns = new[] { 0, 4 },
                EmptyMessage = "No checkouts have been recorded yet."
            };

            var allowed = new HashSet<int>(Inventory(filter).Select(item => item.EquipmentId));
            var ranked = AllCheckoutLines()
                .Where(pair => allowed.Contains(pair.Value.EquipmentId) && filter.InRange(pair.Key.CheckoutDate))
                .GroupBy(pair => pair.Value.EquipmentId)
                .Select(group => new
                {
                    Equipment = FindEquipment(group.Key),
                    Count = group.Count(),
                    Last = group.Max(pair => pair.Key.CheckoutDate)
                })
                .Where(entry => entry.Equipment != null)
                .OrderByDescending(entry => entry.Count)
                .ThenByDescending(entry => entry.Last)
                .Take(10)
                .ToList();

            int rank = 1;
            foreach (var entry in ranked)
            {
                table.Rows.Add(new[]
                {
                    Number(rank++), entry.Equipment.AssetTag, entry.Equipment.Name, entry.Equipment.Category,
                    Number(entry.Count), entry.Last.ToShortDateString()
                });
            }
            table.Summary = ranked.Count == 0 ? "No borrowing history yet" : "Top " + ranked.Count + " item(s) by number of checkouts";
            return table;
        }

        // ------------------------------------------------------------------ 7-8 maintenance

        private static ReportTable MaintenanceScheduleReport(ReportFilter filter)
        {
            var table = new ReportTable
            {
                Title = "Maintenance schedule",
                Headers = new[] { "Asset tag", "Equipment", "Issue", "Technician", "Scheduled", "Status", "Timing" },
                Weights = new float[] { 80, 150, 220, 110, 90, 100, 90 },
                EmptyMessage = "No open maintenance work orders."
            };

            DateTime today = DateTime.Today;
            var open = RepositoryFactory.Maintenance.GetAll()
                .Where(item => MaintenanceManager.IsOpen(item.Status) && filter.Matches(FindEquipment(item.EquipmentId)) &&
                    (filter.Status == null || item.Status.ToString() == filter.Status) &&
                    ((filter.From == null && filter.To == null) || (item.ScheduledDate.HasValue && filter.InRange(item.ScheduledDate.Value))))
                .OrderBy(item => item.ScheduledDate.HasValue ? 0 : 1)
                .ThenBy(item => item.ScheduledDate ?? DateTime.MaxValue)
                .ThenBy(item => item.ReportedAt)
                .ToList();

            int dueThisWeek = 0;
            foreach (MaintenanceRequest request in open)
            {
                string timing;
                if (!request.ScheduledDate.HasValue)
                    timing = "Unscheduled";
                else if (request.ScheduledDate.Value.Date < today)
                    timing = "Past due";
                else if (request.ScheduledDate.Value.Date <= today.AddDays(7))
                {
                    timing = "This week";
                    dueThisWeek++;
                }
                else
                    timing = "Later";

                Equipment item = FindEquipment(request.EquipmentId);
                table.Rows.Add(new[]
                {
                    item == null ? "-" : item.AssetTag,
                    item == null ? "Unknown equipment" : item.Name,
                    request.IssueDescription ?? string.Empty,
                    string.IsNullOrWhiteSpace(request.AssignedTechnician) ? "-" : request.AssignedTechnician,
                    Date(request.ScheduledDate),
                    SpaceOut(request.Status.ToString()),
                    timing
                });
            }
            table.Summary = open.Count + " open work order(s)  |  " + dueThisWeek + " due this week";
            return table;
        }

        private static ReportTable RepairHistoryReport(ReportFilter filter)
        {
            var table = new ReportTable
            {
                Title = "Repair history and maintenance costs",
                Headers = new[] { "Reported", "Asset tag", "Equipment", "Issue", "Work performed", "Vendor", "Status", "Completed", "Cost" },
                Weights = new float[] { 80, 80, 140, 160, 160, 100, 90, 85, 80 },
                NumericColumns = new[] { 8 },
                EmptyMessage = "No maintenance work orders have been recorded yet."
            };

            List<MaintenanceRequest> history = RepositoryFactory.Maintenance.GetAll()
                .Where(item => filter.InRange(item.ReportedAt) && filter.Matches(FindEquipment(item.EquipmentId)) &&
                    (filter.Status == null || item.Status.ToString() == filter.Status))
                .OrderByDescending(item => item.ReportedAt).ToList();
            foreach (MaintenanceRequest request in history)
            {
                Equipment item = FindEquipment(request.EquipmentId);
                table.Rows.Add(new[]
                {
                    request.ReportedAt.ToShortDateString(),
                    item == null ? "-" : item.AssetTag,
                    item == null ? "Unknown equipment" : item.Name,
                    request.IssueDescription ?? string.Empty,
                    string.IsNullOrWhiteSpace(request.WorkPerformed) ? "-" : request.WorkPerformed,
                    string.IsNullOrWhiteSpace(request.Vendor) ? "-" : request.Vendor,
                    SpaceOut(request.Status.ToString()),
                    Date(request.CompletedDate),
                    request.Cost.ToString("N2", CultureInfo.CurrentCulture)
                });
            }

            decimal total = history.Where(item => item.Status != MaintenanceStatus.Cancelled).Sum(item => item.Cost);
            if (history.Count > 0)
            {
                table.Rows.Add(new[] { "Total", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, total.ToString("N2", CultureInfo.CurrentCulture) });
            }
            table.Summary = history.Count + " work order(s)  |  Total cost (excluding cancelled): " + total.ToString("N2", CultureInfo.CurrentCulture);
            return table;
        }
    }
}
