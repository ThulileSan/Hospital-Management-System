using AutoMapper;
using HospitalManagement.Application.DTOs.MedicalRecords;
using HospitalManagement.Domain.Common.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Application.UseCases.MedicalRecordUseCases
{
    public class AddMedicalRecordUseCase
    {
        private readonly IMedicalRecordRepository _medicalRecordRepository;
        private readonly IPatientRepository _patientRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public AddMedicalRecordUseCase(
            IMedicalRecordRepository medicalRecordRepository,
            IPatientRepository patientRepository,
            IDoctorRepository doctorRepository,
            IMapper mapper)
        {
            _medicalRecordRepository = medicalRecordRepository;
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<MedicalRecordDto> Execute(MedicalRecordAddDto medicalRecordAddDto, CancellationToken cancellationToken)
        {
            if (medicalRecordAddDto.PatientId <= 0)
            {
                throw new ValidationException("Patient Id is required.");
            }

            if (medicalRecordAddDto.DoctorId <= 0)
            {
                throw new ValidationException("Doctor Id is required.");
            }

            if (medicalRecordAddDto.VisitDate == default)
            {
                throw new ValidationException("Visit date is required.");
            }

            var patientExists = await _patientRepository.ExistsAsync(medicalRecordAddDto.PatientId, cancellationToken);
            if (!patientExists)
            {
                throw new NotFoundException("Patient not found.");
            }

            var doctorExists = await _doctorRepository.ExistsAsync(medicalRecordAddDto.DoctorId, cancellationToken);
            if (!doctorExists)
            {
                throw new NotFoundException("Doctor not found.");
            }

            var medicalRecord = _mapper.Map<MedicalRecord>(medicalRecordAddDto) ?? throw new ReverseMapException("Failed to map Medical Record.");
            medicalRecord.CreatedDate = DateTime.UtcNow;

            var addedRecord = await _medicalRecordRepository.AddAsync(medicalRecord, cancellationToken);
            return _mapper.Map<MedicalRecordDto>(addedRecord);
        }
    }
}
