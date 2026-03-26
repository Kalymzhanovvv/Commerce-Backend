using CommerceBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommerceBackend.Controllers;
//[Authorize]
[Route("api/[controller]")]
[ApiController]
public class DownloadController : ControllerBase
{
    public readonly DownloadService _downloadService;
    public DownloadController(DownloadService downloadService)
    {
        _downloadService = downloadService;
    }
    
    [HttpPost("audio")]
    public async Task<IActionResult> DownloadVideo(string? url)
    {
        if (url is null)
        {
            return BadRequest();
        }
        
        var filePath = await _downloadService.DownloadVideo(url);

        if (string.IsNullOrEmpty(filePath))
        {
            return BadRequest();
        }
        
        return PhysicalFile(
            filePath,
            "audio/mpeg",
            Path.GetFileName(filePath)
            );
    }
}