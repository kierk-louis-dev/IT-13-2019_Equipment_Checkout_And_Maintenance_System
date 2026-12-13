using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public sealed class ReportTable
    {
        public string Title;
        public string[] Headers;
        public float[] Weights;
        public int[] NumericColumns = new int[0];
        public readonly List<string[]> Rows = new List<string[]>();
        public string Summary = string.Empty;
        public string EmptyMessage = "No data to show for this report yet.";
    }

    /// <summary>Null means "do not filter on this".</summary>
    public sealed class ReportFilter
    {
        public DateTime? From;
        public DateTime? To;
        public int? CategoryId;
        public int? LocationId;
        public string Status;

        public bool ValidDates => !From.HasValue || !To.HasValue || From.Value.Date <= To.Value.Date;

        public bool Matches(Equipment item)
        {
            if (item == null)
                return CategoryId == null && LocationId == null;
            return (CategoryId == null || item.CategoryId == CategoryId) && (LocationId == null || item.LocationId == LocationId);
        }

        public bool InRange(DateTime date)
        {
            return (From == null || date.Date >= From.Value.Date) && (To == null || date.Date <= To.Value.Date);
        }
    }
}
