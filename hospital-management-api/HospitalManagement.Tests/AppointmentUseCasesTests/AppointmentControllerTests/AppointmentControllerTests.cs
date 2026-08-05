using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentAssertions;
using HospitalManagement.Application.DTOs.Appointments;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.UseCases.AppointmentUseCases;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Tests.AppointmentUseCasesTests.Helpers;
using HospitalManagement.Tests.PatientUseCasesTests.Helpers;
using HospitalManagementApi.Controllers;
using Xunit;

namespace HospitalManagement.Tests.AppointmentUseCasesTests.AppointmentControllerTests
{
    public class AppointmentControllerTests
    {
        private readonly IMapper _mapper;
        private readonly Mock<IAppointmentRepository> _appointmentRepositoryMock = new();
        private readonly Mock<IPatientRepository> _patientRepositoryMock = new();
        private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
        private readonly Mock<IGoogleCalendarService> _googleCalendarServiceMock = new();
        private readonly Mock<IEmailService> _emailServiceMock = new();
        private readonly AppointmentsController _appointmentsController;

        private readonly ScheduleAppointmentUseCase _scheduleAppointmentUseCase;
        private readonly UpdateAppointmentUseCase _updateAppointmentUseCase;

        public AppointmentControllerTests()
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new AppointmentMappingProfile());
            });
            _mapper = mapperConfig.CreateMapper();

            _emailServiceMock.Setup(x => x.IsEnabled).Returns(false);
            _scheduleAppointmentUseCase = new ScheduleAppointmentUseCase(
                _appointmentRepositoryMock.Object,
                _patientRepositoryMock.Object,
                _doctorRepositoryMock.Object,
                _googleCalendarServiceMock.Object,
                _emailServiceMock.Object,
                _mapper);
            _updateAppointmentUseCase = new UpdateAppointmentUseCase(
                _appointmentRepositoryMock.Object,
                _doctorRepositoryMock.Object,
                _mapper);

            _appointmentsController = new AppointmentsController(
                _scheduleAppointmentUseCase,
                _updateAppointmentUseCase
            );
        }

        [Fact]
        public async Task ScheduleAppointment_Returns_Ok_And_Success_Message()
        {
            // Arrange
            var patient = PatientTestHelper.GetReturnPatientTestData();
            var doctor = AppointmentTestHelper.GetDoctorForAppointment();
            var appointmentObject = AppointmentTestHelper.GetReturnAppointmentTestData();

            _patientRepositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<int>(), CancellationToken.None))
                .ReturnsAsync(patient);
            _doctorRepositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<int>(), CancellationToken.None))
                .ReturnsAsync(doctor);
            _doctorRepositoryMock.Setup(x => x.GetDailyAppointmentCountAsync(It.IsAny<int>(), It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(5);
            _appointmentRepositoryMock.Setup(x => x.GetByDoctorAndDateAsync(It.IsAny<int>(), It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(AppointmentTestHelper.GetEmptyAppointmentsList());
            _appointmentRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Appointment>(), CancellationToken.None))
                .ReturnsAsync(appointmentObject);

            // Act
            var appointmentAddDto = AppointmentTestHelper.GetAppointmentAddDtoTestData();
            var result = await _appointmentsController.ScheduleAppointment(appointmentAddDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            var messageProperty = response!.GetType().GetProperty("message");
            var message = messageProperty?.GetValue(response) as string;
            message.Should().Be("Appointment successfully scheduled.");
        }

        [Fact]
        public async Task UpdateAppointment_Returns_Ok_And_Success_Message()
        {
            // Arrange
            var appointmentId = 1;
            var existingAppointment = AppointmentTestHelper.GetReturnAppointmentTestData();
            var updatedAppointment = AppointmentTestHelper.GetReturnAppointmentTestData();

            _appointmentRepositoryMock.Setup(x => x.GetByIdAsync(appointmentId, CancellationToken.None))
                .ReturnsAsync(existingAppointment);
            _appointmentRepositoryMock.Setup(x => x.GetByDoctorAndDateAsync(It.IsAny<int>(), It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(AppointmentTestHelper.GetEmptyAppointmentsList());
            _appointmentRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Appointment>(), CancellationToken.None))
                .ReturnsAsync(updatedAppointment);

            // Act
            var appointmentUpdateDto = AppointmentTestHelper.GetAppointmentUpdateDtoTestData();
            var result = await _appointmentsController.UpdateAppointment(appointmentId, appointmentUpdateDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            var messageProperty = response!.GetType().GetProperty("message");
            var message = messageProperty?.GetValue(response) as string;
            message.Should().Be("Appointment successfully updated.");
        }

        [Fact]
        public async Task ScheduleAppointment_Throws_ValidationException_When_Patient_Not_Found()
        {
            // Arrange
            var appointmentAddDto = AppointmentTestHelper.GetAppointmentAddDtoTestData();
            _patientRepositoryMock.Setup(x => x.GetByIdAsync(appointmentAddDto.PatientId, CancellationToken.None))
                .ReturnsAsync((Patient?)null);

            // Act
            Func<Task> action = async () => await _appointmentsController.ScheduleAppointment(appointmentAddDto, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<ValidationException>()
                .WithMessage("Patient not found.");
        }

        [Fact]
        public async Task ScheduleAppointment_Throws_ValidationException_When_Doctor_Not_Found()
        {
            // Arrange
            var appointmentAddDto = AppointmentTestHelper.GetAppointmentAddDtoTestData();
            var patient = PatientTestHelper.GetReturnPatientTestData();

            _patientRepositoryMock.Setup(x => x.GetByIdAsync(appointmentAddDto.PatientId, CancellationToken.None))
                .ReturnsAsync(patient);
            _doctorRepositoryMock.Setup(x => x.GetByIdAsync(appointmentAddDto.DoctorId, CancellationToken.None))
                .ReturnsAsync((Doctor?)null);

            // Act
            Func<Task> action = async () => await _appointmentsController.ScheduleAppointment(appointmentAddDto, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<ValidationException>()
                .WithMessage("Doctor not found.");
        }

        [Fact]
        public async Task UpdateAppointment_Throws_ValidationException_When_Appointment_Not_Found()
        {
            // Arrange
            var appointmentId = 999;
            var appointmentUpdateDto = AppointmentTestHelper.GetAppointmentUpdateDtoTestData();
            _appointmentRepositoryMock.Setup(x => x.GetByIdAsync(appointmentId, CancellationToken.None))
                .ReturnsAsync((Appointment?)null);

            // Act
            Func<Task> action = async () => await _appointmentsController.UpdateAppointment(appointmentId, appointmentUpdateDto, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<ValidationException>()
                .WithMessage("Appointment not found.");
        }
    }
}
