using DDD_AIRBNB.Application.AccommodationServices;
using DDD_AIRBNB.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using DDD_AIRBNB.Domain.Entities;

namespace DDD_AIRBNB.Api.Controllers.AccomodatoinServices
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccommodationsController : ControllerBase
    {
        private readonly CreateAccommodationService _service;

        
        public AccommodationsController(CreateAccommodationService service)
        {
            _service = service;
        }

        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccommodationCommand command)
        {
            try
            {
                var accommodation = await _service.ExecuteAsync(command);

                return CreatedAtAction(nameof(Get), new { id = accommodation.Id }, accommodation);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ocurrio un error", details = ex.Message });
            }
        }

        
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var accommodation = await _service.GetByIdAsync(id);
            if (accommodation == null) return NotFound();
            return Ok(accommodation);
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        
        [HttpPut("{id:guid}/address")]
        public async Task<IActionResult> SetAddress(Guid id, [FromBody] Address address)
        {
            try
            {
                await _service.SetAddressAsync(id, address);
                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
        [HttpDelete("{id:guid}/address")]
        public async Task<IActionResult> ClearAddress(Guid id)
        {
            try
            {
                await _service.ClearAddressAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
        }

        
        [HttpPut("{id:guid}/details")]
        public async Task<IActionResult> SetDetails(Guid id, [FromBody] AccommodationDetails details)
        {
            try
            {
                await _service.SetDetailsAsync(id, details);
                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
        [HttpPut("{id:guid}/host")]
        public async Task<IActionResult> ChangeHost(Guid id, [FromBody] Guid hostId)
        {
            try
            {
                await _service.ChangeHostAsync(id, hostId);
                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
        [HttpPost("{id:guid}/ratings")]
        public async Task<IActionResult> AddRating(Guid id, [FromBody] double rating)
        {
            try
            {
                await _service.AddRatingAsync(id, rating);
                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
