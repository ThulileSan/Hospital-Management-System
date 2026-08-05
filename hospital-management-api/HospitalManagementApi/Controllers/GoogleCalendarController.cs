using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Application.Interfaces;

namespace HospitalManagementApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class GoogleCalendarController : ControllerBase
    {
        private readonly IGoogleCalendarService _googleCalendarService;

        public GoogleCalendarController(IGoogleCalendarService googleCalendarService)
        {
            _googleCalendarService = googleCalendarService;
        }

        [HttpGet("connect/{doctorId}")]
        public IActionResult Connect(int doctorId)
        {
            var authUrl = _googleCalendarService.GetAuthorizationUrl(doctorId);
            return Redirect(authUrl);
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] int doctorId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(code) || doctorId == 0)
            {
                return BadRequest(new { message = "Missing authorization code or doctor ID." });
            }

            try
            {
                await _googleCalendarService.ExchangeCodeForTokenAsync(code, doctorId, cancellationToken);
                return Redirect("http://localhost:3000/doctors/" + doctorId + "?calendar=connected");
            }
            catch (Exception ex)
            {
                return Redirect("http://localhost:3000/doctors/" + doctorId + "?calendar=error&msg=" + Uri.EscapeDataString(ex.Message));
            }
        }

        [HttpGet("status/{doctorId}")]
        public async Task<IActionResult> GetConnectionStatus(int doctorId, CancellationToken cancellationToken)
        {
            var connected = await _googleCalendarService.IsDoctorConnectedAsync(doctorId, cancellationToken);
            return Ok(new { connected });
        }

        [HttpDelete("disconnect/{doctorId}")]
        public async Task<IActionResult> Disconnect(int doctorId, CancellationToken cancellationToken)
        {
            await _googleCalendarService.DisconnectAsync(doctorId, cancellationToken);
            return Ok(new { message = "Google Calendar disconnected successfully." });
        }
    }
}
