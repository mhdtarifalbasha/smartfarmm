using Microsoft.AspNetCore.Mvc;
using SmartFarm.Models;
using SmartFarm.Services.Interfaces;

namespace SmartFarm.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlantsController : ControllerBase
    {
      private readonly IPlantService _plantService;
        public PlantsController(IPlantService plantService)
        {
            _plantService = plantService;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetPlants(int userId)
        {
            var plants = await _plantService.GetUserPlant(userId);
            return Ok(plants);
        }

        [HttpPost]
        public async Task<IActionResult> AddPlant(Plant plant)
        {
            var created =await _plantService.AddPlantAsync(plant);
            return Ok(created);
        }
    }
}
