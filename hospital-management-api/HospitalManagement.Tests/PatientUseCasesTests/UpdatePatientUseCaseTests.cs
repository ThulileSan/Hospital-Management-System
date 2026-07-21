using AutoMapper;
using FluentAssertions;
using Moq;
using HospitalManagement.Application.DTOs.Patients;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.UseCases.PatientUseCases;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Tests.PatientUseCasesTests.Helpers;
using Xunit;

namespace HospitalManagement.Tests.PatientUseCasesTests
{
    public class UpdatePatientUseCaseTests
    {
        private readonly UpdatePatientUseCase _updatePatientUseCase;
        private readonly Mock<IPatientRepository> _patientRepository = new();
        private readonly IMapper _mapper;

        public UpdatePatientUseCaseTests()
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new PatientMappingProfile());
            });
            _mapper = mappingConfig.CreateMapper();
            _updatePatientUseCase = new UpdatePatientUseCase(
                _patientRepository.Object,
                _mapper
            );
        }

        [Fact]
        public async Task Execute_ShouldReturnPatientDto_WhenPatientIsUpdated()
        {
            // Arrange
            var patientId = 1;
            var existingPatient = PatientTestHelper.GetReturnPatientTestData();
            var updateDto = PatientTestHelper.GetPatientUpdateDtoTestData();
            var updatedPatient = PatientTestHelper.GetReturnPatientTestData();
            updatedPatient.FirstName = updateDto.FirstName;
            updatedPatient.LastName = updateDto.LastName;
            
            _patientRepository.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync(existingPatient);
            _patientRepository.Setup(x => x.IsEmailUniqueAsync(updateDto.Email!, patientId, CancellationToken.None))
                .ReturnsAsync(true);
            _patientRepository.Setup(x => x.UpdateAsync(It.IsAny<Patient>(), CancellationToken.None))
                .ReturnsAsync(updatedPatient);

            // Act
            var result = await _updatePatientUseCase.Execute(patientId, updateDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<PatientDto>();
            result.PatientId.Should().Be(patientId);
        }

        [Fact]
        public async Task Execute_ShouldThrowValidationException_WhenPatientDoesNotExist()
        {
            // Arrange
            var patientId = 999;
            var updateDto = PatientTestHelper.GetPatientUpdateDtoTestData();
            
            _patientRepository.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync((Patient?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(
                async () => await _updatePatientUseCase.Execute(patientId, updateDto, CancellationToken.None));
            
            exception.Message.Should().Be("Patient not found.");
        }

        [Fact]
        public async Task Execute_ShouldThrowValidationException_WhenEmailAlreadyExistsForAnotherPatient()
        {
            // Arrange
            var patientId = 1;
            var existingPatient = PatientTestHelper.GetReturnPatientTestData();
            var updateDto = PatientTestHelper.GetPatientUpdateDtoTestData();
            updateDto.Email = "existing@email.com";
            
            _patientRepository.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync(existingPatient);
            _patientRepository.Setup(x => x.IsEmailUniqueAsync(updateDto.Email, patientId, CancellationToken.None))
                .ReturnsAsync(false);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(
                async () => await _updatePatientUseCase.Execute(patientId, updateDto, CancellationToken.None));
            
            exception.Message.Should().Be("Email address is already in use by another patient.");
        }

        [Fact]
        public async Task Execute_ShouldNotCheckEmailUniqueness_WhenEmailIsNull()
        {
            // Arrange
            var patientId = 1;
            var existingPatient = PatientTestHelper.GetReturnPatientTestData();
            var updateDto = PatientTestHelper.GetPatientUpdateDtoTestData();
            updateDto.Email = null;
            
            _patientRepository.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync(existingPatient);
            _patientRepository.Setup(x => x.UpdateAsync(It.IsAny<Patient>(), CancellationToken.None))
                .ReturnsAsync(existingPatient);

            // Act
            var result = await _updatePatientUseCase.Execute(patientId, updateDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            _patientRepository.Verify(x => x.IsEmailUniqueAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Execute_ShouldNotCheckEmailUniqueness_WhenEmailIsUnchanged()
        {
            // Arrange
            var patientId = 1;
            var existingPatient = PatientTestHelper.GetReturnPatientTestData();
            var updateDto = PatientTestHelper.GetPatientUpdateDtoTestData();
            updateDto.Email = existingPatient.Email; // Same email
            
            _patientRepository.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync(existingPatient);
            _patientRepository.Setup(x => x.UpdateAsync(It.IsAny<Patient>(), CancellationToken.None))
                .ReturnsAsync(existingPatient);

            // Act
            var result = await _updatePatientUseCase.Execute(patientId, updateDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            _patientRepository.Verify(x => x.IsEmailUniqueAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
