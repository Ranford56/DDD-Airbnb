using DDD_AIRBNB.Application.HostServices;
using DDD_AIRBNB.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DDD_AIRBNB.Api.Controllers.HostServices
{
    [ApiController]
    [Route("api/[controller]")]
    public class HostsController : ControllerBase
    {
        private readonly HostService _service;

        public HostsController(HostService service)
        {
            _service = service;
        }

        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateHostCommand command)
        {
            try
            {
                var host = await _service.CreateAsync(command);
                return CreatedAtAction(nameof(Get), new { id = host.Id }, host);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var host = await _service.GetByIdAsync(id);
            if (host == null) return NotFound();
            return Ok(host);
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var hosts = await _service.GetAllAsync();
            return Ok(hosts);
        }

        
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateHostCommand command)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, command);
                return Ok(updated);
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }
    }
}
