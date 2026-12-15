using AutoMapper;
using Clinic_System.DTOs.ClinicDTOs;
using Clinic_System.Entities;

namespace Clinic_System.Mapping
{
    public class ClinicProfile:Profile
    {
        public ClinicProfile()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
            CreateMap<ChangeClinicStatusDto, Clinic>(); 

        }


    }
}
