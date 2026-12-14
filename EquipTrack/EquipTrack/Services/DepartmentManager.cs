using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    /// <summary>The departments / classes a borrower can belong to. Only an administrator can change the list.</summary>
    public sealed class DepartmentManager
    {
        /// <summary>The list a new installation starts with.</summary>
        public static readonly string[] DefaultNames =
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
        };

        public const int MaxNameLength = 100;

        public IList<Department> GetAll()
        {
            return RepositoryFactory.Departments.GetAll().OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public IList<string> GetNames()
        {
            return GetAll().Select(item => item.Name).ToList();
        }

        public bool Add(string name, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error))
                return false;

            string clean = string.Join(" ", (name ?? string.Empty).Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
            if (clean.Length == 0)
            {
                error = "Enter a department or class name.";
                return false;
            }
            if (clean.Length > MaxNameLength)
            {
                error = "A department or class name can have at most " + MaxNameLength + " characters.";
                return false;
            }
            if (GetAll().Any(item => string.Equals(item.Name, clean, StringComparison.OrdinalIgnoreCase)))
            {
                error = "That department or class already exists.";
                return false;
            }
            return ServiceGuard.Save(() => RepositoryFactory.Departments.Add(new Department { Name = clean }),
                "The department", out error);
        }

        /// <summary>Removes a department. It cannot be removed while a borrower still belongs to it.</summary>
        public bool Remove(int id, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error))
                return false;

            Department item = RepositoryFactory.Departments.GetById(id);
            if (item == null)
            {
                error = "Select a department or class first.";
                return false;
            }

            int members = RepositoryFactory.Borrowers.GetAll().Count(borrower =>
                string.Equals((borrower.DepartmentOrClass ?? string.Empty).Trim(), item.Name, StringComparison.OrdinalIgnoreCase));
            if (members > 0)
            {
                error = "\"" + item.Name + "\" is still used by " + members + (members == 1 ? " borrower" : " borrowers") +
                    ". Move them to another department first, then remove it.";
                return false;
            }
            return ServiceGuard.Save(() => RepositoryFactory.Departments.Delete(id), "The department", out error);
        }
    }
}
