using AutoMapper;
using FluentAssertions;
using Moq;
using HospitalManagement.Application.DTOs.Patients;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.UseCases.PatientUseCases;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;
using HospitalManagement.Tests.PatientUseCasesTests.Helpers;
using Xunit;

namespace HospitalManagement.Tests.PatientUseCasesTests
{
    public class SearchPatientsUseCaseTests
    {
        private readonly SearchPatientsUseCase _searchPatientsUseCase;
        private readonly Mock<IPatientRepository> _patientRepository = new();
        private readonly IMapper _mapper;

        public SearchPatientsUseCaseTests()
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new PatientMappingProfile());
            });
            _mapper = mappingConfig.CreateMapper();
            _searchPatientsUseCase = new SearchPatientsUseCase(
                _patientRepository.Object,
                _mapper
            );
        }

        [Fact]
        public async Task Execute_ShouldReturnFilteredPatients_WhenSearchTermProvided()
        {
            // Arrange
            var searchDto = PatientTestHelper.GetPatientSearchDtoTestData();
            var patients = PatientTestHelper.GetPatientsListTestData();
            
            _patientRepository.Setup(x => x.SearchPatientsAsync(searchDto.SearchTerm, CancellationToken.None))
                .ReturnsAsync(patients.Where(p => p.FirstName.Contains(searchDto.SearchTerm)));

            // Act
            var result = await _searchPatientsUseCase.Execute(searchDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
            result.First().FirstName.Should().Be("John");
        }

        [Fact]
        public async Task Execute_ShouldReturnAllPatients_WhenSearchTermIsEmpty()
        {
            // Arrange
            var searchDto = PatientTestHelper.GetEmptyPatientSearchDtoTestData();
            var patients = PatientTestHelper.GetPatientsListTestData();
            
            _patientRepository.Setup(x => x.GetAllAsync(CancellationToken.None))
                .ReturnsAsync(patients);

            // Act
            var result = await _searchPatientsUseCase.Execute(searchDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task Execute_ShouldReturnEmptyList_WhenNoMatchingPatients()
        {
            // Arrange
            var searchDto = new PatientSearchDto { SearchTerm = "NonExistent" };
            
            _patientRepository.Setup(x => x.SearchPatientsAsync(searchDto.SearchTerm, CancellationToken.None))
                .ReturnsAsync(new List<Patient>());

            // Act
            var result = await _searchPatientsUseCase.Execute(searchDto, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task Execute_ShouldCallSearchRepository_WhenSearchTermProvided()
        {
            // Arrange
            var searchDto = PatientTestHelper.GetPatientSearchDtoTestData();
            var patients = PatientTestHelper.GetPatientsListTestData();
            
            _patientRepository.Setup(x => x.SearchPatientsAsync(searchDto.SearchTerm, CancellationToken.None))
                .ReturnsAsync(patients);

            // Act
            await _searchPatientsUseCase.Execute(searchDto, CancellationToken.None);

            // Assert
            _patientRepository.Verify(x => x.SearchPatientsAsync(searchDto.SearchTerm, CancellationToken.None), Times.Once);
            _patientRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Execute_ShouldCallGetAllRepository_WhenSearchTermIsEmpty()
        {
            // Arrange
            var searchDto = PatientTestHelper.GetEmptyPatientSearchDtoTestData();
            var patients = PatientTestHelper.GetPatientsListTestData();
            
            _patientRepository.Setup(x => x.GetAllAsync(CancellationToken.None))
                .ReturnsAsync(patients);

            // Act
            await _searchPatientsUseCase.Execute(searchDto, CancellationToken.None);

            // Assert
            _patientRepository.Verify(x => x.GetAllAsync(CancellationToken.None), Times.Once);
            _patientRepository.Verify(x => x.SearchPatientsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
