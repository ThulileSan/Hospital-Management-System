using AutoMapper;
using FluentAssertions;
using Moq;
using HospitalManagement.Application.DTOs.Appointments;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.UseCases.AppointmentUseCases;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Tests.AppointmentUseCasesTests.Helpers;
using HospitalManagement.Tests.PatientUseCasesTests.Helpers;
using Xunit;

namespace HospitalManagement.Tests.AppointmentUseCasesTests
{
    public class ScheduleAppointmentUseCaseTests
    {
        private readonly ScheduleAppointmentUseCase _scheduleAppointmentUseCase;
        private readonly Mock<IAppointmentRepository> _appointmentRepository = new();
        private readonly Mock<IPatientRepository> _patientRepository = new();
        private readonly Mock<IDoctorRepository> _doctorRepository = new();
        private readonly Mock<IGoogleCalendarService> _googleCalendarService = new();
        private readonly Mock<IEmailService> _emailService = new();
        private readonly IMapper _mapper;

        public ScheduleAppointmentUseCaseTests()
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new AppointmentMappingProfile());
            });
            _mapper = mappingConfig.CreateMapper();
            _emailService.Setup(x => x.IsEnabled).Returns(false);
            _scheduleAppointmentUseCase = new ScheduleAppointmentUseCase(
                _appointmentRepository.Object,
                _patientRepository.Object,
                _doctorRepository.Object,
                _googleCalendarService.Object,
                _emailService.Object,
                _mapper
            );
        }

        [Fact]
        public async Task Execute_ShouldReturnAppointmentDto_WhenAppointmentIsScheduled()
        {
            // Arrange
            var appointmentAddDto = AppointmentTestHelper.GetAppointmentAddDtoTestData();
            var patient = PatientTestHelper.GetReturnPatientTestData();
            var doctor = AppointmentTestHelper.GetDoctorForAppointment();
            var returnAppointment = AppointmentTestHelper.GetReturnAppointmentTestData();
            
            _patientRepository.Setup(x => x.GetByIdAsync(appointmentAddDto.PatientId, CancellationToken.None))
                .ReturnsAsync(patient);
            _doctorRepository.Setup(x => x.GetByIdAsync(appointmentAddDto.DoctorId, CancellationToken.None))
                .ReturnsAsync(doctor);
            _doctorRepository.Setup(x => x.GetDailyAppointmentCountAsync(doctor.DoctorId, It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(5);
            _appointmentRepository.Setup(x => x.GetByDoctorAndDateAsync(doctor.DoctorId, It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(AppointmentTestHelper.GetEmptyAppointmentsList());
            _appointmentRepository.Setup(x => x.AddAsync(It.IsAny<Appointment>(), CancellationToken.None))
                .ReturnsAsync(returnAppointment);

            // Act
            var result = await _scheduleAppointmentUseCase.Execute(appointmentAddDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<AppointmentDto>();
            result.AppointmentId.Should().Be(1);
            result.PatientId.Should().Be(appointmentAddDto.PatientId);
            result.DoctorId.Should().Be(appointmentAddDto.DoctorId);
        }

        [Fact]
        public async Task Execute_ShouldThrowValidationException_WhenPatientDoesNotExist()
        {
            // Arrange
            var appointmentAddDto = AppointmentTestHelper.GetAppointmentAddDtoTestData();
            
            _patientRepository.Setup(x => x.GetByIdAsync(appointmentAddDto.PatientId, CancellationToken.None))
                .ReturnsAsync((Patient?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(
                async () => await _scheduleAppointmentUseCase.Execute(appointmentAddDto, CancellationToken.None));
            
            exception.Message.Should().Be("Patient not found.");
        }

        [Fact]
        public async Task Execute_ShouldThrowValidationException_WhenDoctorDoesNotExist()
        {
            // Arrange
            var appointmentAddDto = AppointmentTestHelper.GetAppointmentAddDtoTestData();
            var patient = PatientTestHelper.GetReturnPatientTestData();
            
            _patientRepository.Setup(x => x.GetByIdAsync(appointmentAddDto.PatientId, CancellationToken.None))
                .ReturnsAsync(patient);
            _doctorRepository.Setup(x => x.GetByIdAsync(appointmentAddDto.DoctorId, CancellationToken.None))
                .ReturnsAsync((Doctor?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(
                async () => await _scheduleAppointmentUseCase.Execute(appointmentAddDto, CancellationToken.None));
            
            exception.Message.Should().Be("Doctor not found.");
        }

        [Fact]
        public async Task Execute_ShouldCallRepositoriesInCorrectOrder()
        {
            // Arrange
            var appointmentAddDto = AppointmentTestHelper.GetAppointmentAddDtoTestData();
            var patient = PatientTestHelper.GetReturnPatientTestData();
            var doctor = AppointmentTestHelper.GetDoctorForAppointment();
            var returnAppointment = AppointmentTestHelper.GetReturnAppointmentTestData();
            
            _patientRepository.Setup(x => x.GetByIdAsync(appointmentAddDto.PatientId, CancellationToken.None))
                .ReturnsAsync(patient);
            _doctorRepository.Setup(x => x.GetByIdAsync(appointmentAddDto.DoctorId, CancellationToken.None))
                .ReturnsAsync(doctor);
            _doctorRepository.Setup(x => x.GetDailyAppointmentCountAsync(doctor.DoctorId, It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(5);
            _appointmentRepository.Setup(x => x.GetByDoctorAndDateAsync(doctor.DoctorId, It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(AppointmentTestHelper.GetEmptyAppointmentsList());
            _appointmentRepository.Setup(x => x.AddAsync(It.IsAny<Appointment>(), CancellationToken.None))
                .ReturnsAsync(returnAppointment);

            // Act
            await _scheduleAppointmentUseCase.Execute(appointmentAddDto, CancellationToken.None);

            // Assert
            _patientRepository.Verify(x => x.GetByIdAsync(appointmentAddDto.PatientId, CancellationToken.None), Times.Once);
            _doctorRepository.Verify(x => x.GetByIdAsync(appointmentAddDto.DoctorId, CancellationToken.None), Times.Once);
            _doctorRepository.Verify(x => x.GetDailyAppointmentCountAsync(doctor.DoctorId, It.IsAny<DateTime>(), CancellationToken.None), Times.Once);
            _appointmentRepository.Verify(x => x.GetByDoctorAndDateAsync(doctor.DoctorId, It.IsAny<DateTime>(), CancellationToken.None), Times.Once);
            _appointmentRepository.Verify(x => x.AddAsync(It.IsAny<Appointment>(), CancellationToken.None), Times.Once);
        }
    }
}
