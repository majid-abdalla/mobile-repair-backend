using System;

namespace MobileRepairMangmentSystem.DTOs
{
    public class PaymentCreateDto
    {
        public int RepairId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
    }

    public class PaymentResponseDto
    {
        public int PaymentId { get; set; }
        public int RepairId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public int ReceivedBy { get; set; }
        public string? ReceivedByName { get; set; }
    }

    public class RepairBalanceDto
    {
        public int RepairId { get; set; }
        public decimal? TotalCost { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal? Balance { get; set; }
    }
}