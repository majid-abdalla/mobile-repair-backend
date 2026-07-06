using System;

namespace MobileRepairMangmentSystem.DTOs
{
    public class RepairCreateDto
    {
        public int CustomerId { get; set; }
        public int ModelId { get; set; }
        public string IssueDescription { get; set; } = string.Empty;
        public decimal? EstimatedCost { get; set; }
    }

    public class RepairUpdateIssueDto
    {
        public string IssueDescription { get; set; } = string.Empty;
    }

    public class RepairAssignTechnicianDto
    {
        public int TechnicianId { get; set; }
    }

    public class RepairStatusUpdateDto
    {
        public string Status { get; set; } = string.Empty;
    }

    public class RepairUpdateCostsDto
    {
        public decimal? EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
    }

    public class RepairResponseDto
    {
        public int RepairId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int ModelId { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int? TechnicianId { get; set; }
        public string? TechnicianName { get; set; }
        public int RegisteredBy { get; set; }
        public decimal? EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
        public DateTime ReceivedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}