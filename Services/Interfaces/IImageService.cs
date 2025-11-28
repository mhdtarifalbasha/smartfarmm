using SmartFarm.DTOs;
using SmartFarm.Models;

namespace SmartFarm.Services.Interfaces;

public interface IImageService
{
    Task<AiPredictDto> AnalyzeImage(IFormFile imageFile);
}