using System;

namespace MobileRepairMangmentSystem.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int RepairId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; 
        public DateTime PaymentDate { get; set; }
        public int ReceivedBy { get; set; }
        public string? ReceivedByName { get; set; }
    }
}