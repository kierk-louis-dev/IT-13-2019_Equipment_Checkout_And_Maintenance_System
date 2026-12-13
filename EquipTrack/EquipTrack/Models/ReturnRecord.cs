using System;
using System.Collections.Generic;

namespace EquipTrack.Models
{
    public sealed class ReturnRecord
    {
        public int ReturnRecordId { get; set; }
        public int CheckoutId { get; set; }
        public int? ReceivedByUserId { get; set; }
        public string ReceiptText { get; set; }
        public DateTime ReturnedAt { get; set; } = DateTime.Now;
        public EquipmentCondition ReturnedCondition { get; set; }
        public string IssueType { get; set; }
        public string MissingAccessories { get; set; }
        public string Notes { get; set; }
        public string PhotoPath { get; set; }
        public bool RequiresMaintenance { get; set; }
        public List<ReturnItemAssessment> Items { get; set; } = new List<ReturnItemAssessment>();
    }
}
