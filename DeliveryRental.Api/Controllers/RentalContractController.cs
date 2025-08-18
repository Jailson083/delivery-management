using DeliveryRental.Application.DTOs.RentalContract;
using DeliveryRental.Application.DTOs.Rentals;
using DeliveryRental.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RentalContractController : ControllerBase
{
    private readonly IRentalContractService _service;
    private readonly ILogger<RentalContractController> _logger;

    public RentalContractController(IRentalContractService service, ILogger<RentalContractController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RentalContractRequest request)
    {
        try
        {
            _logger.LogInformation("Creating rental contract for driver {DriverId} and motorcycle {MotoId}",
                request.DeliveryDriverId, request.MotorcycleId);

            var contract = await _service.CreateAsync(
                request.DeliveryDriverId,
                request.MotorcycleId,
                request.StartDate,
                request.Plan);

            return CreatedAtAction(nameof(GetById), new { id = contract.Id }, contract);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request data when creating contract");
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation when creating contract");
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/finalize")]
    public async Task<IActionResult> Finalize(Guid id, [FromBody] FinalizeRentalContractRequest request)
    {
        try
        {
            _logger.LogInformation("Finalizing rental contract with ID: {Id}", id);
            var contract = await _service.FinalizeAsync(id, request.ReturnDate);
            return Ok(contract);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Contract not found");
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        _logger.LogInformation("Fetching rental contract with ID: {Id}", id);
        var contract = await _service.GetByIdAsync(id);
        if (contract == null)
        {
            _logger.LogWarning("Rental contract with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(contract);
    }
}
