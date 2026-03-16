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
    public class GetPatientByIdUseCaseTests
    {
        private readonly GetPatientByIdUseCase _getPatientByIdUseCase;
        private readonly Mock<IPatientRepository> _patientRepository = new();
        private readonly IMapper _mapper;

        public GetPatientByIdUseCaseTests()
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new PatientMappingProfile());
            });
            _mapper = mappingConfig.CreateMapper();
            _getPatientByIdUseCase = new GetPatientByIdUseCase(
                _patientRepository.Object,
                _mapper
            );
        }

        [Fact]
        public async Task Execute_ShouldReturnPatientDto_WhenPatientExists()
        {
            // Arrange
            var patientId = 1;
            var patient = PatientTestHelper.GetReturnPatientTestData();
            
            _patientRepository.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync(patient);

            // Act
            var result = await _getPatientByIdUseCase.Execute(patientId, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<PatientDto>();
            result.PatientId.Should().Be(patientId);
            result.FirstName.Should().Be("John");
            result.LastName.Should().Be("Doe");
            result.Email.Should().Be("john.doe@email.com");
            result.IsActive.Should().BeTrue();
        }

        [Fact]
        public async Task Execute_ShouldThrowValidationException_WhenPatientDoesNotExist()
        {
            // Arrange
            var patientId = 999;
            
            _patientRepository.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync((Patient?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(
                async () => await _getPatientByIdUseCase.Execute(patientId, CancellationToken.None));
            
            exception.Message.Should().Be("Patient not found.");
        }

        [Fact]
        public async Task Execute_ShouldCallRepositoryOnce_WhenPatientExists()
        {
            // Arrange
            var patientId = 1;
            var patient = PatientTestHelper.GetReturnPatientTestData();
            
            _patientRepository.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync(patient);

            // Act
            await _getPatientByIdUseCase.Execute(patientId, CancellationToken.None);

            // Assert
            _patientRepository.Verify(x => x.GetByIdAsync(patientId, CancellationToken.None), Times.Once);
        }
    }
}
