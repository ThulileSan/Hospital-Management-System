using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentAssertions;
using HospitalManagement.Application.DTOs.MedicalRecords;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.UseCases.MedicalRecordUseCases;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagementApi.Controllers;
using Xunit;

namespace HospitalManagement.Tests.MedicalRecordControllerTests
{
    public class MedicalRecordControllerTests
    {
        private readonly IMapper _mapper;
        private readonly Mock<IMedicalRecordRepository> _medicalRecordRepositoryMock = new();
        private readonly Mock<IPatientRepository> _patientRepositoryMock = new();
        private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
        private readonly MedicalRecordsController _medicalRecordsController;

        public MedicalRecordControllerTests()
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MedicalRecordMappingProfile());
            });
            _mapper = mapperConfig.CreateMapper();

            var getPatientMedicalRecordsUseCase = new GetPatientMedicalRecordsUseCase(_medicalRecordRepositoryMock.Object, _mapper);
            var getDoctorMedicalRecordsUseCase = new GetDoctorMedicalRecordsUseCase(_medicalRecordRepositoryMock.Object, _mapper);
            var getMedicalRecordByAppointmentUseCase = new GetMedicalRecordByAppointmentUseCase(_medicalRecordRepositoryMock.Object, _mapper);
            var getMedicalRecordByIdUseCase = new GetMedicalRecordByIdUseCase(_medicalRecordRepositoryMock.Object, _mapper);
            var addMedicalRecordUseCase = new AddMedicalRecordUseCase(_medicalRecordRepositoryMock.Object, _patientRepositoryMock.Object, _doctorRepositoryMock.Object, _mapper);

            _medicalRecordsController = new MedicalRecordsController(
                getPatientMedicalRecordsUseCase,
                getDoctorMedicalRecordsUseCase,
                getMedicalRecordByAppointmentUseCase,
                getMedicalRecordByIdUseCase,
                addMedicalRecordUseCase
            );
        }

        [Fact]
        public async Task GetPatientMedicalRecords_Returns_Ok_With_MedicalRecordList()
        {
            // Arrange
            var patientId = 1;
            var medicalRecords = GetTestMedicalRecordsList();
            _medicalRecordRepositoryMock.Setup(x => x.GetByPatientAsync(patientId, CancellationToken.None))
                .ReturnsAsync(medicalRecords);

            // Act
            var result = await _medicalRecordsController.GetPatientMedicalRecords(patientId, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeAssignableTo<List<MedicalRecordDto>>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetDoctorMedicalRecords_Returns_Ok_With_MedicalRecordList()
        {
            // Arrange
            var doctorId = 1;
            var medicalRecords = GetTestMedicalRecordsList();
            _medicalRecordRepositoryMock.Setup(x => x.GetByDoctorAsync(doctorId, CancellationToken.None))
                .ReturnsAsync(medicalRecords);

            // Act
            var result = await _medicalRecordsController.GetDoctorMedicalRecords(doctorId, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeAssignableTo<List<MedicalRecordDto>>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetMedicalRecordByAppointment_Returns_Expected_Results()
        {
            // Arrange
            var appointmentId = 1;
            var medicalRecord = GetTestMedicalRecord();

            _medicalRecordRepositoryMock.Setup(x => x.GetByAppointmentAsync(appointmentId, CancellationToken.None))
                .ReturnsAsync(medicalRecord);

            // Act
            var result = await _medicalRecordsController.GetMedicalRecordByAppointment(appointmentId, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeOfType<MedicalRecordDto>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetMedicalRecordByAppointment_Throws_NotFoundException_When_Record_Not_Found()
        {
            // Arrange
            var appointmentId = 999;
            _medicalRecordRepositoryMock.Setup(x => x.GetByAppointmentAsync(appointmentId, CancellationToken.None))
                .ReturnsAsync((MedicalRecord?)null);

            // Act
            Func<Task> action = async () => await _medicalRecordsController.GetMedicalRecordByAppointment(appointmentId, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<NotFoundException>()
                .WithMessage("Medical record for appointment not found.");
        }

        [Fact]
        public async Task GetMedicalRecordById_Returns_Expected_Results()
        {
            // Arrange
            var recordId = 1;
            var medicalRecord = GetTestMedicalRecord();

            _medicalRecordRepositoryMock.Setup(x => x.GetByIdAsync(recordId, CancellationToken.None))
                .ReturnsAsync(medicalRecord);

            // Act
            var result = await _medicalRecordsController.GetMedicalRecordById(recordId, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeOfType<MedicalRecordDto>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetMedicalRecordById_Throws_NotFoundException_When_Record_Not_Found()
        {
            // Arrange
            var recordId = 999;
            _medicalRecordRepositoryMock.Setup(x => x.GetByIdAsync(recordId, CancellationToken.None))
                .ReturnsAsync((MedicalRecord?)null);

            // Act
            Func<Task> action = async () => await _medicalRecordsController.GetMedicalRecordById(recordId, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<NotFoundException>()
                .WithMessage("Medical record not found.");
        }

        [Fact]
        public async Task AddMedicalRecord_Returns_CreatedAtAction_And_Success_Message()
        {
            // Arrange
            var medicalRecordObject = GetTestMedicalRecord();
            _patientRepositoryMock.Setup(x => x.ExistsAsync(It.IsAny<int>(), CancellationToken.None)).ReturnsAsync(true);
            _doctorRepositoryMock.Setup(x => x.ExistsAsync(It.IsAny<int>(), CancellationToken.None)).ReturnsAsync(true);
            _medicalRecordRepositoryMock.Setup(x => x.AddAsync(It.IsAny<MedicalRecord>(), CancellationToken.None))
                .ReturnsAsync(medicalRecordObject);

            // Act
            var medicalRecordAddDto = GetTestMedicalRecordAddDto();
            var result = await _medicalRecordsController.AddMedicalRecord(medicalRecordAddDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = (CreatedAtActionResult)result;
            createdResult.StatusCode.Should().Be(201);

            var response = createdResult.Value;
            response.Should().BeOfType<MedicalRecordDto>();
            response.Should().NotBeNull();
        }

        private static MedicalRecord GetTestMedicalRecord()
        {
            return new MedicalRecord
            {
                RecordId = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentId = 1,
                VisitDate = DateTime.UtcNow,
                Diagnosis = "Hypertension",
                Treatment = "Prescribed Lisinopril 10mg daily",
                Notes = "Patient advised to monitor blood pressure daily",
                Height = 175.5m,
                Weight = 80.2m,
                Temperature = 36.8m,
                BloodPressure = "140/90",
                CreatedDate = DateTime.UtcNow
            };
        }

        private static List<MedicalRecord> GetTestMedicalRecordsList()
        {
            return new List<MedicalRecord>
            {
                new MedicalRecord
                {
                    RecordId = 1,
                    PatientId = 1,
                    DoctorId = 1,
                    AppointmentId = 1,
                    VisitDate = DateTime.UtcNow,
                    Diagnosis = "Hypertension",
                    Treatment = "Prescribed Lisinopril 10mg daily",
                    CreatedDate = DateTime.UtcNow
                },
                new MedicalRecord
                {
                    RecordId = 2,
                    PatientId = 1,
                    DoctorId = 1,
                    AppointmentId = 2,
                    VisitDate = DateTime.UtcNow.AddDays(-30),
                    Diagnosis = "Regular checkup",
                    Treatment = "No treatment required",
                    CreatedDate = DateTime.UtcNow.AddDays(-30)
                }
            };
        }

        private static MedicalRecordAddDto GetTestMedicalRecordAddDto()
        {
            return new MedicalRecordAddDto
            {
                PatientId = 1,
                DoctorId = 1,
                AppointmentId = 1,
                VisitDate = DateTime.UtcNow,
                Diagnosis = "Hypertension",
                Treatment = "Prescribed Lisinopril 10mg daily",
                Notes = "Patient advised to monitor blood pressure daily",
                Height = 175.5m,
                Weight = 80.2m,
                Temperature = 36.8m,
                BloodPressure = "140/90"
            };
        }
    }
}
