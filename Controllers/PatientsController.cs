using APBD8.DTOs;
using APBD8.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD8.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IDbService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search, CancellationToken cancellationToken)
    {
        return Ok(await service.GetPatientsAsync(search, cancellationToken));
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed([FromRoute] string pesel, [FromBody] CreateBedAssignmentRequest request, CancellationToken cancellationToken)
    {
        await service.AssignBedAsync(pesel, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created);
    }
}