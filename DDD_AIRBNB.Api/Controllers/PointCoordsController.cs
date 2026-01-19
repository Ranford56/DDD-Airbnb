namespace DDD_AIRBNB.Api.Controllers
{
    using DDD_AIRBNB.Application.ValueObjects;
    using DDD_AIRBNB.Domain.ValueObjects;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("api/[controller]")]
    public class PointCoordsController : ControllerBase
    {
        private readonly IValueObjectRepository<PointCoords> _repo;

        public PointCoordsController(IValueObjectRepository<PointCoords> repo)
        {
            _repo = repo;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _repo.GetAllAsync();
            return Ok(items);
        }
    }
}
