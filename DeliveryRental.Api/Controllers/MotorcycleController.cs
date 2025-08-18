using Application.DTOs.Motorcycles;
using Application.DTOs.Requests;
using DeliveryRental.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MotorcycleController : ControllerBase
{
    private readonly IMotorcycleService _motorcycleService;
    private readonly ILogger<MotorcycleController> _logger;

    public MotorcycleController(IMotorcycleService motorcycleService, ILogger<MotorcycleController> logger)
    {
        _motorcycleService = motorcycleService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMotorcycleRequest request)
    {
        try
        {
            var result = await _motorcycleService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning(ex, "Conflict creating motorcycle");
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Bad request creating motorcycle");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? plate)
    {
        _logger.LogInformation("Fetching all motorcycles{Filter}",
            plate != null ? $" with plate filter: {plate}" : "");

        var motorcycles = await _motorcycleService.GetAllAsync(plate);
        return Ok(motorcycles);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        _logger.LogInformation("Fetching motorcycle with ID: {Id}", id);
        var motorcycle = await _motorcycleService.GetByIdAsync(id);
        if (motorcycle == null)
        {
            _logger.LogWarning("Motorcycle with ID {Id} not found", id);
            return NotFound();
        }

        return Ok(motorcycle);
    }

    [HttpPut("{id}/plate")]
    public async Task<IActionResult> UpdatePlate(Guid id, [FromBody] UpdateMotorcyclePlateRequest request)
    {
        try
        {
            _logger.LogInformation("Updating plate of motorcycle ID {Id} to {Plate}", id, request.NewPlate);
            await _motorcycleService.UpdatePlateAsync(id, request);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Motorcycle not found when updating plate");
            return NotFound(new { message = ex.Message });
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning(ex, "Conflict updating motorcycle plate");
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Attempting to delete motorcycle with ID: {Id}", id);
        try
        {
            var deleted = await _motorcycleService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Cannot delete motorcycle with rentals. ID: {Id}", id);
            return Conflict(new { message = ex.Message }); 
        }
    }

    [HttpGet("plate/{plate}")]
    public async Task<ActionResult<MotorcycleResponse>> GetByPlateAsync(string plate)
    {
        _logger.LogInformation("Searching motorcycle with plate: {Plate}", plate);
        var result = await _motorcycleService.GetByPlateAsync(plate);
        if (result == null)
        {
            _logger.LogWarning("Motorcycle with plate {Plate} not found", plate);
            return NotFound("Motorcycle not found with this plate.");
        }

        return Ok(result);
    }
}
