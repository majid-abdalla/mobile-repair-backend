using System;

namespace MobileRepairMangmentSystem.DTOs
{
    public class DeviceModelCreateDto
    {
        public int BrandId { get; set; }
        public string ModelName { get; set; } = string.Empty;
    }

    public class DeviceModelUpdateDto
    {
        public int BrandId { get; set; }
        public string ModelName { get; set; } = string.Empty;
    }

    public class DeviceModelResponseDto
    {
        public int ModelId { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}