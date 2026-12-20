using Clinic_System.Enum;

namespace Clinic_System.DTOs.PatientDTOs
{
    public class UpdatePatientDto
    {
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}
