using Microsoft.AspNetCore.Mvc;
using QrSystem.Application.Interfaces;
using QrSystem.Domain.Entities;

namespace QrSystem.API.Controllers;

[ApiController]
[Route("track")]
public class TrackingController : ControllerBase
{
    private readonly IQrCodeRepository _qrRepo;

    public TrackingController(IQrCodeRepository qrRepo)
    {
        _qrRepo = qrRepo;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Track(Guid id)
    {
        var code = await _qrRepo.GetByIdAsync(id);
        if (code == null || !code.IsActive)
            return NotFound("QR code not found or inactive.");

        // Log the scan
        var log = new QrScanLog
        {
            QrCodeId = code.Id,
            DeviceInfo = Request.Headers.UserAgent.ToString(),
            UserAgent = Request.Headers.UserAgent.ToString(),
            IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };
        await _qrRepo.LogScanAsync(log);

        // Extract the actual URL from the payload and redirect
        try
        {
            var payload = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(code.PayloadJson);
            if (payload.TryGetProperty("value", out var value))
            {
                var url = value.GetString();
                if (!string.IsNullOrEmpty(url))
                    return Redirect(url);
            }
        }
        catch { }

        return Redirect("/");
    }
}
