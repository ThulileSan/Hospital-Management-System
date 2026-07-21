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
    public class AddPatientUseCaseTests
    {
        private readonly AddPatientUseCase _addPatientUseCase;
        private readonly Mock<IPatientRepository> _patientRepository = new();
        private readonly IMapper _mapper;

        public AddPatientUseCaseTests()
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new PatientMappingProfile());
            });
            _mapper = mappingConfig.CreateMapper();
            _addPatientUseCase = new AddPatientUseCase(
                _patientRepository.Object,
                _mapper
            );
        }

        [Fact]
        public async Task Execute_ShouldReturnPatientDto_WhenPatientIsAdded()
        {
            // Arrange
            var patientAddDto = PatientTestHelper.GetPatientAddDtoTestData();
            var returnPatient = PatientTestHelper.GetReturnPatientTestData();
            
            _patientRepository.Setup(x => x.IsEmailUniqueAsync(It.IsAny<string>(), null, CancellationToken.None))
                .ReturnsAsync(true);
            _patientRepository.Setup(x => x.AddAsync(It.IsAny<Patient>(), CancellationToken.None))
                .ReturnsAsync(returnPatient);

            // Act
            var result = await _addPatientUseCase.Execute(patientAddDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<PatientDto>();
            result.PatientId.Should().Be(1);
            result.FirstName.Should().Be("John");
            result.LastName.Should().Be("Doe");
            result.Email.Should().Be("john.doe@email.com");
            result.IsActive.Should().BeTrue();
        }

        [Fact]
        public async Task Execute_ShouldThrowValidationException_WhenEmailAlreadyExists()
        {
            // Arrange
            var patientAddDto = PatientTestHelper.GetPatientAddDtoTestData();
            
            _patientRepository.Setup(x => x.IsEmailUniqueAsync(patientAddDto.Email!, null, CancellationToken.None))
                .ReturnsAsync(false);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(
                async () => await _addPatientUseCase.Execute(patientAddDto, CancellationToken.None));
            
            exception.Message.Should().Be("Email address is already in use by another patient.");
        }

        [Fact]
        public async Task Execute_ShouldNotCheckEmailUniqueness_WhenEmailIsNull()
        {
            // Arrange
            var patientAddDto = PatientTestHelper.GetPatientAddDtoTestData();
            patientAddDto.Email = null;
            var returnPatient = PatientTestHelper.GetReturnPatientTestData();
            
            _patientRepository.Setup(x => x.AddAsync(It.IsAny<Patient>(), CancellationToken.None))
                .ReturnsAsync(returnPatient);

            // Act
            var result = await _addPatientUseCase.Execute(patientAddDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            _patientRepository.Verify(x => x.IsEmailUniqueAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Execute_ShouldNotCheckEmailUniqueness_WhenEmailIsEmpty()
        {
            // Arrange
            var patientAddDto = PatientTestHelper.GetPatientAddDtoTestData();
            patientAddDto.Email = "";
            var returnPatient = PatientTestHelper.GetReturnPatientTestData();
            
            _patientRepository.Setup(x => x.AddAsync(It.IsAny<Patient>(), CancellationToken.None))
                .ReturnsAsync(returnPatient);

            // Act
            var result = await _addPatientUseCase.Execute(patientAddDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            _patientRepository.Verify(x => x.IsEmailUniqueAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
