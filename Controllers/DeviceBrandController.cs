using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class DeviceBrandController : ControllerBase
    {
        private readonly IDeviceBrandService _brandService;

        public DeviceBrandController(IDeviceBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false)
        {
            var result = await _brandService.GetAllAsync(includeInactive);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _brandService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] DeviceBrandCreateDto dto)
        {
            var result = await _brandService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.BrandId }, result);
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] DeviceBrandUpdateDto dto)
        {
            var result = await _brandService.UpdateAsync(id, dto);
            return Ok(result);
        }

        [HttpPatch("{id}/status")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetActiveStatus(int id, [FromQuery] bool isActive)
        {
            await _brandService.SetActiveStatusAsync(id, isActive);
            return Ok(new { message = $"Device brand {(isActive ? "activated" : "deactivated")} successfully." });
        }
    }
}