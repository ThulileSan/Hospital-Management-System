using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentAssertions;
using HospitalManagement.Application.DTOs.Doctors;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.UseCases.DoctorUseCases;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagementApi.Controllers;
using Xunit;

namespace HospitalManagement.Tests.DoctorControllerTests
{
    public class DoctorControllerTests
    {
        private readonly IMapper _mapper;
        private readonly Mock<IDoctorRepository> _doctorRepositoryMock = new();
        private readonly DoctorsController _doctorsController;

        public DoctorControllerTests()
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new DoctorMappingProfile());
            });
            _mapper = mapperConfig.CreateMapper();

            var getAllDoctorsUseCase = new GetAllDoctorsUseCase(_doctorRepositoryMock.Object, _mapper);
            var getDoctorByIdUseCase = new GetDoctorByIdUseCase(_doctorRepositoryMock.Object, _mapper);
            var getDoctorsByDepartmentUseCase = new GetDoctorsByDepartmentUseCase(_doctorRepositoryMock.Object, _mapper);
            var getAvailableDoctorsUseCase = new GetAvailableDoctorsUseCase(_doctorRepositoryMock.Object, _mapper);
            var addDoctorUseCase = new AddDoctorUseCase(_doctorRepositoryMock.Object, _mapper);

            _doctorsController = new DoctorsController(
                getAllDoctorsUseCase,
                getDoctorByIdUseCase,
                getDoctorsByDepartmentUseCase,
                getAvailableDoctorsUseCase,
                addDoctorUseCase
            );
        }

        [Fact]
        public async Task GetAllDoctors_Returns_Ok_With_DoctorList()
        {
            // Arrange
            var doctors = GetTestDoctorsList();
            _doctorRepositoryMock.Setup(x => x.GetAllAsync(CancellationToken.None))
                .ReturnsAsync(doctors);

            // Act
            var result = await _doctorsController.GetAllDoctors(CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeAssignableTo<List<DoctorDto>>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetDoctorById_Returns_Expected_Results()
        {
            // Arrange
            var doctorId = 1;
            var doctor = GetTestDoctor();

            _doctorRepositoryMock.Setup(x => x.GetByIdAsync(doctorId, CancellationToken.None))
                .ReturnsAsync(doctor);

            // Act
            var result = await _doctorsController.GetDoctorById(doctorId, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeOfType<DoctorDto>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetDoctorById_Throws_NotFoundException_When_Doctor_Not_Found()
        {
            // Arrange
            var doctorId = 999;
            _doctorRepositoryMock.Setup(x => x.GetByIdAsync(doctorId, CancellationToken.None))
                .ReturnsAsync((Doctor?)null);

            // Act
            Func<Task> action = async () => await _doctorsController.GetDoctorById(doctorId, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<NotFoundException>()
                .WithMessage("Doctor not found.");
        }

        [Fact]
        public async Task GetDoctorsByDepartment_Returns_Expected_Results()
        {
            // Arrange
            var departmentId = 1;
            var doctors = GetTestDoctorsList();

            _doctorRepositoryMock.Setup(x => x.GetByDepartmentAsync(departmentId, CancellationToken.None))
                .ReturnsAsync(doctors);

            // Act
            var result = await _doctorsController.GetDoctorsByDepartment(departmentId, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeAssignableTo<List<DoctorDto>>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task AddDoctor_Returns_CreatedAtAction_And_Success_Message()
        {
            // Arrange
            var doctorObject = GetTestDoctor();
            _doctorRepositoryMock.Setup(x => x.IsLicenseNumberUniqueAsync(It.IsAny<string>(), null, CancellationToken.None))
                .ReturnsAsync(true);
            _doctorRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Doctor>(), CancellationToken.None))
                .ReturnsAsync(doctorObject);

            // Act
            var doctorAddDto = GetTestDoctorAddDto();
            var result = await _doctorsController.AddDoctor(doctorAddDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = (CreatedAtActionResult)result;
            createdResult.StatusCode.Should().Be(201);

            var response = createdResult.Value;
            response.Should().BeOfType<DoctorDto>();
            response.Should().NotBeNull();
        }

        private static Doctor GetTestDoctor()
        {
            return new Doctor
            {
                DoctorId = 1,
                UniqueId = Guid.NewGuid(),
                FirstName = "Sarah",
                LastName = "Johnson",
                LicenseNumber = "MD123456789",
                Specialization = "Cardiology",
                Phone = "+1-555-0200",
                Email = "dr.johnson@hospital.com",
                DepartmentId = 1,
                IsActive = true,
                IsAvailable = true,
                CreatedDate = DateTime.UtcNow
            };
        }

        private static List<Doctor> GetTestDoctorsList()
        {
            return new List<Doctor>
            {
                new Doctor
                {
                    DoctorId = 1,
                    UniqueId = Guid.NewGuid(),
                    FirstName = "Sarah",
                    LastName = "Johnson",
                    Specialization = "Cardiology",
                    IsActive = true,
                    IsAvailable = true
                },
                new Doctor
                {
                    DoctorId = 2,
                    UniqueId = Guid.NewGuid(),
                    FirstName = "Michael",
                    LastName = "Smith",
                    Specialization = "Neurology",
                    IsActive = true,
                    IsAvailable = true
                }
            };
        }

        private static DoctorAddDto GetTestDoctorAddDto()
        {
            return new DoctorAddDto
            {
                DepartmentId = 1,
                FirstName = "Sarah",
                LastName = "Johnson",
                LicenseNumber = "MD123456789",
                Specialization = "Cardiology",
                Phone = "+1-555-0200",
                Email = "dr.johnson@hospital.com",
                HireDate = DateTime.UtcNow
            };
        }
    }
}
