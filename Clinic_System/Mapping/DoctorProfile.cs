
using AutoMapper;
using Clinic_System.DTOs;
using Clinic_System.Entities;

namespace Clinic_System.Mapping
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(
                    dest => dest.Title,
                    opt => opt.MapFrom(src => src.Title.ToString()))
                .ForMember(
                    dest => dest.ClinicName,
                    opt => opt.MapFrom(src =>
                        src.Clinic != null ? src.Clinic.Name : string.Empty));

            CreateMap<CreateDoctorDto, Doctor>();

            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
