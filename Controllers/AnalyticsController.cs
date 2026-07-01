using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QrSystem.Application.Interfaces;

namespace QrSystem.API.Controllers;

[ApiController]
[Route("api/analytics")]
[Authorize]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;
    public AnalyticsController(IAnalyticsService analyticsService) => _analyticsService = analyticsService;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _analyticsService.GetSummaryAsync(UserId);
        return Ok(result);
    }

    [HttpGet("total-scans")]
    public async Task<IActionResult> GetTotalScans()
    {
        var result = await _analyticsService.GetTotalScansAsync(UserId);
        return Ok(result);
    }

    [HttpGet("daily-scans")]
    public async Task<IActionResult> GetDailyScans([FromQuery] int days = 30)
    {
        var result = await _analyticsService.GetDailyScansAsync(UserId, days);
        return Ok(result);
    }

    [HttpGet("top-qrcodes")]
    public async Task<IActionResult> GetTopQrCodes([FromQuery] int top = 10)
    {
        var result = await _analyticsService.GetTopQrCodesAsync(UserId, top);
        return Ok(result);
    }
}
