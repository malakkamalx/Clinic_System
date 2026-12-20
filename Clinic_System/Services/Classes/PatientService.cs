using AutoMapper;
using Clinic_System.DTOs.PatientDTOs;
using Clinic_System.Entities;
using Clinic_System.Exceptions;
using Clinic_System.Repositories.Classes;
using Clinic_System.Repositories.Interfaces;
using Clinic_System.Services.Intarfaces;

namespace Clinic_System.Services.Classes
{
    public class PatientService(IGenericRepository<Patient,int> patientRepository,IMapper mapper) : IPatientService
    {
        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var result=await patientRepository.GetAllAsync(ct);
            return  mapper.Map<IEnumerable<PatientDto>>(result);

        }

        public async Task<PatientDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var result=await patientRepository.GetByIdAsync(id, ct);
            if (result == null) return null;
            return mapper.Map<PatientDto>(result);
        }

        public async Task<CreatePatientDto> AddAsync(CreatePatientDto createPatient, CancellationToken ct = default)
        {
            if (await patientRepository.AnyAsync(p=>p.Phone==createPatient.Phone))
            {
                throw new ConflictException($"This phone: {createPatient.Phone} already exists");
            }

            var result=  mapper.Map<Patient>(createPatient);
            await patientRepository.AddAsync(result,ct);
            return mapper.Map<CreatePatientDto>(result);

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient=await patientRepository.GetByIdAsync(id);
            if (patient == null) return false;
            await patientRepository.DeleteAsync(id, ct);
            return true;

        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto updatePatient, CancellationToken ct = default)
        {
            if (await patientRepository.AnyAsync(p => p.Phone == updatePatient.Phone))
            {
                throw new ConflictException($"This phone: {updatePatient.Phone} already exists");
            }
            var patient=await patientRepository.GetByIdAsync(id);
            if (patient == null) return false;
            mapper.Map(patient, updatePatient);
            await patientRepository.UpdateAsync(id,patient,ct);
            return true;
        }
    }
}
