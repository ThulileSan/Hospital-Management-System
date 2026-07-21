using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Application.UseCases.AppointmentUseCases;
using HospitalManagement.Application.DTOs.Appointments;

namespace HospitalManagementApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly ScheduleAppointmentUseCase _scheduleAppointmentUseCase;
        private readonly UpdateAppointmentUseCase _updateAppointmentUseCase;

        public AppointmentsController(
            ScheduleAppointmentUseCase scheduleAppointmentUseCase,
            UpdateAppointmentUseCase updateAppointmentUseCase)
        {
            _scheduleAppointmentUseCase = scheduleAppointmentUseCase;
            _updateAppointmentUseCase = updateAppointmentUseCase;
        }

        [HttpPost]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> ScheduleAppointment([FromBody] AppointmentAddDto appointmentAddDto,
            CancellationToken cancellationToken = default)
        {
            var appointmentResult = await _scheduleAppointmentUseCase.Execute(appointmentAddDto, cancellationToken);
            return Ok(new { message = "Appointment successfully scheduled.", data = appointmentResult });
        }

        [HttpPut("{appointmentId}")]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateAppointment(int appointmentId, [FromBody] AppointmentUpdateDto appointmentUpdateDto,
            CancellationToken cancellationToken = default)
        {
            var appointmentResult = await _updateAppointmentUseCase.Execute(appointmentId, appointmentUpdateDto, cancellationToken);
            return Ok(new { message = "Appointment successfully updated.", data = appointmentResult });
        }
    }
}
