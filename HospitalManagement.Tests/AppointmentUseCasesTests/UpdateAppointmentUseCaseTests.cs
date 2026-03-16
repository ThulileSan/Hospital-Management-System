using AutoMapper;
using FluentAssertions;
using Moq;
using HospitalManagement.Application.DTOs.Appointments;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.UseCases.AppointmentUseCases;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Tests.AppointmentUseCasesTests.Helpers;
using Xunit;

namespace HospitalManagement.Tests.AppointmentUseCasesTests
{
    public class UpdateAppointmentUseCaseTests
    {
        private readonly UpdateAppointmentUseCase _updateAppointmentUseCase;
        private readonly Mock<IAppointmentRepository> _appointmentRepository = new();
        private readonly Mock<IDoctorRepository> _doctorRepository = new();
        private readonly IMapper _mapper;

        public UpdateAppointmentUseCaseTests()
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new AppointmentMappingProfile());
            });
            _mapper = mappingConfig.CreateMapper();
            _updateAppointmentUseCase = new UpdateAppointmentUseCase(
                _appointmentRepository.Object,
                _doctorRepository.Object,
                _mapper
            );
        }

        [Fact]
        public async Task Execute_ShouldReturnAppointmentDto_WhenAppointmentIsUpdated()
        {
            // Arrange
            var appointmentId = 1;
            var existingAppointment = AppointmentTestHelper.GetReturnAppointmentTestData();
            var updateDto = AppointmentTestHelper.GetAppointmentUpdateDtoTestData();
            var updatedAppointment = AppointmentTestHelper.GetReturnAppointmentTestData();
            
            _appointmentRepository.Setup(x => x.GetByIdAsync(appointmentId, CancellationToken.None))
                .ReturnsAsync(existingAppointment);
            _appointmentRepository.Setup(x => x.GetByDoctorAndDateAsync(It.IsAny<int>(), It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(AppointmentTestHelper.GetEmptyAppointmentsList());
            _appointmentRepository.Setup(x => x.UpdateAsync(It.IsAny<Appointment>(), CancellationToken.None))
                .ReturnsAsync(updatedAppointment);

            // Act
            var result = await _updateAppointmentUseCase.Execute(appointmentId, updateDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<AppointmentDto>();
            result.AppointmentId.Should().Be(appointmentId);
        }

        [Fact]
        public async Task Execute_ShouldThrowValidationException_WhenAppointmentDoesNotExist()
        {
            // Arrange
            var appointmentId = 999;
            var updateDto = AppointmentTestHelper.GetAppointmentUpdateDtoTestData();
            
            _appointmentRepository.Setup(x => x.GetByIdAsync(appointmentId, CancellationToken.None))
                .ReturnsAsync((Appointment?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(
                async () => await _updateAppointmentUseCase.Execute(appointmentId, updateDto, CancellationToken.None));
            
            exception.Message.Should().Be("Appointment not found.");
        }

        [Fact]
        public async Task Execute_ShouldCallRepositoryOnce_WhenAppointmentExists()
        {
            // Arrange
            var appointmentId = 1;
            var existingAppointment = AppointmentTestHelper.GetReturnAppointmentTestData();
            var updateDto = AppointmentTestHelper.GetAppointmentUpdateDtoTestData();
            
            _appointmentRepository.Setup(x => x.GetByIdAsync(appointmentId, CancellationToken.None))
                .ReturnsAsync(existingAppointment);
            _appointmentRepository.Setup(x => x.GetByDoctorAndDateAsync(It.IsAny<int>(), It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(AppointmentTestHelper.GetEmptyAppointmentsList());
            _appointmentRepository.Setup(x => x.UpdateAsync(It.IsAny<Appointment>(), CancellationToken.None))
                .ReturnsAsync(existingAppointment);

            // Act
            await _updateAppointmentUseCase.Execute(appointmentId, updateDto, CancellationToken.None);

            // Assert
            _appointmentRepository.Verify(x => x.GetByIdAsync(appointmentId, CancellationToken.None), Times.Once);
            _appointmentRepository.Verify(x => x.UpdateAsync(It.IsAny<Appointment>(), CancellationToken.None), Times.Once);
        }

        [Fact]
        public async Task Execute_ShouldValidateTimeSlot_WhenDateTimeOrDurationChanged()
        {
            // Arrange
            var appointmentId = 1;
            var existingAppointment = AppointmentTestHelper.GetReturnAppointmentTestData();
            var updateDto = AppointmentTestHelper.GetAppointmentUpdateDtoTestData();
            // Change datetime to trigger validation
            updateDto.AppointmentDateTime = existingAppointment.AppointmentDateTime.AddHours(1);
            
            _appointmentRepository.Setup(x => x.GetByIdAsync(appointmentId, CancellationToken.None))
                .ReturnsAsync(existingAppointment);
            _appointmentRepository.Setup(x => x.GetByDoctorAndDateAsync(It.IsAny<int>(), It.IsAny<DateTime>(), CancellationToken.None))
                .ReturnsAsync(AppointmentTestHelper.GetEmptyAppointmentsList());
            _appointmentRepository.Setup(x => x.UpdateAsync(It.IsAny<Appointment>(), CancellationToken.None))
                .ReturnsAsync(existingAppointment);

            // Act
            await _updateAppointmentUseCase.Execute(appointmentId, updateDto, CancellationToken.None);

            // Assert
            _appointmentRepository.Verify(x => x.GetByDoctorAndDateAsync(It.IsAny<int>(), It.IsAny<DateTime>(), CancellationToken.None), Times.Once);
        }

        [Fact]
        public async Task Execute_ShouldNotValidateTimeSlot_WhenDateTimeAndDurationUnchanged()
        {
            // Arrange
            var appointmentId = 1;
            var existingAppointment = AppointmentTestHelper.GetReturnAppointmentTestData();
            var updateDto = AppointmentTestHelper.GetAppointmentUpdateDtoTestData();
            // Keep same datetime and duration
            updateDto.AppointmentDateTime = existingAppointment.AppointmentDateTime;
            updateDto.Duration = existingAppointment.Duration;
            
            _appointmentRepository.Setup(x => x.GetByIdAsync(appointmentId, CancellationToken.None))
                .ReturnsAsync(existingAppointment);
            _appointmentRepository.Setup(x => x.UpdateAsync(It.IsAny<Appointment>(), CancellationToken.None))
                .ReturnsAsync(existingAppointment);

            // Act
            await _updateAppointmentUseCase.Execute(appointmentId, updateDto, CancellationToken.None);

            // Assert
            _appointmentRepository.Verify(x => x.GetByDoctorAndDateAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
