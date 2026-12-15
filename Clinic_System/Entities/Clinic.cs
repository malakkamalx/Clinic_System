namespace Clinic_System.Entities
{
    public class Clinic:BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;

        public string Specialty { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
