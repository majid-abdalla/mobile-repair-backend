using System;

namespace MobileRepairMangmentSystem.DTOs
{
    public class DeviceBrandCreateDto
    {
        public string BrandName { get; set; } = string.Empty;
    }

    public class DeviceBrandUpdateDto
    {
        public string BrandName { get; set; } = string.Empty;
    }

    public class DeviceBrandResponseDto
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}