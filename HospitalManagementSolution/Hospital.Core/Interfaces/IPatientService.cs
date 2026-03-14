using Hospital.Core.Entities;

namespace Hospital.Core.Interfaces
{
    public interface IPatientService
    {
        void AddPatient(string name, int age, string condition, DateTime appointmentDate, int doctorId);
        List<Patient> GetAllPatients();
        Patient? FindPatientByName(string name);
        void EditPatient(int patientId, string name, int age, string condition);
        void DeletePatient(int patientId);

        // LINQ Methods
        List<Patient> GetPatientsByDoctor(int doctorId);
    }
}