using Clinic_System.DTOs.PatientDTOs;
using Clinic_System.Entities;

namespace Clinic_System.Services.Intarfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default);
        Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<CreatePatientDto> AddAsync(CreatePatientDto createPatient, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id,UpdatePatientDto updatePatient ,CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);


    }
}
