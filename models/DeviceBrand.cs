using System;

namespace MobileRepairMangmentSystem.Models
{
    public class DeviceBrand
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}