using System;

namespace MobileRepairMangmentSystem.Models
{
    public class Repair
    {
        public int RepairId { get; set; }
        public int CustomerId { get; set; }
        public int ModelId { get; set; }
        public string IssueDescription { get; set; } = string.Empty;
        public string Status { get; set; }  //"Received"; 
        public int? TechnicianId { get; set; }
        public int RegisteredBy { get; set; }
        public decimal? EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
        public DateTime ReceivedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string? CustomerName { get; set; }
        public string? ModelName { get; set; }
        public string? TechnicianName { get; set; }
    }
}