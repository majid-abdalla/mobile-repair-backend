using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize] // requires a valid JWT for every action in this controller
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _customerService.GetAllAsync(search, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _customerService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
        {
            var result = await _customerService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.CustomerId }, result);
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerUpdateDto dto)
        {
            var result = await _customerService.UpdateAsync(id, dto);
            return Ok(result);
        }

        //[HttpPatch("{id}/status")]
        ////[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> SetActiveStatus(int id, [FromQuery] bool isActive)
        //{
        //    await _customerService.SetActiveStatusAsync(id, isActive);
        //    return Ok(new { message = $"Customer {(isActive ? "activated" : "deactivated")} successfully." });
        //}

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _customerService.SetActiveStatusAsync(id, false); 
            return Ok(new { message = "Customer deleted successfully." });
        }
    }
}