using AutoMapper;
using Clinic_System.DTOs;
using Clinic_System.Entities;
using Clinic_System.Enum;

namespace Clinic_System.Mapping
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorDto>().ForMember(dest=>dest.Title,opt=>opt.MapFrom(src=>src.Title.ToString()));
            CreateMap<UpdateDoctorDto, Doctor>().ForMember(dest=>dest.Title,opt=>opt.MapFrom(src=>System.Enum.Parse<DoctorTitle>(src.Title,true)));
            CreateMap<CreateDoctorDto, Doctor>().ForMember(dest=>dest.Title,opt=>opt.MapFrom(src=>System.Enum.Parse<DoctorTitle>(src.Title,true)));
        }

    }
}
