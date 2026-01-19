using DDD_AIRBNB.Application.ValueObjects;
using DDD_AIRBNB.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Api.Controllers.ValueObjects
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccommodationDetailsController : ControllerBase
    {
        private readonly IValueObjectRepository<AccommodationDetails> _repo;

        public AccommodationDetailsController(IValueObjectRepository<AccommodationDetails> repo)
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
