using Microsoft.AspNetCore.Mvc;
using EventManagement.Api.Models;

namespace EventManagement.Api.Controllers
{
    [ApiController]
    [Route("api/events/{eventId}/registrations")]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _service;

        public RegistrationsController(IRegistrationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Register(Guid eventId, [FromQuery] Guid userId)
        {
            var registration = await _service.CreateAsync(eventId, userId);
            return Ok(registration);
        }
    }
}