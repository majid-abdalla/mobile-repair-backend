using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class RepairController : ControllerBase
    {
        private readonly IRepairService _repairService;

        public RepairController(IRepairService repairService)
        {
            _repairService = repairService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? status,
            [FromQuery] int? customerId,
            [FromQuery] int? technicianId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _repairService.GetAllAsync(status, customerId, technicianId, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _repairService.GetByIdAsync(id);
            return Ok(result);
        }

        //[HttpPost]
        ////[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> Create([FromBody] RepairCreateDto dto)
        //{
        //    var registeredByUserId = GetCurrentUserId();
        //    var result = await _repairService.CreateAsync(dto, registeredByUserId);
        //    return CreatedAtAction(nameof(GetById), new { id = result.RepairId }, result);
        //}

        //[HttpPost]
        //// [Authorize(Roles = "Admin")]   ← comment-garee
        //public async Task<IActionResult> Create([FromBody] RepairCreateDto dto)
        //{
        //    var registeredByUserId = 1; // ku meel gaar ah — UserId admin-ka
        //    var result = await _repairService.CreateAsync(dto, registeredByUserId);
        //    return CreatedAtAction(nameof(GetById), new { id = result.RepairId }, result);
        //}

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RepairCreateDto dto)
        {
            var registeredByUserId = 6; // UserId jira database-ka
            var result = await _repairService.CreateAsync(dto, registeredByUserId);
            return CreatedAtAction(nameof(GetById), new { id = result.RepairId }, result);
        }


        [HttpPut("{id}/issue-description")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateIssueDescription(int id, [FromBody] RepairUpdateIssueDto dto)
        {
            var result = await _repairService.UpdateIssueDescriptionAsync(id, dto);
            return Ok(result);
        }

        [HttpPatch("{id}/technician")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignTechnician(int id, [FromBody] RepairAssignTechnicianDto dto)
        {
            var result = await _repairService.AssignTechnicianAsync(id, dto);
            return Ok(result);
        }

        [HttpPatch("{id}/status")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] RepairStatusUpdateDto dto)
        {
            var result = await _repairService.UpdateStatusAsync(id, dto);
            return Ok(result);
        }

        [HttpPatch("{id}/costs")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCosts(int id, [FromBody] RepairUpdateCostsDto dto)
        {
            var result = await _repairService.UpdateCostsAsync(id, dto);
            return Ok(result);
        }

        //private int GetCurrentUserId()
        //{
        //    var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    return int.Parse(userIdClaim!);
        //}
    }
}