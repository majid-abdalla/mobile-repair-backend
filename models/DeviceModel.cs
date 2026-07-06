using System;

namespace MobileRepairMangmentSystem.Models
{
    public class DeviceModel
    {
        public int ModelId { get; set; }
        public int BrandId { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? BrandName { get; set; }
    }
}