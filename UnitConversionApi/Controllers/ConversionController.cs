using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Interfaces;
using UnitConversionApi.Models;

namespace UnitConversionApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _service;

    public ConversionController(IConversionService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Convert(ConversionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FromUnit))
            return BadRequest("FromUnit is required.");

        if (string.IsNullOrWhiteSpace(request.ToUnit))
            return BadRequest("ToUnit is required.");

        try
        {
            var result = _service.Convert(
                request.FromUnit,
                request.ToUnit,
                request.Value);

            return Ok(new
            {
                request.Value,
                request.FromUnit,
                request.ToUnit,
                Result = result
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }
}