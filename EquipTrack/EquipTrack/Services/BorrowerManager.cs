using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public sealed class BorrowerManager
    {
        public static IReadOnlyList<string> Departments { get; } = Array.AsReadOnly(new[]
        {
            "Department of Accounting Education (DAE)",
            "Department of Arts and Sciences Education (DASE)",
            "Department of Business Administration Education (DBAE)",
            "Department of Criminal Justice Education (DCJE)",
            "Department of Engineering Education (DEE)",
            "Department of Hospitality Education (DHE)",
            "Department of Teacher Education (DTE)",
            "Department of Computing Education (DCE)",
            "Graduate School (GS)"
        });

        public IList<Borrower> GetAll()
        {
            return RepositoryFactory.Borrowers.GetAll();
        }

        public Borrower GetById(int borrowerId)
        {
            return RepositoryFactory.Borrowers.GetById(borrowerId);
        }

        public Borrower Find(string code)
        {
            return RepositoryFactory.Borrowers.FindByCode(code);
        }

        public int ActiveCheckoutCount(int borrowerId)
        {
            return RepositoryFactory.Checkouts.GetActive().Count(checkout => checkout.BorrowerId == borrowerId);
        }

        public int EffectiveBorrowingLimit(Borrower borrower)
        {
            if (borrower == null)
                return 0;

            int maximum = new PolicyManager().Get().DefaultBorrowingLimit;
            if (maximum == 0)
                return borrower.BorrowingLimit;
            return borrower.BorrowingLimit == 0 ? maximum : Math.Min(borrower.BorrowingLimit, maximum);
        }

        public bool IsEligibleForCheckout(Borrower borrower)
        {
            if (borrower == null || !borrower.IsActive || !borrower.IsEligible)
                return false;

            int limit = EffectiveBorrowingLimit(borrower);
            return limit == 0 || ActiveCheckoutCount(borrower.BorrowerId) < limit;
        }

        public const string CodePrefix = "BRW-";

        /// <summary>The next free borrower ID (BRW-1001, BRW-1002, ...), shown to the user instead of being typed.</summary>
        public string NextBorrowerCode()
        {
            int highest = 1000;
            foreach (Borrower borrower in GetAll())
            {
                Match match = Regex.Match(borrower.BorrowerCode ?? string.Empty, "^" + CodePrefix + "(\\d+)$", RegexOptions.IgnoreCase);
                int number;
                if (match.Success && int.TryParse(match.Groups[1].Value, out number) && number > highest)
                    highest = number;
            }
            return CodePrefix + (highest + 1);
        }

        /// <summary>
        /// Borrower names are stored as "Last name, First name, Middle name". Last and first names are
        /// required; the middle name is optional. Extra spaces are tidied up.
        /// </summary>
        public static bool TryComposeName(string lastName, string firstName, string middleName, out string fullName, out string error)
        {
            fullName = null;
            string last = CollapseSpaces(lastName);
            string first = CollapseSpaces(firstName);
            string middle = CollapseSpaces(middleName);
            if (last.Length == 0 || first.Length == 0)
                error = "Enter the borrower's last name and first name.";
            else if (last.Contains(",") || first.Contains(",") || middle.Contains(","))
                error = "Names cannot contain commas.";
            else
                error = null;
            if (error != null)
                return false;

            fullName = last + ", " + first + (middle.Length > 0 ? ", " + middle : string.Empty);
            return true;
        }

        /// <summary>Splits a stored name back into its three parts (the middle name may be empty).</summary>
        public static void SplitName(string fullName, out string lastName, out string firstName, out string middleName)
        {
            string[] parts = (fullName ?? string.Empty).Split(',');
            lastName = parts.Length > 0 ? parts[0].Trim() : string.Empty;
            firstName = parts.Length > 1 ? parts[1].Trim() : string.Empty;
            middleName = parts.Length > 2 ? string.Join(" ", parts.Skip(2).Select(part => part.Trim())).Trim() : string.Empty;
        }

        /// <summary>Checks a stored name and tidies its spacing. Accepts "Last, First" or "Last, First, Middle".</summary>
        public static bool TryNormalizeName(string fullName, out string normalized)
        {
            normalized = null;
            if (string.IsNullOrWhiteSpace(fullName) || fullName.Split(',').Length > 3)
                return false;

            string last, first, middle, error;
            SplitName(fullName, out last, out first, out middle);
            return TryComposeName(last, first, middle, out normalized, out error);
        }

        private static string CollapseSpaces(string text)
        {
            return string.Join(" ", text.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>Registers or edits a borrower. Eligibility only changes through Suspend and Reinstate.</summary>
        public bool Save(Borrower edited, out string error)
        {
            error = null;
            string normalizedName = null;
            int maximumBorrowingLimit = new PolicyManager().Get().DefaultBorrowingLimit;
            if (edited == null || string.IsNullOrWhiteSpace(edited.BorrowerCode) ||
                string.IsNullOrWhiteSpace(edited.FullName) || string.IsNullOrWhiteSpace(edited.DepartmentOrClass))
                error = "Borrower ID, full name, and department/class are required.";
            else if (!Departments.Contains(edited.DepartmentOrClass))
                error = "Select a department from the list.";
            else if (!TryNormalizeName(edited.FullName, out normalizedName))
                error = "Enter the full name as: Last name, First name, Middle name (example: Dela Cruz, Juan, Santos).";
            else if (edited.BorrowingLimit < 0)
                error = "Borrowing limit cannot be negative.";
            else if (maximumBorrowingLimit > 0 &&
                (edited.BorrowingLimit < 1 || edited.BorrowingLimit > maximumBorrowingLimit))
                error = "Borrowing limit must be between 1 and the administrator's maximum of " + maximumBorrowingLimit + ".";
            else
            {
                Borrower duplicate = Find(edited.BorrowerCode.Trim());
                if (duplicate != null && duplicate.BorrowerId != edited.BorrowerId)
                    error = "That borrower ID is already in use.";
            }
            if (error != null)
                return false;

            Borrower target = edited.BorrowerId == 0 ? new Borrower() : GetById(edited.BorrowerId);
            if (target == null)
            {
                error = "That borrower no longer exists.";
                return false;
            }
            target.BorrowerCode = edited.BorrowerCode.Trim();
            target.FullName = normalizedName;
            target.DepartmentOrClass = edited.DepartmentOrClass.Trim();
            target.ContactNumber = (edited.ContactNumber ?? string.Empty).Trim();
            target.BorrowingLimit = edited.BorrowingLimit;
            target.IsActive = edited.IsActive;

            bool saved = ServiceGuard.Save(() =>
            {
                if (target.BorrowerId == 0)
                    RepositoryFactory.Borrowers.Add(target);
                else
                    RepositoryFactory.Borrowers.Update(target);
            }, "The borrower", out error);
            if (saved)
                edited.BorrowerId = target.BorrowerId;
            return saved;
        }

        public bool Suspend(int borrowerId, string reason, out string error)
        {
            return ChangeEligibility(borrowerId, false, reason, out error);
        }

        public bool Reinstate(int borrowerId, string reason, out string error)
        {
            return ChangeEligibility(borrowerId, true, reason, out error);
        }

        public IList<string> StandingHistory(Borrower borrower)
        {
            return RepositoryFactory.Borrowers.StandingHistory(borrower);
        }

        private bool ChangeEligibility(int borrowerId, bool eligible, string reason, out string error)
        {
            error = null;
            Borrower borrower = GetById(borrowerId);
            if (borrower == null)
                error = "Select a borrower first.";
            else if (string.IsNullOrWhiteSpace(reason))
                error = "A reason is required.";
            else if (borrower.IsEligible == eligible)
                error = eligible ? "This borrower is not suspended." : "This borrower is already suspended.";
            if (error != null)
                return false;

            DateTime now = DateTime.Now;
            borrower.IsEligible = eligible;
            borrower.SuspendedAt = eligible ? (DateTime?)null : now;
            borrower.SuspendedByUserId = eligible ? (int?)null : Session.CurrentUserId;
            return ServiceGuard.Save(() => RepositoryFactory.Borrowers.ChangeStanding(borrower, Session.CurrentUserId, now,
                reason.Trim().Replace("\r", " ").Replace("\n", " ")), "The change", out error);
        }

        public IList<Checkout> CheckoutHistory(int borrowerId)
        {
            return RepositoryFactory.Checkouts.GetAll().Where(item => item.BorrowerId == borrowerId)
                .OrderByDescending(item => item.CheckoutDate).ToList();
        }

        public IList<DamageReport> UnresolvedDamage(int borrowerId)
        {
            var checkoutIds = new HashSet<int>(CheckoutHistory(borrowerId).Select(item => item.CheckoutId));
            return RepositoryFactory.DamageReports.GetAll().Where(report => !report.Resolved &&
                report.Status != "Resolved" && report.CheckoutId.HasValue && checkoutIds.Contains(report.CheckoutId.Value)).ToList();
        }

        public IList<Reservation> ActiveReservations(int borrowerId)
        {
            return RepositoryFactory.Reservations.GetAll().Where(item => item.BorrowerId == borrowerId &&
                (item.Status == ReservationStatus.Pending || item.Status == ReservationStatus.Confirmed ||
                 item.Status == ReservationStatus.Waitlisted)).OrderBy(item => item.PickupDate).ToList();
        }
    }
}
