using AutoMapper;
using HospitalManagement.Application.DTOs.MedicalRecords;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Mappings
{
    public class MedicalRecordMappingProfile : Profile
    {
        public MedicalRecordMappingProfile()
        {
            CreateMap<MedicalRecord, MedicalRecordDto>()
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.FullName))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.DisplayName))
                .ForMember(dest => dest.PrescriptionCount, opt => opt.MapFrom(src => src.Prescriptions.Count));

            CreateMap<MedicalRecordAddDto, MedicalRecord>()
                .ForMember(dest => dest.RecordId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.Patient, opt => opt.Ignore())
                .ForMember(dest => dest.Doctor, opt => opt.Ignore())
                .ForMember(dest => dest.Appointment, opt => opt.Ignore())
                .ForMember(dest => dest.Prescriptions, opt => opt.Ignore());
        }
    }
}
