
using AutoMapper;
using Clinic_System.DTOs;
using Clinic_System.Entities;
using Clinic_System.Repositories.Interfaces;
using Clinic_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic_System.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor, int> _doctorRepository;
        private readonly IGenericRepository<Clinic, int> _clinicRepository;
        private readonly IMapper _mapper;

        public DoctorService(
            IGenericRepository<Doctor, int> doctorRepository,
            IGenericRepository<Clinic, int> clinicRepository,
            IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(
            CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);

            var result = new List<DoctorDto>();

            foreach (var doctor in doctors)
            {
                var clinic = await _clinicRepository.GetByIdAsync(
                    doctor.ClinicId, ct);

                doctor.Clinic = clinic!;

                result.Add(_mapper.Map<DoctorDto>(doctor));
            }

            return result;
        }

        public async Task<DoctorDto?> GetByIdAsync(
            int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);

            if (doctor == null)
                return null;

            var clinic = await _clinicRepository.GetByIdAsync(
                doctor.ClinicId, ct);

            doctor.Clinic = clinic!;

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto?> CreateAsync(
            CreateDoctorDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(
                dto.ClinicId, ct);

            if (clinic == null)
                return null;

            var doctor = _mapper.Map<Doctor>(dto);

            await _doctorRepository.AddAsync(doctor, ct);

            doctor.Clinic = clinic;

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(
            int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);

            if (doctor == null)
                return false;

            var clinic = await _clinicRepository.GetByIdAsync(
                dto.ClinicId, ct);

            if (clinic == null)
                return false;

            _mapper.Map(dto, doctor);

            await _doctorRepository.UpdateAsync(id, doctor, ct);

            return true;
        }

        public async Task<bool> DeleteAsync(
            int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);

            if (doctor == null)
                return false;

            await _doctorRepository.DeleteAsync(id, ct);

            return true;
        }
    }
}
