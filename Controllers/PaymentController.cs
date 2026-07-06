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
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] string? paymentMethod,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _paymentService.GetAllAsync(fromDate, toDate, paymentMethod, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _paymentService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpGet("repair/{repairId}")]
        public async Task<IActionResult> GetByRepairId(int repairId)
        {
            var result = await _paymentService.GetByRepairIdAsync(repairId);
            return Ok(result);
        }

        [HttpGet("repair/{repairId}/balance")]
        public async Task<IActionResult> GetBalance(int repairId)
        {
            var result = await _paymentService.GetBalanceAsync(repairId);
            return Ok(result);
        }

        //[HttpPost]
        ////[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> Create([FromBody] PaymentCreateDto dto)
        //{
        //    var receivedByUserId = GetCurrentUserId();
        //    var result = await _paymentService.CreateAsync(dto, receivedByUserId);
        //    return CreatedAtAction(nameof(GetById), new { id = result.PaymentId }, result);
        //}

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PaymentCreateDto dto)
        {
            var receivedByUserId = 6; // ku meel gaar ah — UserId admin-ka
            var result = await _paymentService.CreateAsync(dto, receivedByUserId);
            return CreatedAtAction(nameof(GetById), new { id = result.PaymentId }, result);
        }
        //private int GetCurrentUserId()
        //{
        //    var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    return int.Parse(userIdClaim!);
        //}
    }
}