using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QrSystem.Application.DTOs;
using QrSystem.Application.Interfaces;

namespace QrSystem.API.Controllers;

[ApiController]
[Route("api/qrcodes")]
[Authorize]
public class QrCodesController : ControllerBase
{
    private readonly IQrCodeService _qrService;
    private readonly IQrGeneratorService _generator;

    public QrCodesController(IQrCodeService qrService, IQrGeneratorService generator)
    {
        _qrService = qrService;
        _generator = generator;
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _qrService.GetAllAsync(UserId);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _qrService.GetByIdAsync(id, UserId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] QrCodeCreateRequest request)
    {
        var result = await _qrService.CreateAsync(request, UserId);
        return result.Success ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] QrCodeUpdateRequest request)
    {
        var result = await _qrService.UpdateAsync(id, request, UserId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _qrService.DeleteAsync(id, UserId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("download/{id:guid}")]
    public async Task<IActionResult> Download(Guid id, [FromQuery] string format = "png")
    {
        var result = await _qrService.DownloadAsync(id, UserId, format);
        if (!result.Success) return NotFound(result);

        var contentType = format == "svg" ? "image/svg+xml" : "image/png";
        return File(result.Data!, contentType, $"qrcode-{id}.{format}");
    }

    [HttpPost("scan")]
    [AllowAnonymous]
    public async Task<IActionResult> Scan([FromBody] ScanRequest request)
    {
        var result = await _qrService.ScanAsync(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("decrypt")]
    public async Task<IActionResult> Decrypt([FromBody] DecryptRequest request)
    {
        var result = await _qrService.DecryptPayloadAsync(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("preview/{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> Preview(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var uid = userId != null ? Guid.Parse(userId) : Guid.Empty;
        var result = await _qrService.GetStandardContentAsync(id, uid);
        if (!result.Success) return NotFound(result);

        var base64 = _generator.GenerateBase64(result.Data!);
        return Ok(new ApiResponse<string>(true, "Preview ready.", $"data:image/png;base64,{base64}"));
    }
}
