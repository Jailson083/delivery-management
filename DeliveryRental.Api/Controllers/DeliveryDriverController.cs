using DeliveryRental.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class DeliveryDriverController : ControllerBase
{
    private readonly IDeliveryDriverService _service;
    private readonly ILogger<DeliveryDriverController> _logger;

    public DeliveryDriverController(IDeliveryDriverService service, ILogger<DeliveryDriverController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDeliveryDriverRequest request)
    {
        _logger.LogInformation("Creating delivery driver with CNH: {Cnh}", request.CnhNumber);
        var result = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Retrieving all delivery drivers");
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        _logger.LogInformation("Retrieving delivery driver with ID: {Id}", id);
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            _logger.LogWarning("Driver with ID {Id} not found", id);
            return NotFound("Driver not found.");
        }

        return Ok(result);
    }
}
