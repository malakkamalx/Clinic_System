
using Clinic_System.Entities;
using Clinic_System.Enum;

namespace Clinic_System.DTOs
{
    public class UpdateDoctorDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Title { get; set; }
        public int YearsOfExperience { get; set; }
        public string ClinicName { get; set; }
        public int ClinicId { get; set; }
    }
}
