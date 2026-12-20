using Clinic_System.Enum;

namespace Clinic_System.Entities
{
    public class Doctor:BaseEntity<int>
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int YearsOfExperience { get; set; }
        public DoctorTitle Title { get; set; }

        public Clinic Clinic { get; set; }
        public int ClinicId { get; set; }
    }
}
