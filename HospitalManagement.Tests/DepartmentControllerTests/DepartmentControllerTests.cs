using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentAssertions;
using HospitalManagement.Application.DTOs.Departments;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.UseCases.DepartmentUseCases;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagementApi.Controllers;
using Xunit;

namespace HospitalManagement.Tests.DepartmentControllerTests
{
    public class DepartmentControllerTests
    {
        private readonly IMapper _mapper;
        private readonly Mock<IDepartmentRepository> _departmentRepositoryMock = new();
        private readonly DepartmentsController _departmentsController;

        public DepartmentControllerTests()
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new DepartmentMappingProfile());
            });
            _mapper = mapperConfig.CreateMapper();

            var getAllDepartmentsUseCase = new GetAllDepartmentsUseCase(_departmentRepositoryMock.Object, _mapper);
            var getActiveDepartmentsUseCase = new GetActiveDepartmentsUseCase(_departmentRepositoryMock.Object, _mapper);
            var getDepartmentByIdUseCase = new GetDepartmentByIdUseCase(_departmentRepositoryMock.Object, _mapper);
            var addDepartmentUseCase = new AddDepartmentUseCase(_departmentRepositoryMock.Object, _mapper);

            _departmentsController = new DepartmentsController(
                getAllDepartmentsUseCase,
                getActiveDepartmentsUseCase,
                getDepartmentByIdUseCase,
                addDepartmentUseCase
            );
        }

        [Fact]
        public async Task GetAllDepartments_Returns_Ok_With_DepartmentList()
        {
            // Arrange
            var departments = GetTestDepartmentsList();
            _departmentRepositoryMock.Setup(x => x.GetAllAsync(CancellationToken.None))
                .ReturnsAsync(departments);

            // Act
            var result = await _departmentsController.GetAllDepartments(CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeAssignableTo<List<DepartmentDto>>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetActiveDepartments_Returns_Ok_With_ActiveDepartmentList()
        {
            // Arrange
            var departments = GetTestDepartmentsList().Where(d => d.IsActive);
            _departmentRepositoryMock.Setup(x => x.GetActiveDepartmentsAsync(CancellationToken.None))
                .ReturnsAsync(departments);

            // Act
            var result = await _departmentsController.GetActiveDepartments(CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeAssignableTo<IEnumerable<DepartmentDto>>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetDepartmentById_Returns_Expected_Results()
        {
            // Arrange
            var departmentId = 1;
            var department = GetTestDepartment();

            _departmentRepositoryMock.Setup(x => x.GetByIdAsync(departmentId, CancellationToken.None))
                .ReturnsAsync(department);

            // Act
            var result = await _departmentsController.GetDepartmentById(departmentId, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result;
            okResult.StatusCode.Should().Be(200);

            var response = okResult.Value;
            response.Should().BeOfType<DepartmentDto>();
            response.Should().NotBeNull();
        }

        [Fact]
        public async Task GetDepartmentById_Throws_NotFoundException_When_Department_Not_Found()
        {
            // Arrange
            var departmentId = 999;
            _departmentRepositoryMock.Setup(x => x.GetByIdAsync(departmentId, CancellationToken.None))
                .ReturnsAsync((Department?)null);

            // Act
            Func<Task> action = async () => await _departmentsController.GetDepartmentById(departmentId, CancellationToken.None);

            // Assert
            await action.Should().ThrowAsync<NotFoundException>()
                .WithMessage("Department not found.");
        }

        [Fact]
        public async Task AddDepartment_Returns_CreatedAtAction_And_Success_Message()
        {
            // Arrange
            var departmentObject = GetTestDepartment();
            _departmentRepositoryMock.Setup(x => x.IsNameUniqueAsync(It.IsAny<string>(), null, CancellationToken.None))
                .ReturnsAsync(true);
            _departmentRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Department>(), CancellationToken.None))
                .ReturnsAsync(departmentObject);

            // Act
            var departmentAddDto = GetTestDepartmentAddDto();
            var result = await _departmentsController.AddDepartment(departmentAddDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = (CreatedAtActionResult)result;
            createdResult.StatusCode.Should().Be(201);

            var response = createdResult.Value;
            response.Should().BeOfType<DepartmentDto>();
            response.Should().NotBeNull();
        }

        private static Department GetTestDepartment()
        {
            return new Department
            {
                DepartmentId = 1,
                Name = "Cardiology",
                Description = "Heart and cardiovascular care",
                Location = "Building A, Floor 2",
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                Doctors = new List<Doctor>()
            };
        }

        private static List<Department> GetTestDepartmentsList()
        {
            return new List<Department>
            {
                new Department
                {
                    DepartmentId = 1,
                    Name = "Cardiology",
                    Description = "Heart and cardiovascular care",
                    Location = "Building A, Floor 2",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    Doctors = new List<Doctor>()
                },
                new Department
                {
                    DepartmentId = 2,
                    Name = "Neurology",
                    Description = "Brain and nervous system care",
                    Location = "Building B, Floor 3",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    Doctors = new List<Doctor>()
                }
            };
        }

        private static DepartmentAddDto GetTestDepartmentAddDto()
        {
            return new DepartmentAddDto
            {
                Name = "Cardiology",
                Description = "Heart and cardiovascular care",
                Location = "Building A, Floor 2",
                HeadDoctorId = null
            };
        }
    }
}
