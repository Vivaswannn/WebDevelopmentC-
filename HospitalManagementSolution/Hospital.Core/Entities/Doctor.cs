namespace Hospital.Core.Entities
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public string? Name { get; set; }
        public string? Specialization { get; set; }
        public decimal ConsultationFee { get; set; }

        // Navigation property (1 Doctor → Many Patients)
        public ICollection<Patient>? Patients { get; set; } = new List<Patient>();
    }
}