using Microsoft.AspNetCore.Mvc;
using SmartFarm.Services.Interfaces;

[Route("api/[controller]")]
[ApiController]
public class ImageController : ControllerBase
{
    private readonly IImageService _imageService;

    public ImageController(IImageService imageService)
    {
        _imageService = imageService;
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> Analyze([FromForm] IFormFile image)
    {
        if (image == null)
            return BadRequest("Please upload an image.");

        var result = await _imageService.AnalyzeImage(image);

        return Ok(result);
    }
}