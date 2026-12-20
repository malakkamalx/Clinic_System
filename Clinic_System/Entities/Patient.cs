using Clinic_System.Enum;

namespace Clinic_System.Entities
{
    public class Patient:BaseEntity<int>
    {
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }

    }
}
