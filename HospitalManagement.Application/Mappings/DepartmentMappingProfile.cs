using AutoMapper;
using HospitalManagement.Application.DTOs.Departments;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Mappings
{
    public class DepartmentMappingProfile : Profile
    {
        public DepartmentMappingProfile()
        {
            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.HeadDoctorName, opt => opt.MapFrom(src => src.HeadDoctor != null ? src.HeadDoctor.FullName : null))
                .ForMember(dest => dest.DoctorCount, opt => opt.MapFrom(src => src.Doctors.Count));

            CreateMap<DepartmentAddDto, Department>()
                .ForMember(dest => dest.DepartmentId, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.HeadDoctor, opt => opt.Ignore())
                .ForMember(dest => dest.Doctors, opt => opt.Ignore());
        }
    }
}
