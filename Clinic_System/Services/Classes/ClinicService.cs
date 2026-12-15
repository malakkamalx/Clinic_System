using AutoMapper;
using Clinic_System.DTOs.ClinicDTOs;
using Clinic_System.Entities;
using Clinic_System.Repositories.Classes;
using Clinic_System.Repositories.Interfaces;
using Clinic_System.Services.Interfaces;

namespace Clinic_System.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic, int> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic, int> clinicRepository,IMapper mapper)
        {
            _clinicRepository=clinicRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
          var clinics=await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }


        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
           var clinic=await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic==null) return null;
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id,ct);
            if (clinic==null)
            {
                return false;
            }
         _mapper.Map(dto,clinic);
            await _clinicRepository.UpdateAsync(id, clinic, ct);
            return true;
        }

        public async Task<bool> ChangeStatusAsync(int id, ChangeClinicStatusDto dto, CancellationToken ct = default)
        {
           var clinic =await _clinicRepository.GetByIdAsync(id,ct);
            if (clinic == null) return false;
            _mapper.Map(dto,clinic);
            await _clinicRepository.UpdateAsync(id,clinic, ct);
            return true;
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = _mapper.Map<Clinic>(dto);

           await _clinicRepository.AddAsync(clinic, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic == null) return false;
            await _clinicRepository.DeleteAsync(id, ct);
            return true;
        }






    }
}