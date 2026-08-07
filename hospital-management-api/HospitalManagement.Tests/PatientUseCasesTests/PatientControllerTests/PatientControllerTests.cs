using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentAssertions;
using HospitalManagement.Application.DTOs.Patients;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.UseCases.PatientUseCases;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Tests.PatientUseCasesTests.Helpers;
using HospitalManagementApi.Controllers;
using Xunit;

namespace HospitalManagement.Tests.PatientUseCasesTests.PatientControllerTests
{
    public class PatientControllerTests
    {
        private readonly IMapper _mapper;
        private readonly Mock<IPatientRepository> _patientRepositoryMock = new();
        private readonly Mock<IPrescriptionRepository> _prescriptionRepositoryMock = new();
        private readonly Mock<IMedicalRecordRepository> _medicalRecordRepositoryMock = new();
        private readonly Mock<IAiService> _aiServiceMock = new();
        private readonly PatientsController _patientsController;

        private readonly AddPatientUseCase _addPatientUseCase;
        private readonly UpdatePatientUseCase _updatePatientUseCase;
        private readonly GetPatientByIdUseCase _getPatientByIdUseCase;
        private readonly SearchPatientsUseCase _searchPatientsUseCase;
        private readonly GetPatientAiSummaryUseCase _getPatientAiSummaryUseCase;
        private readonly CheckDrugInteractionsUseCase _checkDrugInteractionsUseCase;

        public PatientControllerTests()
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new PatientMappingProfile());
            });
            _mapper = mapperConfig.CreateMapper();

            _addPatientUseCase = new AddPatientUseCase(_patientRepositoryMock.Object, _mapper);
            _updatePatientUseCase = new UpdatePatientUseCase(_patientRepositoryMock.Object, _mapper);
            _getPatientByIdUseCase = new GetPatientByIdUseCase(_patientRepositoryMock.Object, _mapper);
            _searchPatientsUseCase = new SearchPatientsUseCase(_patientRepositoryMock.Object, _mapper);
            _getPatientAiSummaryUseCase = new GetPatientAiSummaryUseCase(
                _patientRepositoryMock.Object,
                _medicalRecordRepositoryMock.Object,
                _aiServiceMock.Object);
            _checkDrugInteractionsUseCase = new CheckDrugInteractionsUseCase(
                _patientRepositoryMock.Object,
                _prescriptionRepositoryMock.Object,
                _medicalRecordRepositoryMock.Object,
                _aiServiceMock.Object);

            _patientsController = new PatientsController(
                _addPatientUseCase,
                _updatePatientUseCase,
                _getPatientByIdUseCase,
                _searchPatientsUseCase,
                _getPatientAiSummaryUseCase,
                _checkDrugInteractionsUseCase
            );
        }

        [Fact]
        public async Task AddPatient_Returns_Ok_And_Success_Message()
        {
            // Arrange
            var patientObject = PatientTestHelper.GetReturnPatientTestData();
            _patientRepositoryMock.Setup(x => x.IsEmailUniqueAsync(It.IsAny<string>(), null, CancellationToken.None))
                .ReturnsAsync(true);
            _patientRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Patient>(), CancellationToken.None))
                .ReturnsAsync(patientObject);

            // Act
            var patientAddDto = PatientTestHelper.GetPatientAddDtoTestData();
            var result = await _patientsController.AddPatient(patientAddDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            var messageProperty = response!.GetType().GetProperty("message");
            var message = messageProperty?.GetValue(response) as string;
            message.Should().Be("Patient successfully registered.");
        }

        [Fact]
        public async Task UpdatePatient_Returns_Ok_And_Success_Message()
        {
            // Arrange
            var patientId = 1;
            var existingPatient = PatientTestHelper.GetReturnPatientTestData();
            var updatedPatient = PatientTestHelper.GetReturnPatientTestData();

            _patientRepositoryMock.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync(existingPatient);
            _patientRepositoryMock.Setup(x => x.IsEmailUniqueAsync(It.IsAny<string>(), patientId, CancellationToken.None))
                .ReturnsAsync(true);
            _patientRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Patient>(), CancellationToken.None))
                .ReturnsAsync(updatedPatient);

            // Act
            var patientUpdateDto = PatientTestHelper.GetPatientUpdateDtoTestData();
            var result = await _patientsController.UpdatePatient(patientId, patientUpdateDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            var messageProperty = response!.GetType().GetProperty("message");
            var message = messageProperty?.GetValue(response) as string;
            message.Should().Be("Patient successfully updated.");
        }

        [Fact]
        public async Task GetPatientById_Returns_Expected_Results()
        {
            // Arrange
            var patientId = 1;
            var patientObject = PatientTestHelper.GetReturnPatientTestData();

            _patientRepositoryMock.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync(patientObject);

            // Act
            var result = await _patientsController.GetPatientById(patientId, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeOfType<PatientDto>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetPatientById_Throws_ValidationException_When_Patient_Not_Found()
        {
            // Arrange
            var patientId = 999;
            _patientRepositoryMock.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync((Patient?)null);

            // Act
            Func<Task> action = async () => await _patientsController.GetPatientById(patientId, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<ValidationException>()
                .WithMessage("Patient not found.");
        }

        [Fact]
        public async Task SearchPatients_Returns_Expected_Results()
        {
            // Arrange
            var searchDto = PatientTestHelper.GetPatientSearchDtoTestData();
            var patients = PatientTestHelper.GetPatientsListTestData();

            _patientRepositoryMock.Setup(x => x.SearchPatientsAsync(searchDto.SearchTerm, CancellationToken.None))
                .ReturnsAsync(patients.Where(p => p.FirstName.Contains(searchDto.SearchTerm)));

            // Act
            var result = await _patientsController.SearchPatients(searchDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeAssignableTo<IEnumerable<PatientDto>>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task AddPatient_Throws_ValidationException_When_Email_Already_Exists()
        {
            // Arrange
            var patientAddDto = PatientTestHelper.GetPatientAddDtoTestData();
            _patientRepositoryMock.Setup(x => x.IsEmailUniqueAsync(patientAddDto.Email!, null, CancellationToken.None))
                .ReturnsAsync(false);

            // Act
            Func<Task> action = async () => await _patientsController.AddPatient(patientAddDto, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<ValidationException>()
                .WithMessage("Email address is already in use by another patient.");
        }

        [Fact]
        public async Task UpdatePatient_Throws_ValidationException_When_Patient_Not_Found()
        {
            // Arrange
            var patientId = 999;
            var patientUpdateDto = PatientTestHelper.GetPatientUpdateDtoTestData();
            _patientRepositoryMock.Setup(x => x.GetByIdAsync(patientId, CancellationToken.None))
                .ReturnsAsync((Patient?)null);

            // Act
            Func<Task> action = async () => await _patientsController.UpdatePatient(patientId, patientUpdateDto, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<ValidationException>()
                .WithMessage("Patient not found.");
        }
    }
}
