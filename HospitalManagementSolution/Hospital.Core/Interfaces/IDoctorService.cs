using Hospital.Core.Entities;

namespace Hospital.Core.Interfaces
{
    public interface IDoctorService
    {
        void AddDoctor(string name, string specialization, decimal consultationFee);
        List<Doctor> GetDoctors();

        // LINQ Methods
        List<Doctor> GetDoctorsSortedByFee();
        List<Doctor> GetDoctorsWithPatients();
    }
}