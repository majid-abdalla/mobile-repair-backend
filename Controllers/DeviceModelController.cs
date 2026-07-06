using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class DeviceModelController : ControllerBase
    {
        private readonly IDeviceModelService _modelService;

        public DeviceModelController(IDeviceModelService modelService)
        {
            _modelService = modelService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? brandId,
            [FromQuery] bool includeInactive = false)
        {
            var result = await _modelService.GetAllAsync(brandId, includeInactive);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _modelService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] DeviceModelCreateDto dto)
        {
            var result = await _modelService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.ModelId }, result);
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] DeviceModelUpdateDto dto)
        {
            var result = await _modelService.UpdateAsync(id, dto);
            return Ok(result);
        }

        [HttpPatch("{id}/status")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetActiveStatus(int id, [FromQuery] bool isActive)
        {
            await _modelService.SetActiveStatusAsync(id, isActive);
            return Ok(new { message = $"Device model {(isActive ? "activated" : "deactivated")} successfully." });
        }
    }
}